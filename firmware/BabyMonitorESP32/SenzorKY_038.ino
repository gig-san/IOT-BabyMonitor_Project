#include <atomic>
#include <freertos/FreeRTOS.h>
#include <freertos/task.h>

// -1 označava da nema novog uzorka za slanje.
std::atomic<int> najjaciZvuk{-1};

void zadatakMikrofona(void*) {
    for (;;) {
        if (preskociMikrofon.load()) {
            vTaskDelay(1);
            continue;
        }

        int najmanja = 4095;
        int najveca = 0;
        unsigned long pocetak = millis();
        unsigned long zadnjaPauza = pocetak;
        // U svakom prozoru od 50 ms izmjeri amplitudu kao prije.
        do {
            int vrijednost = analogRead(pinZvuka);
            najmanja = min(najmanja, vrijednost);
            najveca = max(najveca, vrijednost);
            if (millis() - zadnjaPauza >= 5UL) {
                vTaskDelay(1);
                zadnjaPauza = millis();
            }
        } while (millis() - pocetak < 50UL);

        if (!preskociMikrofon.load()) {
            int jacina = najveca - najmanja;
            // Web aplikacija i dalje dobija vršnu vrijednost između dva slanja.
            int stari = najjaciZvuk.load();
            while (jacina > stari &&
                   !najjaciZvuk.compare_exchange_weak(stari, jacina)) {}
            obradiUzorakZvuka(jacina);
        }
        vTaskDelay(1);
    }
}

// Postojeći poziv u loop() pokreće zadatak samo jednom.
void pratiZvuk() {
    static bool pokusano = false;
    if (pokusano) return;
    pokusano = true;
    if (xTaskCreate(zadatakMikrofona, "KY038", 4096, nullptr, 1, nullptr) != pdPASS)
        Serial.println("GRESKA: zadatak KY038 nije pokrenut.");
    else
        Serial.println("KY038: pracenje zvuka pokrenuto.");
}

int ocitajZvuk() {
    int zvuk = najjaciZvuk.exchange(-1);
    if (zvuk >= 0) {
        Serial.print("Zvuk: ");
        Serial.println(zvuk);
    }
    return zvuk;
}
