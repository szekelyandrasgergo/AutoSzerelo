# Autószerelő Munkanyilvántartó

Ez a projekt egy autószerelő műhely adminisztrációs rendszere, amely az ügyfelek és a hozzájuk tartozó munkák nyilvántartására szolgál. A rendszer teljes körű CRUD műveleteket biztosít, munkaóra-becslést végez, és egy interaktív naptárral segíti a műhely mindennapi munkáját.

## Technológiák
- **Backend:** ASP.NET Core Web API (.NET 10)
- **Frontend:** Blazor WebAssembly Standalone App (.NET 10)
- **Adatbázis:** SQLite (Entity Framework Core)
- **Tesztek:** xUnit, NSubstitute, Microsoft.Data.Sqlite (memóriabeli adatbázis)
- **Egyéb:** Bootstrap (UI), Swagger/OpenAPI (API tesztelés)

## Projektstruktúra
- `AutoSzerelo.Server` – A Web API, az üzleti logika és az adatbázis kezelés.
- `AutoSzerelo.Client` – A Blazor kliens, ami az admin felületet biztosítja.
- `AutoSzerelo.Shared` – A közös modellek (Customer, Job) és validációs szabályok.
- `AutoSzerelo.Tests` – A Unit tesztek a Service-ekre és Controller-ekre.

## Főbb funkciók
- **Ügyfelek kezelése:** Új ügyfél felvétele, listázása, szerkesztése, törlése (törlésvédelemmel, ha van hozzá tartozó munka). Az email cím egyedisége biztosított (nem lehet két azonos email című ügyfél).
- **Munkák kezelése:** Új munka felvétele, szerkesztése, törlése, állapotváltás (csak előre: Felvett -> Elvégzés alatt -> Befejezett). A munka felvételénél a legördülő menüben az ügyfél neve mellett az email címe is megjelenik, így a névütközések egyértelműen kezelhetők.
- **Munkaóra esztimáció:** A feladatleírásban megadott képlet alapján történik a becslés (kategória * kor * súlyosság * leterheltség).
- **Élő költségszámítás:** A becsült órák és a súlyosság alapján számított óradíj (1500/1750/2000 Ft) élőben frissül az űrlapokon.
- **Naptár:** Heti bontású naptár, ami a munkákat a valós ütemezés (8:00-16:00, hétvégék kihagyása) szerint jeleníti meg.
- **Dashboard:** Statisztikák (ügyfelek, aktív munkák, várható és tényleges bevétel) havi/éves szűrővel.
- **Keresés:** A munkák listája rendszám alapján (kis- és nagybetűtől, kötőjeltől és szóköztől függetlenül) továbbá az ügyfelek neve alapján, az ügyfelek listája név alapján szűrhető.

## Futtatás
1. Nyisd meg a solution-t a Visual Studio-ban vagy a Riderben.
2. Állítsd be a `AutoSzerelo.Server` projektet indítási projektként.
3. Indítsd el a szervert (F5 vagy Run).
4. A böngészőben nyisd meg a `http://localhost:8001` címet (a pontos portot a szerver terminálja írja ki).

*(A szerver Hosted módban fut, így a Blazor klienst is kiszolgálja, nem kell külön indítani.)*

## Tesztek futtatása
A tesztek a Riderben vagy a terminálból is futtathatók:
```bash
dotnet test
```

## Készítette
Székely András Gergő