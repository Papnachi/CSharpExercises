# Aplikacje Android (Java)

Projekt zawiera cztery niezależne aplikacje Android napisane w Javie i oparte wyłącznie na wbudowanych API Androida. Nie używa dodatkowych bibliotek.

## Otwieranie w Android Studio

1. Zainstaluj Android Studio wraz z Android SDK Platform 35.
2. W Android Studio wybierz **Open** i wskaż ten folder (`14_Aplikacje_Android`).
3. Poczekaj na synchronizację Gradle.
4. Wybierz moduł w konfiguracji uruchamiania i uruchom go na emulatorze albo urządzeniu z Androidem.

Moduły aplikacji:

- `calculator` — kalkulator z dodawaniem, odejmowaniem, mnożeniem, dzieleniem, liczbami dziesiętnymi i zmianą znaku.
- `shoppinglist` — lista zakupów/zadań zapisywana lokalnie na urządzeniu; można dodawać, usuwać i oznaczać pozycje.
- `unitconverter` — konwersja temperatury, długości i masy.
- `quiz` — pięć pytań wielokrotnego wyboru, wynik punktowy i procentowy oraz ponowna próba.

Każdy moduł można zbudować osobno w Android Studio. W CMD otwartym w tym folderze APK można zbudować poleceniami:

```cmd
gradlew.bat :calculator:assembleDebug
gradlew.bat :shoppinglist:assembleDebug
gradlew.bat :unitconverter:assembleDebug
gradlew.bat :quiz:assembleDebug
```

APK dla wybranego modułu znajdziesz w `MODUŁ\build\outputs\apk\debug\`.
