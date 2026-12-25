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

const float pragTemperature = 28.0f;
const unsigned long intervalMjerenjaMs = 2000;
const unsigned long intervalSlanjaZvuka = 1000;

const char* apiUrl="https://iot-babymonitor-production.up.railway.app/api";

const unsigned long intervalSlanja = 10000;
