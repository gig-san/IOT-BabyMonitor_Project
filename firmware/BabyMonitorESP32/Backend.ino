String pristupniToken = "";
unsigned long vrijemePrijave = 0;
unsigned long trajanjeTokena = 0;

bool temperaturaPoslana = false;
bool svjetlostPoslana = false;
bool zvukPoslan = false;
bool zrakPoslan = false;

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
    temperaturaPoslana = posaljiOcitanje(idSenzoraTemperature, temperatura);
}
//BH1750
void posaljiSvjetlost(float lux) {
    static unsigned long zadnjeSlanje = 0;

    if (!isfinite(lux) || lux < 0){
        svjetlostPoslana = false;
        return;
    }
        

    if (millis() - zadnjeSlanje < intervalSlanja)
        return;

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return;

    zadnjeSlanje = millis();
    svjetlostPoslana = posaljiOcitanje(
    idSenzoraSvjetlosti, lux);
}

// Ove deklaracije povezuju Backend.ino i Buzzer.ino.
int preuzmiDugiZvuk();
void zapamtiDugiZvuk(int vrijednost);

// Šaljemo jačinu i oznaku događaja u JEDNOM POST zahtjevu za zvuk.
bool posaljiZvucnoOcitanje(int zvuk, bool dugotrajanZvuk)
{
    if (zvuk < 0 || WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return false;

    JsonDocument podaci;
    podaci["sensorId"] = idSenzoraZvuka;
    podaci["value"] = zvuk;
    podaci["longSoundDetected"] = dugotrajanZvuk;
    String json;
    if (serializeJson(podaci, json) == 0)
        return false;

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

    int status = http.POST(json);
    http.end();

    if (status == 401)
        pristupniToken = "";

    Serial.printf("Zvuk: %d | dugotrajan=%d | status=%d\n",
                  zvuk, (int)dugotrajanZvuk, status);
    return status >= 200 && status < 300;
}

void posaljiZvuk()
{
    static unsigned long zadnjeSlanje = 0;

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return;

    if (millis() - zadnjeSlanje < intervalSlanjaZvuka)
        return;

    zadnjeSlanje = millis();

    int zvuk = ocitajZvuk();
    int dogadjaj = preuzmiDugiZvuk();

    if (dogadjaj > zvuk)
        zvuk = dogadjaj;

    if (zvuk < 0)
        return;

    bool uspjeh = posaljiZvucnoOcitanje(zvuk, dogadjaj >= 0);

    zvukPoslan = uspjeh;

    if (!uspjeh && dogadjaj >= 0)
        zapamtiDugiZvuk(dogadjaj);
}

//MQ135
void posaljiZrak(int zrak) {
    static unsigned long zadnjeSlanje = 0;

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return;

    if (millis() - zadnjeSlanje < intervalSlanja)
        return;

    zadnjeSlanje = millis();

    zrakPoslan = posaljiOcitanje(
    idSenzoraZraka, zrak);

}

bool sistemJeIspravan() {
    return WiFi.status() == WL_CONNECTED &&
           !trebaNovaPrijava() &&
           temperaturaPoslana &&
           svjetlostPoslana &&
           zvukPoslan &&
           zrakPoslan;
}

void resetujStatusSlanja() {
    temperaturaPoslana = false;
    svjetlostPoslana = false;
    zvukPoslan = false;
    zrakPoslan = false;
}

void potvrdiKomandu(int id, bool stanje) {
    WiFiClientSecure klijent;
    klijent.setCACert(railwayCA);

    HTTPClient http;

    String url = String(apiUrl) + "/DeviceCommands/"
                 + String(id) + "/confirm";

    if (!http.begin(klijent, url)) return;

    http.setTimeout(5000);
    http.addHeader("Content-Type", "application/json");
    http.addHeader("Authorization", "Bearer " + pristupniToken);

    JsonDocument podaci;
    podaci["succeeded"] = true;
    podaci["actualState"] = stanje;

    String json;
    serializeJson(podaci, json);

    int status = http.PUT(json);

    Serial.print("Potvrda komande: ");
    Serial.println(status);

    if (status == 401) pristupniToken = "";

    http.end();
}

void preuzmiKomande() {
    static unsigned long zadnjaProvjera = 0;

    if (millis() - zadnjaProvjera < 1000)
        return;

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava())
        return;

    zadnjaProvjera = millis();

    WiFiClientSecure klijent;
    klijent.setCACert(railwayCA);

    HTTPClient http;

    String url = String(apiUrl) + "/DeviceCommands/pending";

    if (!http.begin(klijent, url)) return;

    http.setTimeout(5000);
    http.addHeader("Authorization", "Bearer " + pristupniToken);

    int status = http.GET();

    if (status != 200) {
        Serial.print("Greska preuzimanja komandi: ");
        Serial.println(status);

        if (status == 401) pristupniToken = "";

        http.end();
        return;
    }

    String odgovor = http.getString();
    http.end();

    JsonDocument komande;

    if (deserializeJson(komande, odgovor))
        return;

    for (JsonObject komanda : komande.as<JsonArray>()) {

        int id = komanda["id"];
        int actuatorId = komanda["actuatorId"];

        if (!komanda["desiredState"].is<bool>())
            continue;

        bool stanje = komanda["desiredState"];
        // RGB dioda
        if (actuatorId == 1) {
            rucnoUpravljajRGB(stanje);

            Serial.println(stanje ? "RGB ON" : "RGB OFF");

            potvrdiKomandu(id, stanje);
        }

        // testicccc
            if (actuatorId == 4) {
            policija = stanje;

            Serial.println(stanje ? "Policija ON" : "Policija OFF");

            potvrdiKomandu(id, stanje);
        }

        // Ventilator
        if (actuatorId == 2) {
            rucnoUpravljajVentilatorom(stanje);

            Serial.println(stanje ? "Ventilator ON" : "Ventilator OFF");

            potvrdiKomandu(id, stanje);
        }
        // Buzzer
        if (actuatorId == 3 &&
            komanda["actuatorName"] == "Uspavanka") {

            if (stanje)
                ukljuciBuzzer();
            else
                iskljuciBuzzer();

            Serial.println(stanje ? "Buzzer ON" : "Buzzer OFF");

            potvrdiKomandu(id, stanje);
        }
    }
}

/// zadacic testttt










