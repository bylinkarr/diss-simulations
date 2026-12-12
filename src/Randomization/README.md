# Generátory náhodných hodnôt

Knižnica .NET 10 v menovom priestore `Diss.Randomization`, spoločná pre oba modely.

| Trieda | Rozdelenie / rozhranie |
|---|---|
| `RandomBase` | Rovnomerné spojité alebo diskrétne rozdelenie z `RandomData` |
| `RandomEmpiric` | Výber intervalu podľa pravdepodobnosti a generovanie v ňom |
| `RandomExpo` | Exponenciálne rozdelenie, parameter λ > 0 |
| `RandomTriangular` | Trojuholníkové rozdelenie: min < max, modus v rozsahu |

`RandomBase.GetDouble()` používa rozsah `[Param1, Param2)`; diskrétna verzia `GetInt()` rovnaký celočíselný rozsah. Volaj metódu zodpovedajúcu režimu generátora. Seed 0 v `RandomBase` znamená náhodnú inicializáciu.

`RandomEmpiric` vyžaduje nezáporné pravdepodobnosti so súčtom 1. Zoznam seedov môže byť prázdny, môže obsahovať jeden seed pre každý interval alebo navyše jeden seed pre výber intervalu. `GetRandomBase()` vyberie generátor; následne volaj jeho `GetDouble()` alebo `GetInt()`.

`RandomExpo.Test(filePath)` a `RandomTriangular.Test(filePath)` exportujú 50 000 hodnôt na zadanú cestu. Pred použitím vytvor cieľový priečinok.
