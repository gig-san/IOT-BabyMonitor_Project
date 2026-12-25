#include <esp_timer.h>
#include <atomic>

std::atomic<bool> buzzerAktivan{false};

esp_timer_handle_t tajmerBuzzera = nullptr;

const unsigned long ritamBuzzera[] = {
    120, 150, 120, 150, 260, 1200
};

void osvjeziBuzzer(void* parametar) {
    static int faza = 0;
    static unsigned long zadnjaPromjena = 0;
    static bool pokrenut = false;

    if (!buzzerAktivan) {
        if (pokrenut) {
            digitalWrite(pinBuzzera, LOW);
            pokrenut = false;
        }
        return;
    }

    unsigned long sada = millis();

    if (!pokrenut) {
        pokrenut = true;
        faza = 0;
        zadnjaPromjena = sada;
        digitalWrite(pinBuzzera, HIGH);
        return;
    }

    if (sada - zadnjaPromjena >= ritamBuzzera[faza]) {
        zadnjaPromjena = sada;
        faza = (faza + 1) % 6;

        digitalWrite(pinBuzzera,
                     faza % 2 == 0 ? HIGH : LOW);
    }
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

bool buzzerRucniRezim = false;
unsigned long vrijemeRucneKomandeBuzzera = 0;

const int pragZvuka = 70;
const unsigned long trajanjeBuke = 2000;

void ukljuciBuzzer() {
    buzzerRucniRezim = true;
    vrijemeRucneKomandeBuzzera = millis();
    buzzerAktivan = true;
}

void iskljuciBuzzer() {
    buzzerRucniRezim = true;
    vrijemeRucneKomandeBuzzera = millis();
    buzzerAktivan = false;
}

void upravljajBuzzerom(int zvuk) {
    static unsigned long pocetakBuke = 0;
    static unsigned long zadnjeOcitanje = 0;
    static int brojOcitanja = 0;

    unsigned long sada = millis();

    // Prevelik razmak izmedju ocitanja
  Serial.print("Razmak izmedju ocitanja: ");
Serial.println(sada - zadnjeOcitanje);

if (sada - zadnjeOcitanje > 2500) {
    Serial.println("RESET BROJACA!");
    brojOcitanja = 0;
}

    zadnjeOcitanje = sada;

    // Pracenje trajanja buke
    if (zvuk >= pragZvuka) {

        if (brojOcitanja == 0) {
            pocetakBuke = sada;
        }

        if (brojOcitanja < 3)
            brojOcitanja++;
    }
    else {
        brojOcitanja = 0;
        pocetakBuke = 0;
    }

    // Prioritet rucne komande 60 sekundi
    if (buzzerRucniRezim) {
        if (sada - vrijemeRucneKomandeBuzzera < 60000)
            return;

        buzzerRucniRezim = false;
    }

    // Automatsko upravljanje
    if (brojOcitanja >= 2 &&
        sada - pocetakBuke > trajanjeBuke) {

        buzzerAktivan = true;
    }
    else {
        buzzerAktivan = false;
    }
}