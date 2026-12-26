// Zadržava automatsko osvjetljenje i ručni prioritet od 60 s.
bool rgbRucniRezim = false;
unsigned long vrijemeRucneKomande = 0;
bool rgbSvijetli = false;

void postaviRGB(int crvena, int zelena, int plava) {
    analogWrite(rgbCrvena, crvena);
    analogWrite(rgbZelena, zelena);
    analogWrite(rgbPlava, plava);
    rgbSvijetli = crvena > 0 || zelena > 0 || plava > 0;
}

bool jeRGBUkljucena() {
    return rgbSvijetli;
}

void pripremiRGB() {
    pinMode(rgbCrvena, OUTPUT);
    pinMode(rgbZelena, OUTPUT);
    pinMode(rgbPlava, OUTPUT);
    postaviRGB(0, 0, 0);
}

void rucnoUpravljajRGB(bool stanje) {
    rgbRucniRezim = true;
    vrijemeRucneKomande = millis();

    if (stanje)
        postaviRGB(100, 50, 10);
    else
        postaviRGB(0, 0, 0);
}

void upravljajRGB(float lux) {
    if (rgbRucniRezim) {
        if (millis() - vrijemeRucneKomande < 60000UL)
            return;

        rgbRucniRezim = false;
    }

    if (!isfinite(lux) || lux < 0) {
        postaviRGB(0, 0, 0);
        return;
    }

    float faktor = 1.0f - lux / rgbPragSvjetlosti;
    faktor = constrain(faktor, 0.0f, 1.0f);
    int intenzitet = faktor * faktor * rgbMaksIntenzitet;
    postaviRGB(intenzitet, intenzitet * 3 / 4, intenzitet / 3);
}
