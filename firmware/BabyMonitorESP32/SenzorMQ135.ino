int ocitajZrak() {
    int zrak = analogRead(pinZraka);
    Serial.print("Signal senzora zraka: ");
    Serial.println(zrak);

    return zrak;
}