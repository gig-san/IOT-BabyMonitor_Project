bool ventilatorRucniRezim = false;
unsigned long vrijemeRucneKomandeVentilatora = 0;

void pripremiVentilator() {
    pinMode(pinVentilatora, OUTPUT);
    digitalWrite(pinVentilatora, LOW);
}

void ukljuciVentilator() {
    digitalWrite(pinVentilatora, HIGH);
}

void iskljuciVentilator() {
    digitalWrite(pinVentilatora, LOW);
}

// Rucno upravljanje preko aplikacije
void rucnoUpravljajVentilatorom(bool stanje) {
    ventilatorRucniRezim = true;
    vrijemeRucneKomandeVentilatora = millis();

    if (stanje)
        ukljuciVentilator();
    else
        iskljuciVentilator();
}

// Automatsko upravljanje ventilatorom
void upravljajVentilatorom(float temperatura, int zrak) {

    // Rucna komanda ima prioritet 60 sekundi
    if (ventilatorRucniRezim) {
        if (millis() - vrijemeRucneKomandeVentilatora < 60000)
            return;

        ventilatorRucniRezim = false;
    }

    // Ukljucivanje ventilatora
    if ((isfinite(temperatura) && temperatura >= pragTemperature)
        || zrak > pragZraka) {

        ukljuciVentilator();
    }

    // Iskljucivanje ventilatora
    else if (isfinite(temperatura)
             && temperatura <= pragGasenjaTemperature
             && zrak < pragGasenjaZraka) {

        iskljuciVentilator();
    }
}