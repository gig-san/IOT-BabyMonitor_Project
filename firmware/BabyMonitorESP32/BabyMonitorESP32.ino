
#include <Wire.h>
#include <Adafruit_BMP280.h>
#include "Postavke.h"

void setup() {
  Serial.begin(115200);
  pripremiDiode();

  if (!pokreniBMP280()) {
    Serial.println("Provjeri napajanje i SDA/SCL veze pa resetuj ESP32.");
    while (true) {
      delay(1000);
    }
  }
}

void loop() {
  float temperatura = ocitajTemperaturu();

  if (isfinite(temperatura)) 
  {

    Serial.print("Temperatura (C) = ");
    Serial.println(temperatura, 1);

  } 
  else 
  {

    Serial.println("Neispravno ocitanje temperature.");
  }

  upravljajDiodama(temperatura);

  delay(intervalMjerenjaMs);
}
