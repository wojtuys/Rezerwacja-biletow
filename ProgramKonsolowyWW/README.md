# System rezerwacji biletow

## O projekcie:
Program, w ktorym mozna dodawac wydarzenia, rezerwowac na nie bilety, anulowac rezerwacje, wyswietlac cala liste wydarzen i zapisuje wszystkie dane do pliku tekstowego

## Jak odpalić program?
1. Pobrac pliki mojego projektu z GitHuba
2. Otwórz projekt w Visual Studio, Kod jest podzielony na dwa pliki: `Program.cs` i `SystemRezerwacji.cs` w folderze `ProgramKonsolowyWW`
3. Na górnym pasku kliknij zielony przycisk "Start"
4. Otworzy się czarne okienko z menu (od 1 do 7). Wpisuj odpowiednia liczbe i klikaj enter

## Klasy

### Klasa `Wydarzenie`
Klasa która przechowuje informacje o jednym, konkretnym wydarzeniu.
**Zmienne:**
- `Nazwa` - jak nazywa się wydarzenie (string)
- `Data` - kiedy się odbywa
- `LiczbaMiejsc` - ile jest łącznie miejsc (int)
- `LiczbaZar` - ile biletów już kupiono

**Metody:**
- `Rezerwacje(int liczba)` - rezerwuje miejsca. Program sprawdza if, czy wystarczy miejsc
- `AnulowanieRezerwacji(int liczba)` - odejmuje zajęte miejsca, kiedy ktoś rezygnuje z biletów
- `WolneMiejsca()` - odejmuje zarezerwowane miejsca od wszystkich i zwraca wynik
- `Informacje()` - streszcza wszystko w jeden tekst

### Klasa `SystemRezerwacji`
Trzyma wszystkie wydarzenia w jednym miejscu i obsługuje pliki
**Właściwości:**
- `wydarzenia` - specjalna lista `List<Wydarzenie>`, do której wrzuca obiekty wydarzen, które dodaje użytkownik

**Metody:**
- `DodajWydarzenie(Wydarzenie wydarzenie)` - wrzuca nowe wydarzenie na listę.
- `WyswietlWydarzenia()` - przechodzi pętlą `for` przez całą listę i wyświetla wydarzenia po kolei.
- `ZnajdzWydarzenie(string nazwa)` - szuka wydarzenia po nazwie. 
- `ZapiszDoPliku(string nazwaPliku)` - bierze całą listę i po kolei zapisuje do pliku `.txt`. Poszczególne dane oddzielam średnikami (`;`).
- `WczytajZPliku(string nazwaPliku)` - otwiera mój plik, odczytuje linijki, dzieli tekst tam, gdzie są średniki i znow odtwarza obiekty wydarzeń w pamięci.

## Przykłady z działania programu

**jak dodac wydarzenie:**
```
wybierz opcje 1-7: 1
podaj nazwe: Koncert Rockowy
podaj date (dzien-miesiac-rok): 20-11-2026
Podaj liczbe miejsc: 100
dodano wydarzenie
```

**kiedy ktos probuje kupic za duzo biletow:**
```
wybierz opcje 1-7: 3
podaj nazwe wydarzenia: Koncert Rockowy
ile miejsc zarezerwowac? 150
nie ma tylu miejsc miejsc
```

**Prawidłowa rezerwacja i sprawdzenie listy:**
```
wybierz opcje 1-7: 3
podaj nazwe wydarzenia: Koncert Rockowy
ile miejsc zarezerwowac? 2
zarezerwowano
```
```
wybierz opcje 1-7: 2
wydarzenie: Koncert Rockowy | data: 20-11-2026 | miejsca ogółem: 100 | zarezerwowane: 2 | wolne: 98
```

---
**Autor: Wojciech Walaszczyk**   
**Data wykonania 08-12-2026:** 