unsigned long zadnjiPokusajWiFi=0; 
bool bioPovezan=false;

void poveziNaWifi()
{
  WiFi.mode(WIFI_STA);
  WiFi.setAutoReconnect(false);
  WiFi.begin(nazivMreze,sifraMreze);

  zadnjiPokusajWiFi=millis(); // pamtimo trenutak spajanja
  Serial.println("Povezivanje na WiFi...");
}

void provjeriWiFi()
{
  bool povezan = WiFi.status() == WL_CONNECTED;

  if(povezan && !bioPovezan)
  {
    Serial.println("WiFi uspjenso povezan!");
    Serial.println(WiFi.localIP());
    configTime(0, 0, "pool.ntp.org", "time.google.com");
  }
   if(!povezan && bioPovezan)
  {
    Serial.println("WiFi veza je prekinuta");
  
  }
  bioPovezan=povezan;

  if(!povezan && millis()-zadnjiPokusajWiFi>=15000)
  {
    zadnjiPokusajWiFi=millis();
    Serial.println("Ponavljanje pokusaja povezivanja...");
    WiFi.reconnect();
  }
}
