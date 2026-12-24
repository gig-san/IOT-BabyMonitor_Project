// U razvojnom načinu (npm start) zahtjevi prolaze kroz proxy.conf.json.
// U produkciji se Angular direktno povezuje s API-jem na Railwayu.
import { isDevMode } from '@angular/core';

export const environment = {
  apiUrl: isDevMode()
    ? '/api'
    : 'https://iot-babymonitor-production.up.railway.app/api',
};
