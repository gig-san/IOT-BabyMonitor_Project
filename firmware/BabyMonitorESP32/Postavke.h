#pragma once

// temperatura pins
const int BMPsdaPin = 21;
const int BMPsclPin = 22;
const int idSenzoraTemperature = 1;


// svjetlost
const int BHsdaPin = 18;
const int BHsclPin = 19;
const int BHadresa = 0x23;
const int idSenzoraSvjetlosti = 2;

// zvuk
const int pinZvuka = 34;
const int idSenzoraZvuka = 3;

const int zelenaLed = 25;
const int crvenaLed = 33;

const int pinZraka = 35;
const int idSenzoraZraka = 4;

// RGB dioda
const int rgbCrvena = 14;
const int rgbZelena = 26;
const int rgbPlava = 13;

// Buzzer
const int pinBuzzera = 23;

// Ventilator
const int pinVentilatora = 32;

// Pragovi ventilatora
const float pragTemperature = 24.0f;
const float pragGasenjaTemperature = 23.0f;

const int pragZraka = 600;
const int pragGasenjaZraka = 550;


const unsigned long intervalMjerenjaMs = 2000;
const unsigned long intervalSlanjaZvuka = 1000;

const float rgbPragSvjetlosti = 300.0f;
const int rgbMaksIntenzitet = 255;

const char* apiUrl="https://iot-babymonitor-production.up.railway.app/api";

const unsigned long intervalSlanja = 10000;
