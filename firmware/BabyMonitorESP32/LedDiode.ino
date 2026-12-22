void ugasiDiode() {
  digitalWrite(zelenaLed, LOW);
  digitalWrite(crvenaLed, LOW);
}

void pripremiDiode() {
  pinMode(zelenaLed, OUTPUT);
  pinMode(crvenaLed, OUTPUT);
  ugasiDiode();
}

void upravljajDiodama(float temperatura) {
  ugasiDiode();

  if (!isfinite(temperatura)) {
    return;
  }
}
