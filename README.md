# Programy C#

Repozytorium zawiera 12 niezależnych ćwiczeń konsolowych, projekt `palindrom` oraz pięć aplikacji desktopowych.

## Wymagania

Do uruchamiania kodu źródłowego potrzebny jest .NET 10 SDK. Jeśli nie masz go zainstalowanego, otwórz CMD i wpisz:

```cmd
winget install --id Microsoft.DotNet.SDK.10 -e
```

Po zakończeniu instalacji zamknij CMD, otwórz nowe okno i sprawdź instalację poleceniem `dotnet --version`.

## Uruchamianie programu

Otwórz `palindrom.slnx` w Visual Studio albo z terminala uruchom wybrany projekt, na przykład:

```powershell
dotnet run --project 01_Palindrom/01_Palindrom.csproj
```

Uruchom wybrane polecenie w terminalu otwartym w głównym folderze repozytorium:

1. **Palindrom**
   ```powershell
   dotnet run --project 01_Palindrom/01_Palindrom.csproj
   ```
2. **Bubble Sort**
   ```powershell
   dotnet run --project 02_BubbleSort/02_BubbleSort.csproj
   ```
3. **Silnia i Fibonacci**
   ```powershell
   dotnet run --project 03_Silnia_Fibonacci/03_Silnia_Fibonacci.csproj
   ```
4. **Konwerter**
   ```powershell
   dotnet run --project 04_Konwerter/04_Konwerter.csproj
   ```
5. **Samogłoski i spółgłoski**
   ```powershell
   dotnet run --project 05_Samogloski_Spolgloski/05_Samogloski_Spolgloski.csproj
   ```
6. **Suma cyfr**
   ```powershell
   dotnet run --project 06_Suma_Cyfr/06_Suma_Cyfr.csproj
   ```
7. **Odwrócenie tekstu**
   ```powershell
   dotnet run --project 07_Odwrocenie_Tekstu/07_Odwrocenie_Tekstu.csproj
   ```
8. **Zgadnij liczbę**
   ```powershell
   dotnet run --project 08_Zgadnij_Liczbe/08_Zgadnij_Liczbe.csproj
   ```
9. **Kalkulator BMI**
   ```powershell
   dotnet run --project 09_Kalkulator_BMI/09_Kalkulator_BMI.csproj
   ```
10. **Licznik znaków**
    ```powershell
    dotnet run --project 10_Licznik_Znakow/10_Licznik_Znakow.csproj
    ```
11. **System bankowy OOP**
    ```powershell
    dotnet run --project 11_System_Bankowy_OOP/11_System_Bankowy_OOP.csproj
    ```
12. **Książka adresowa OOP**
    ```powershell
    dotnet run --project 12_Ksiazka_Adresowa_OOP/12_Ksiazka_Adresowa_OOP.csproj
    ```

## Aplikacje Android (Java)

Cztery natywne aplikacje Android są osobnymi modułami w folderze `14_Aplikacje_Android` i korzystają wyłącznie z API Androida. Otwórz folder `14_Aplikacje_Android` w Android Studio, poczekaj na synchronizację Gradle i uruchom wybrany moduł (`calculator`, `shoppinglist`, `unitconverter` lub `quiz`) na emulatorze albo urządzeniu. Wymagane są Android Studio, Android SDK Platform 35 i JDK 17. Szczegóły znajdują się w [instrukcji Android](14_Aplikacje_Android/README.md).

- `calculator` — działania +, −, ×, ÷.
- `shoppinglist` — dodawanie, usuwanie i oznaczanie pozycji; lista jest zapisywana na urządzeniu.
- `unitconverter` — temperatura, długość i masa.
- `quiz` — 5 pytań, wynik punktowy i procentowy.

## Aplikacje desktopowe

Pięć aplikacji graficznych znajduje się osobno w folderze `13_Aplikacje_Desktopowe`. Uruchom wybrane polecenie z głównego folderu repozytorium (Windows; wymagane .NET 10 SDK):

- **Kalkulator:** `dotnet run --project 13_Aplikacje_Desktopowe/Kalkulator/Kalkulator.csproj`
- **Notatnik:** `dotnet run --project 13_Aplikacje_Desktopowe/Notatnik/Notatnik.csproj`
- **Lista zadań:** `dotnet run --project 13_Aplikacje_Desktopowe/ListaZadan/ListaZadan.csproj`
- **Konwerter temperatury:** `dotnet run --project 13_Aplikacje_Desktopowe/KonwerterJednostek/KonwerterJednostek.csproj`
- **Mini-quiz:** `dotnet run --project 13_Aplikacje_Desktopowe/MiniQuiz/MiniQuiz.csproj`

Możesz też otworzyć `palindrom.slnx` w Visual Studio i uruchomić wybrany projekt desktopowy.

Gotowe aplikacje dla Windows 64-bit pobierzesz z [GitHub Releases v3.0.0](https://github.com/Papnachi/CSharpExercises/releases/tag/v3.0.0). Rozpakuj `CSharpExercises-Desktop-win-x64.zip` i uruchom plik `.exe` wybranej aplikacji. Nie wymaga to instalacji .NET.

## Gotowe programy dla Windows

Pobierz `CSharpExercises-win-x64.zip` z [GitHub Releases](https://github.com/Papnachi/CSharpExercises/releases/tag/v2.0.0), rozpakuj archiwum i uruchom plik `.exe` z folderu wybranego ćwiczenia. Ta paczka działa na Windows 64-bit i nie wymaga instalacji .NET.
