
Adafruit_BMP280 bmp;
bool pokreniBMP280() {
  if (!Wire.begin(BMPsdaPin, BMPsclPin)) {

    Serial.println("I2C nije pokrenut.");
    return false;
  }

  // Pokušaj drugu adresu samo ako prva nije uspjela.
  if (bmp.begin(0x76)) {
    Serial.println("BMP280 je spreman na adresi 0x76.");
    return true;
  }

  Serial.println("BMP280 nije pronadjen.");
  return false;
}

float ocitajTemperaturu() {
  float t = bmp.readTemperature();
  Serial.print("Ocitana temperatura: ");
  Serial.println(t);
  return t;
}

