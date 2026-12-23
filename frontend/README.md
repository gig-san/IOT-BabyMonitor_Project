# Baby Monitor · Angular 21

Za početak možeš isprobati cijeli prikaz bez ESP32 i bez prijave. U projektu su i pozivi za BabyMonitor.API. Postojeći backend se instaliranjem ovog projekta ne mijenja.

## Pokretanje na Windowsu ili Macu

1. Raspakuj ZIP i stavi folder `frontend` pored foldera `backend` u projektu `IOT-BabyMonitor_Project`. U VS Codeu otvori baš `frontend`. Odmah trebaš vidjeti `package.json`, `public` i `src`. Ako koristiš Node na Macu, otvori folder u macOS-u. Za Windows koristi Node iz Windowsa. Projekat je provjeren na Node.js 24.
2. Otvori **Terminal → New Terminal**. Komande ispod pokreni redom. Prva instalira pakete i traži internet. Druga pokreće stranicu. Sljedeći put dovoljno je pokrenuti drugu.

```sh
npm ci
npm start
```

Otvori [localhost:4200](http://localhost:4200) ili adresu iz terminala. Za zaustavljanje pritisni Ctrl+C u terminalu.

## Prvi prolazak kroz demo

1. Klikni **Isprobaj demo** pa **Kratak zvuk**. Na kartici ćeš vidjeti šta se čulo. Broj buđenja ostaje isti. Promijeni svjetlost u izborniku da vidiš sva četiri opisa.
2. Klikni **Trajan zvuk** i zatim **Beba je budna**. U historiji nastaje jedno buđenje. Klik na **Beba je zaspala** dopuni isti zapis trajanjem. Ako klikneš **Nije buđenje**, historija se neće promijeniti.

Demo koristi pripremljene primjere. Prekidači mijenjaju samo probne podatke. Ponovnim ulaskom u demo sve se vraća na početak.

## Prva Angular lekcija kroz jedno dugme

Otvori `src/app/modules/monitor/dashboard`. Tri fajla zajedno čine stranicu Pregled.

| Fajl | Uloga |
| --- | --- |
| `dashboard.component.html` | HTML određuje gdje se vide temperatura, zvuk, svjetlost i dugmad. |
| `dashboard.component.scss` | SCSS određuje boje, razmake i raspored. Možeš pisati CSS koji već znaš. |
| `dashboard.component.ts` | TypeScript je JavaScript s tipovima podataka. Ovdje su varijable, funkcije i veze s drugim dijelovima aplikacije. |

U HTML-u pronađi dugme za potvrdu. Skraćeni primjer pokazuje kako su HTML i TypeScript povezani.

```html
<button (click)="room.confirm()">Beba je budna</button>
```

U običnom JavaScriptu bi na dugme dodala `addEventListener('click', ...)`. Ovdje Angular na klik pozove funkciju `confirm()`. Ona je u `src/app/modules/monitor/room.service.ts` i poziva `log.confirm(...)`. Funkcija u `wake-log.service.ts` pamti vrijeme buđenja, a `wake-list.component.html` prikazuje zapise. Sve tri stranice koriste isti dnevnik dok traje prijava.

Izraz `{{ room.sound }}` u HTML-u ispisuje trenutni tekst kartice Zvuk. Kada se vrijednost promijeni, Angular sam osvježi prikaz. Za praćenje toka možeš u VS Codeu držati Ctrl na Windowsu ili Command na Macu i kliknuti naziv funkcije.

## Šta se događa nakon stvarne prijave

- `proxy.conf.json` preusmjerava lokalne zahtjeve pod `/api` na `https://iot-babymonitor-production.up.railway.app`. Za ulazak koristi svoje podatke za Baby Monitor. Token je u memoriji do odjave, isteka ili ponovnog učitavanja stranice. Ne upisuj lozinku ili token u kod.
- Nakon prijave prekidači šalju stvarne komande uređajima. Poslana komanda čeka potvrdu preko API-ja. Označavanje serverske obavijesti kao pročitane također mijenja stanje na backendu.
- Frontend traži najnovija mjerenja dok je aplikacija vidljiva, približno svakih deset sekundi. Stara ili nedostupna očitanja dobiju oznaku **Bez očitanja**. Za vrijeme bez oznake zone pretpostavlja se UTC.
- Prikaz temperature koristi °C. Za svjetlost postoje četiri opisa. Nema grafikona temperature. Za procjenu zvuka koristi se samo nekoliko posljednjih očitanja tog senzora.
- **Buđenja se čuvaju lokalno.** U trenutnom API-ju nema poziva za upis buđenja. Dnevnik pamti samo vrijeme početka i kraja u `localStorage` pod korisničkim imenom. Ostaje poslije odjave u istom pregledniku na istoj adresi. Brisanje podataka stranice ga briše. Ne prenosi se na drugi uređaj, u drugi preglednik ili u Railway bazu. Na zajedničkom računaru osoba koja ima pristup profilu preglednika može pročitati te podatke. Demo ne otvara taj dnevnik.
- Upozorenje na mogući plač prikazuje se u aplikaciji. Serverske obavijesti i pravila automatizacije API-ja rade zasebno. Frontend ne šalje pozadinska upozorenja kad je zatvoren.

## Kada budeš imala komponente

U `src/app/modules/monitor/sensor-status.ts` objekat `calibration` sadrži privremene vrijednosti za vježbu. Pretpostavljen je raspon 0–4095, ili 0–100 kada API navede postotke. Svjetlost se dijeli na četiri nivoa s granicama na 10, 40 i 75 posto raspona. Ako vrijednost opada na svjetlu, postavi `reverseLight` na `true`.

Za zvuk se pretpostavlja da veća vrijednost znači glasniji zvuk. Prvo izmjeri kako tvoj senzor reaguje u tišini i na više kratkih zvukova. Ako mikrofon šalje trenutni napon, ESP32 treba izračunati jačinu iz više brzih uzoraka prije slanja mjerenja. Samo očitanje napona ne mora predstavljati glasnoću.

Probni prag za zvuk je 15 posto raspona. Za **Mogući plač** najnovije očitanje i barem još dva od prethodna tri moraju preći prag ili mu biti jednaka. Provjeravaju se i vremenski razmaci iz postavki mjerenja. Jedan glasni uzorak uz tišinu ne aktivira ovu procjenu. Pragovi još nisu kalibrirani. Senzor može registrovati i druge zvukove, pa roditelj potvrđuje buđenje. Projekat je za vježbu i ne zamjenjuje nadzor odrasle osobe.

## Provjera i objava

`npm test` pokreće testove za zvuk, svjetlost, tekst obavijesti i trajanje buđenja. `npm run build` pravi fajlove za objavu u `dist/baby-monitor/browser`. Razvojni proxy važi uz `npm start`. Za buduću objavu treba podesiti prosljeđivanje `/api` na serveru ili staviti punu HTTPS adresu s nastavkom `/api` u `src/environments/environment.ts` i dozvoliti adresu frontenda u CORS postavkama backenda.

Provjera je urađena s demom i simuliranim odgovorima API-ja. Stvarna prijava, pragovi na senzoru i izvršavanje komandi na ESP32 ostaju za probu s opremom.
