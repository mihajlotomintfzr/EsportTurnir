# E-Sport Turnir Menadžer

Desktop Windows Forms (.NET 10.0) aplikacija za organizaciju, vođenje i praćenje e-sport turnira, realizovana u troslojnoj arhitekturi sa MS SQL Server bazom podataka.

## Arhitektura rešenja (`EsportTurnir.slnx`)
- **Models** – domenski OOP modeli (`Ucesnik`, `Igrac`, `Trener`, `Tim`, `Mec`, `GrupniMec`, `EliminacioniMec`, `Korisnik`, `BazaPodataka`)
- **Data** – pristup MS SQL Server bazi (`SqlRepozitorijum`, parametrizovani upiti i SQL transakcije)
- **BusinessLogic** – poslovna logika turnira (`TurnirService`: validacije, grupna faza, plej-of, automatsko finale, MVP i šampion)
- **UI** – Windows Forms korisnički interfejs (`LoginForm`, `Form1` sa 4 kartice i kontrolom pristupa po ulozi)
- **Database** – SQL skripta `EsportTurnirDB.sql` (5 tabela sa primarnim/stranim ključevima i `CHECK` ograničenjem `TimA <> TimB`)
- **Testovi** – specifikacija i izveštaj black-box testiranja (`Test_Slucajevi_EsportTurnir.xlsx` + 8 dokaza, **4/4 PASS**)
- **Dokumentacija** – seminarski rad (`Seminarski_rad_EsportTurnir.docx`)

## Pokretanje aplikacije
1. Pokrenuti `Database/EsportTurnirDB.sql` u SQL Server Management Studio (SSMS 19) nad lokalnom instancom `.\SQLEXPRESS`.
2. Proveriti konekcioni string `EsportBaza` u fajlu `UI/App.config`.
3. Otvoriti `EsportTurnir.slnx` u Visual Studio 2026 i pokrenuti projekat `UI`.

## Test nalozi
- **Administrator:** `admin` / `admin123` (puna prava upravljanja turnirom)
- **Gledalac:** `gost` / `gost123` (samo pregled i pretraga igrača)

## Tim i uloge
- **Mihajlo Tomin (SI 20/23)** – korisnički interfejs (`UI`), delovi poslovne logike (`BusinessLogic`, ispravka `TC-04`), funkcionalno i regresiono testiranje, integracija i dokumentacija
- **Viktor Sič (SI 7/23)** – baza podataka (`EsportTurnirDB.sql`), sloj pristupa podacima (`Data`, ispravka `TC-01`), domenski modeli (`Models`), deo poslovne logike i dokumentacija

## Licenca
Projekat je objavljen pod [MIT licencom](LICENSE).
