TwoWire i2cSvjetlost(1);
BH1750 bh1750;

bool pokreniBH1750() {

    if (!i2cSvjetlost.begin(BHsdaPin, BHsclPin)) {
        Serial.println("I2C za svjetlost nije pokrenut.");
        return false;
    }

    if (bh1750.begin(BH1750::CONTINUOUS_HIGH_RES_MODE,
                    BHadresa, &i2cSvjetlost)) {
        Serial.println("BH1750 je spreman.");
        return true;
    }

    Serial.println("BH1750 nije pronadjen.");
    return false;
}

float ocitajSvjetlost() {
    float lux = bh1750.readLightLevel();

    Serial.print("Svjetlost: ");
    Serial.println(lux);

    return lux;
}