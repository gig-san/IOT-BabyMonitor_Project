// Postojeće varijable pristupniToken i buzzerAktivan definirane su u
// Backend.ino i Buzzer.ino. Arduino ih učitava prije ove kartice.
bool jeVentilatorUkljucen();
bool jeRGBUkljucena();

bool posaljiStanjaAktuatora(bool svjetlo, bool ventilator, bool uspavanka) {
    JsonDocument podaci;
    JsonArray stanja = podaci["states"].to<JsonArray>();
    const bool izlazi[] = { svjetlo, ventilator, uspavanka };
    // ID-jevi u tvojoj bazi: 1 Svjetlo, 2 Ventilator, 3 Uspavanka.
    for (int i = 0; i < 3; i++) {
        JsonObject stavka = stanja.add<JsonObject>();
        stavka["actuatorId"] = i + 1;
        stavka["isOn"] = izlazi[i];
    }
    if (podaci.overflowed()) return false;

    String json;
    if (serializeJson(podaci, json) == 0) return false;

    WiFiClientSecure klijent;
    klijent.setCACert(railwayCA);

    HTTPClient http;
    String url = String(apiUrl) + "/Actuators/states";
    if (!http.begin(klijent, url)) {
        Serial.println("Ne mogu otvoriti vezu za slanje stanja.");
        return false;
    }
    http.setConnectTimeout(3000);
    http.setTimeout(3000);
    http.addHeader("Content-Type", "application/json");
    http.addHeader("Authorization", "Bearer " + pristupniToken);
    int status = http.PUT(json);
    http.end();

    Serial.printf("Stanja aktuatora: %d | RGB=%d Ventilator=%d Buzzer=%d\n",
                  status, (int)svjetlo, (int)ventilator, (int)uspavanka);
    if (status == 401) pristupniToken = "";
    return status == 204;
}

void sinhronizujStanjaAktuatora() {
    static int posljednjaPotvrda = -1;
    static unsigned long vrijemePotvrde = 0;
    static unsigned long zadnjiPokusaj = 0;
    static bool ponovi = false;

    if (WiFi.status() != WL_CONNECTED || trebaNovaPrijava()) {
        posljednjaPotvrda = -1;
        return;
    }

    const bool svjetlo = jeRGBUkljucena();
    const bool ventilator = jeVentilatorUkljucen();
    // Aktivna uspavanka ostaje uključena i u pauzama između zvučnih signala.
    const bool uspavanka = buzzerAktivan;
    const int trenutno = (svjetlo ? 1 : 0) | (ventilator ? 2 : 0) | (uspavanka ? 4 : 0);
    const unsigned long sada = millis();

    if (ponovi && sada - zadnjiPokusaj < 5000UL) return;
    if (!ponovi && trenutno == posljednjaPotvrda && sada - vrijemePotvrde < 60000UL)
        return;

    // Jedan zahtjev pri pokretanju, promjeni ili nakon 60 s bez promjene.
    // Nakon greške šaljemo najnovije stanje čak i ako se u međuvremenu vratilo.
    ponovi = !posaljiStanjaAktuatora(svjetlo, ventilator, uspavanka);
    zadnjiPokusaj = millis();
    if (!ponovi) {
        posljednjaPotvrda = trenutno;
        vrijemePotvrde = zadnjiPokusaj;
    }
}
