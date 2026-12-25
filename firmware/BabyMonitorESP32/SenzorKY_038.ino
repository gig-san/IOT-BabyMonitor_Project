
int najjaciZvuk = 0;

void pratiZvuk() {
    static int najmanja = 4095;
    static int najveca = 0;
    static unsigned long pocetak = millis();

    int vrijednost = analogRead(pinZvuka);

    najmanja = min(najmanja, vrijednost);
    najveca = max(najveca, vrijednost);

    if (millis() - pocetak >= 50) {

       int jacina = najveca - najmanja;

        najjaciZvuk = max(najjaciZvuk, jacina);

        najmanja = 4095;
        najveca = 0;
        pocetak = millis();
    }
}

int ocitajZvuk() {
    int zvuk = najjaciZvuk;
    najjaciZvuk = 0;

    Serial.print("Zvuk: ");
    Serial.println(zvuk);

    return zvuk;
}
