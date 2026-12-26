void ugasiDiode() {
  digitalWrite(zelenaLed, LOW);
  digitalWrite(crvenaLed, LOW);
}

void pripremiDiode() {
  pinMode(zelenaLed, OUTPUT);
  pinMode(crvenaLed, OUTPUT);
  ugasiDiode();
}
/* 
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
 */

//testicccc policijaa

void upravljajDiodama(bool sistemIspravan) {
    if (policija) {
        int faza = (millis() / 100) % 12;

        digitalWrite(crvenaLed,
            faza < 6 && faza % 2 == 0);

        digitalWrite(zelenaLed,
            faza >= 6 && faza % 2 == 0);

        return;
    }

    digitalWrite(zelenaLed, sistemIspravan);
    digitalWrite(crvenaLed, !sistemIspravan);
}
