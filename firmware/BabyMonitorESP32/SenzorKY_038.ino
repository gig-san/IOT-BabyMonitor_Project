#include <atomic>
#include <freertos/FreeRTOS.h>
#include <freertos/task.h>
#include <freertos/semphr.h>

std::atomic<int> najjaciZvuk{-1};

SemaphoreHandle_t adcBrava = nullptr;

int sigurnoOcitajADC(int pin) {
    if (adcBrava == nullptr)
        return analogRead(pin);

    xSemaphoreTake(adcBrava, portMAX_DELAY);

    int vrijednost = analogRead(pin);

    xSemaphoreGive(adcBrava);

    return vrijednost;
}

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

        do {
            int vrijednost = sigurnoOcitajADC(pinZvuka);

            najmanja = min(najmanja, vrijednost);
            najveca = max(najveca, vrijednost);

            if (millis() - zadnjaPauza >= 5UL) {
                vTaskDelay(1);
                zadnjaPauza = millis();
            }

        } while (millis() - pocetak < 50UL);

        if (!preskociMikrofon.load()) {
            int jacina = najveca - najmanja;

            int stari = najjaciZvuk.load();

            while (jacina > stari &&
                   !najjaciZvuk.compare_exchange_weak(
                       stari, jacina)) {}

            obradiUzorakZvuka(jacina);
        }

        vTaskDelay(1);
    }
}

void pratiZvuk() {
    static bool pokusano = false;

    if (pokusano)
        return;

    pokusano = true;

    adcBrava = xSemaphoreCreateMutex();

    if (adcBrava == nullptr) {
        Serial.println("GRESKA: ADC brava nije kreirana.");
        return;
    }

    if (xTaskCreate(zadatakMikrofona, "KY038",
                    4096, nullptr, 1, nullptr) != pdPASS) {

        Serial.println("GRESKA: zadatak KY038 nije pokrenut.");

    } else {
        Serial.println("KY038: pracenje zvuka pokrenuto.");
    }
}

int ocitajZvuk() {
    int zvuk = najjaciZvuk.exchange(-1);

    if (zvuk >= 0) {
        Serial.print("Zvuk: ");
        Serial.println(zvuk);
    }

    return zvuk;
}