void postaviRGB(int crvena, int zelena, int plava) {
    analogWrite(rgbCrvena, crvena);
    analogWrite(rgbZelena, zelena);
    analogWrite(rgbPlava, plava);
}

void pripremiRGB() {
    pinMode(rgbCrvena, OUTPUT);
    pinMode(rgbZelena, OUTPUT);
    pinMode(rgbPlava, OUTPUT);

    postaviRGB(0, 0, 0);
}

bool rgbRucniRezim = false;
unsigned long vrijemeRucneKomande = 0;

void rucnoUpravljajRGB(bool stanje) {
    rgbRucniRezim = true;
    vrijemeRucneKomande = millis();

    if (stanje)
        postaviRGB(100, 50, 10);
    else
        postaviRGB(0, 0, 0);
}

void upravljajRGB(float lux) {

    // Rucni rezim ima prioritet 60 sekundi
    if (rgbRucniRezim) {
        if (millis() - vrijemeRucneKomande < 60000)
            return;

        rgbRucniRezim = false;
    }

    // Provjera ispravnosti ocitanja
    if (!isfinite(lux) || lux < 0) {
        postaviRGB(0, 0, 0);
        return;
    }

    // Automatsko podesavanje intenziteta
    float faktor = 1.0f - lux / rgbPragSvjetlosti;
    faktor = constrain(faktor, 0.0f, 1.0f);

    int intenzitet = faktor * rgbMaksIntenzitet;

    postaviRGB(intenzitet, intenzitet / 2, intenzitet / 10);
}


