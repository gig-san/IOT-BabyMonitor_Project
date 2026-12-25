
int najjaciZvuk = 0;

void pratiZvuk() {
    int najmanja = 4095;
    int najveca = 0;
    unsigned long pocetak = millis();
    while (millis() - pocetak < 50) {

        int vrijednost = analogRead(pinZvuka);
        najmanja = min(najmanja, vrijednost);
        najveca = max(najveca, vrijednost);
    }

    int jacina = najveca - najmanja;
    najjaciZvuk = max(najjaciZvuk, jacina);
}

int ocitajZvuk() {
    int zvuk = najjaciZvuk;
    najjaciZvuk = 0;

    Serial.print("Zvuk: ");
    Serial.println(zvuk);

    return zvuk;
}
