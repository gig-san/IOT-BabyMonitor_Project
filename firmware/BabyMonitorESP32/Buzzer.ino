#include <atomic>
#include <esp_timer.h>
#include <freertos/FreeRTOS.h>

// Ovu varijablu čita i StanjaAktuatora.ino.
std::atomic<bool> buzzerAktivan{false};
std::atomic<bool> preskociMikrofon{false};

// Događaj ostaje u memoriji dok ga Backend.ino ne preuzme radi slanja.
// Čuvamo stvarno izmjerenu amplitudu, ne izmišljenu vrijednost.
std::atomic<int> cekajuciDugiZvuk{-1};

void zapamtiDugiZvuk(int vrijednost) {
    int prethodna = cekajuciDugiZvuk.load();
    while (vrijednost > prethodna &&
           !cekajuciDugiZvuk.compare_exchange_weak(prethodna, vrijednost)) {}
}

int preuzmiDugiZvuk() {
    return cekajuciDugiZvuk.exchange(-1);
}

esp_timer_handle_t tajmerBuzzera = nullptr;
const unsigned long ritamBuzzera[] = {120, 150, 120, 150, 260, 1200};

const int pragZvuka = 70;
const unsigned long trajanjeBuke = 2000;
const unsigned long dozvoljenaPauzaMs = 350;  // probna tolerancija za kratke prekide
const unsigned long prioritetRucneKomandeMs = 60000;

portMUX_TYPE bravaBuzzera = portMUX_INITIALIZER_UNLOCKED;
bool buzzerRucniRezim = false;
unsigned long vrijemeRucneKomandeBuzzera = 0;

// Tajmer održava ritam i dok je glavni loop zauzet mrežom.
void osvjeziBuzzer(void*) {
    static int faza = 0;
    static unsigned long zadnjaPromjena = 0;
    static bool pokrenut = false;

    if (!buzzerAktivan.load()) {
        if (pokrenut) {
            digitalWrite(pinBuzzera, LOW);
            pokrenut = false;
            preskociMikrofon.store(false);
        }
        return;
    }

    unsigned long sada = millis();
    if (!pokrenut) {
        pokrenut = true;
        faza = 0;
        zadnjaPromjena = sada;
        preskociMikrofon.store(true);
        digitalWrite(pinBuzzera, HIGH);
        return;
    }

    if (sada - zadnjaPromjena >= ritamBuzzera[faza]) {
        zadnjaPromjena = sada;
        faza = (faza + 1) % 6;
        if (faza == 0) preskociMikrofon.store(true);
        digitalWrite(pinBuzzera, faza % 2 == 0 ? HIGH : LOW);
    }
    // Dok pišti, slušamo okolinu u dugoj pauzi, nakon kratkog smirivanja.
    if (faza == 5 && sada - zadnjaPromjena >= 80UL)
        preskociMikrofon.store(false);
}

void pripremiBuzzer() {
    pinMode(pinBuzzera, OUTPUT);
    digitalWrite(pinBuzzera, LOW);
    esp_timer_create_args_t postavke = {};
    postavke.callback = &osvjeziBuzzer;
    postavke.name = "buzzer";
    if (esp_timer_create(&postavke, &tajmerBuzzera) != ESP_OK ||
        esp_timer_start_periodic(tajmerBuzzera, 10000) != ESP_OK) {
        Serial.println("Greska pokretanja tajmera buzzera.");
    }
}

// Poziva ih Backend.ino kada ESP32 primi ručnu komandu.
void rucnoPostaviBuzzer(bool ukljucen) {
    portENTER_CRITICAL(&bravaBuzzera);
    buzzerRucniRezim = true;
    vrijemeRucneKomandeBuzzera = millis();
    buzzerAktivan.store(ukljucen);
    portEXIT_CRITICAL(&bravaBuzzera);
    Serial.println(ukljucen ? "RUCNO: Buzzer ON (60 s)" : "RUCNO: Buzzer OFF (60 s)");
}

void ukljuciBuzzer() { rucnoPostaviBuzzer(true); }
void iskljuciBuzzer() { rucnoPostaviBuzzer(false); }

// Poziva se samo iz zadatka za mikrofon. Jedno očitanje je jedan prozor od 50 ms.
void obradiUzorakZvuka(int zvuk) {
    static unsigned long pocetak = 0;
    static unsigned long zadnjiGlasan = 0;
    static unsigned long zadnjiIspis = 0;
    static unsigned long pocetakTisine = 0;
    static bool mjerimTisinu = false;
    static bool prijavljenDugiZvuk = false;
    static int brojGlasnih = 0;
    static int maksimum = 0;
    const unsigned long sada = millis();
    maksimum = max(maksimum, zvuk);

    bool bioAktivan, aktivan, rucno;
    bool noviDogadjaj = false;
    portENTER_CRITICAL(&bravaBuzzera);
    bioAktivan = buzzerAktivan.load();
    // Vrijeme komande se uzima pod istom zaštitom kao novo vrijeme.
    if (buzzerRucniRezim &&
        millis() - vrijemeRucneKomandeBuzzera >= prioritetRucneKomandeMs)
        buzzerRucniRezim = false;
    rucno = buzzerRucniRezim;
    aktivan = bioAktivan;

    if (zvuk >= pragZvuka) {
        mjerimTisinu = false;
        if (brojGlasnih == 0 || sada - zadnjiGlasan > dozvoljenaPauzaMs) {
            pocetak = sada;
            brojGlasnih = 0;
        }
        zadnjiGlasan = sada;
        if (brojGlasnih < 3) ++brojGlasnih;
        if (brojGlasnih >= 3 && sada - pocetak > trajanjeBuke) {
            // Detekcija zvuka je nezavisna od režima upravljanja buzzerom.
            if (!prijavljenDugiZvuk) {
                prijavljenDugiZvuk = true;
                zapamtiDugiZvuk(zvuk);
                noviDogadjaj = true;
            }
            if (!rucno)
                aktivan = true;
        }
    } else {
        if (!mjerimTisinu) {
            pocetakTisine = sada;
            mjerimTisinu = true;
        }
        if (sada - zadnjiGlasan > dozvoljenaPauzaMs)
            brojGlasnih = 0;
        if (sada - pocetakTisine >= dozvoljenaPauzaMs) {
            prijavljenDugiZvuk = false;
            if (!rucno)
                aktivan = false;
        }
    }
    buzzerAktivan.store(aktivan);
    portEXIT_CRITICAL(&bravaBuzzera);

    if (noviDogadjaj)
        Serial.println("DOGADJAJ: dugotrajan zvuk zapamcen za backend");
    if (aktivan != bioAktivan)
        Serial.println(aktivan ? "AUTO: Buzzer ON" : "AUTO: Buzzer OFF");
    if (sada - zadnjiIspis >= 500UL) {
        zadnjiIspis = sada;
        Serial.printf("KY038 max=%d | buka=%lu ms | %s | buzzer=%d\n",
                      maksimum, brojGlasnih ? zadnjiGlasan - pocetak : 0UL,
                      rucno ? "RUCNO" : "AUTO", (int)aktivan);
        maksimum = 0;
    }
}
