
#include <Wire.h>
#include <Adafruit_BMP280.h>
#include <BH1750.h>
#include "Postavke.h"
#include "Tajne.h"
#include <WiFi.h>

#include <HTTPClient.h>
#include <WiFiClientSecure.h>
#include <ArduinoJson.h>
#include <time.h>
#include "Certifikati.h"

bool policija = false;

void setup() {

  Serial.begin(115200);
  pripremiDiode();
  upravljajDiodama(false);

  pripremiRGB();

  pripremiBuzzer();
 
  pripremiVentilator();
  
  poveziNaWifi();
  pokreniBMP280();
  pokreniBH1750();

  pinMode(pinZvuka, INPUT);
  pinMode(pinZraka, INPUT);
}

void loop() {

 provjeriWiFi();

 if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava()) {
        resetujStatusSlanja();
        upravljajDiodama(false);
  }
 odrzavajPrijavu();
 preuzmiKomande();

 // zvuk pratimo uvijek ne u nekom intervalu
 pratiZvuk();
 posaljiZvuk();
 static unsigned long zadnjeMjerenje = 0;


 if(millis()- zadnjeMjerenje >= intervalMjerenjaMs)
 {
    zadnjeMjerenje=millis();

    float temperatura = ocitajTemperaturu();
    posaljiTemperaturu(temperatura); // saljemo backendu

    float svjetlost = ocitajSvjetlost();
    upravljajRGB(svjetlost);
    posaljiSvjetlost(svjetlost);

    int zrak = ocitajZrak();
    upravljajVentilatorom(temperatura, zrak);
    posaljiZrak(zrak);


 }
  upravljajDiodama(sistemJeIspravan());
 sinhronizujStanjaAktuatora();
}
