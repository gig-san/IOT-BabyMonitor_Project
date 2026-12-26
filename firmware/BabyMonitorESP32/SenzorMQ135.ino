int ocitajZrak() {
    int zrak = sigurnoOcitajADC(pinZraka);

    Serial.print("Signal senzora zraka: ");
    Serial.println(zrak);

    return zrak;
}