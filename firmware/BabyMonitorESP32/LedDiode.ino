void ugasiDiode() {
  digitalWrite(zelenaLed, LOW);
  digitalWrite(crvenaLed, LOW);
}

void pripremiDiode() {
  pinMode(zelenaLed, OUTPUT);
  pinMode(crvenaLed, OUTPUT);
  ugasiDiode();
}

void upravljajDiodama(bool sistemIspravan) {
    if (sistemIspravan) {
        digitalWrite(crvenaLed, LOW);
        digitalWrite(zelenaLed, HIGH);
    }
    else {
        digitalWrite(zelenaLed, LOW);
        digitalWrite(crvenaLed, HIGH);
    }
}
