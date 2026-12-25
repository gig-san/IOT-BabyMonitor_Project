String pristupniToken = "";
unsigned long vrijemePrijave = 0;
unsigned long trajanjeTokena = 0;

// auth
String kreirajJsonPrijave()
{
    JsonDocument podaci;

    podaci["username"] = apiKorisnik;
    podaci["password"] = apiLozinka;

    String json;
    serializeJson(podaci, json);

    return json;
}
// sensor reading
String kreirajJsonOcitanja(int sensorId, float vrijednost)
{
    JsonDocument podaci;

    podaci["sensorId"] = sensorId;
    podaci["value"] = vrijednost;

    String json;
    serializeJson(podaci, json);

    return json;
}
// posalji sensor reading info
bool posaljiOcitanje(int sensorId, float vrijednost)
{
    if (!isfinite(vrijednost) ||
        WiFi.status() != WL_CONNECTED ||
        trebaNovaPrijava())
    {
        return false;
    }

    WiFiClientSecure klijent;
    klijent.setCACert(railwayCA);

    HTTPClient http;

    String url = String(apiUrl) + "/SensorReadings";

    if (!http.begin(klijent, url))
        return false;

    http.setTimeout(5000);
    http.setConnectTimeout(5000);

    http.addHeader("Content-Type", "application/json");
    http.addHeader("Authorization", "Bearer " + pristupniToken);

    int status = http.POST(kreirajJsonOcitanja(sensorId, vrijednost));

    Serial.print("Status slanja: ");
    Serial.println(status);

    http.end();

    if (status == 401)
        pristupniToken = "";

    return status >= 200 && status < 300;
}
// iz rezultata post auth
String izdvojiToken(const String& odg)
{
  JsonDocument podaci;

   DeserializationError greska = deserializeJson(podaci, odg);

    if (greska)
    {
        Serial.println("Greska pri citanju JSON-a.");
        return "";
    }

    String token = podaci["accessToken"] | "";

    unsigned long sekunde = podaci["expiresIn"] | 0UL;

    if (token == "" || sekunde == 0)
    {
        return "";
    }


    trajanjeTokena = sekunde * 1000UL;
    vrijemePrijave = millis();
    return token;

}

String prijaviSe()
{
    if (WiFi.status() != WL_CONNECTED)
    {
        return "";

    }

    struct tm vrijeme;

    if (!getLocalTime(&vrijeme, 100))
    {
        return "";
    }

    WiFiClientSecure klijent;
    klijent.setCACert(railwayCA);

    HTTPClient http;

    String url = String(apiUrl) + "/auth/login";

    if (!http.begin(klijent, url))
    {
        return "";
    }

    http.setTimeout(5000);
    http.setConnectTimeout(5000);

    http.addHeader("Content-Type", "application/json");

    int status = http.POST(kreirajJsonPrijave());

    String token = "";

    if (status == 200)
    {
        token = izdvojiToken(http.getString());
    }

    Serial.print("Status prijave: ");
    Serial.println(status);

    http.end();

    return token;
}

bool trebaNovaPrijava()
{
    if (pristupniToken == "" || trajanjeTokena == 0)
    {
        return true;
    }

    unsigned long prosloVrijeme = millis() - vrijemePrijave;

    return prosloVrijeme >= trajanjeTokena;
}

void odrzavajPrijavu()
{
    static unsigned long zadnjiPokusaj = 0;
    static bool vecPokusano = false;

    if (WiFi.status() != WL_CONNECTED || !trebaNovaPrijava())
    {
        return;
    }

    if (vecPokusano && millis() - zadnjiPokusaj < 15000)
    {
        return;
    }

    pristupniToken = prijaviSe();

    zadnjiPokusaj = millis();
    vecPokusano = true;

    if (pristupniToken != "")
    {
        Serial.println("Uspjesna prijava na backend!");
    }
}
//BMP280
void posaljiTemperaturu(float temperatura)
{
    static unsigned long zadnjeSlanje = 0;

    if (millis() - zadnjeSlanje < intervalSlanja)
        return;

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return;

    zadnjeSlanje = millis();
    posaljiOcitanje(idSenzoraTemperature, temperatura);
}
//BH1750
void posaljiSvjetlost(float lux) {
    static unsigned long zadnjeSlanje = 0;

    if (!isfinite(lux) || lux < 0)
        return;

    if (millis() - zadnjeSlanje < intervalSlanja)
        return;

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return;

    zadnjeSlanje = millis();
    posaljiOcitanje(idSenzoraSvjetlosti, lux);
}

void posaljiZvuk() {
    static unsigned long zadnjeSlanje = 0;

    if (millis() - zadnjeSlanje < intervalSlanjaZvuka)
        return;

    zadnjeSlanje = millis();
    int zvuk = ocitajZvuk();

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return;

    posaljiOcitanje(idSenzoraZvuka, zvuk);
}
//MQ135
void posaljiZrak(int zrak) {
    static unsigned long zadnjeSlanje = 0;

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return;

    if (millis() - zadnjeSlanje < intervalSlanja)
        return;

    zadnjeSlanje = millis();

    posaljiOcitanje(idSenzoraZraka, zrak);
}










