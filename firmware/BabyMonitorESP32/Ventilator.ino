bool ventilatorRucniRezim = false;
unsigned long vrijemeRucneKomandeVentilatora = 0;
bool ventilatorRadi = false;

bool jeVentilatorUkljucen() {
    return ventilatorRadi;
}

void pripremiVentilator() {
    pinMode(pinVentilatora, OUTPUT);
    digitalWrite(pinVentilatora, LOW);
    ventilatorRadi = false;
}

void ukljuciVentilator() {
    digitalWrite(pinVentilatora, HIGH);
    ventilatorRadi = true;
}

void iskljuciVentilator() {
    digitalWrite(pinVentilatora, LOW);
    ventilatorRadi = false;
}

void rucnoUpravljajVentilatorom(bool stanje) {
    ventilatorRucniRezim = true;
    vrijemeRucneKomandeVentilatora = millis();

    if (stanje)
        ukljuciVentilator();
    else
        iskljuciVentilator();
}

void upravljajVentilatorom(float temperatura, int zrak) {
    if (ventilatorRucniRezim) {
        if (millis() - vrijemeRucneKomandeVentilatora < 60000UL)
            return;

        ventilatorRucniRezim = false;
    }

    if ((isfinite(temperatura) && temperatura >= pragTemperature)
        || zrak > pragZraka) {
        ukljuciVentilator();
    }
    else if (isfinite(temperatura)
             && temperatura <= pragGasenjaTemperature
             && zrak < pragGasenjaZraka) {
        iskljuciVentilator();
    }
}
