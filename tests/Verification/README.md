# Automatické overenie

```powershell
dotnet run --project tests/Verification -c Release
```

Konzolový projekt bez WPF a externého testovacieho frameworku. Obsahuje 100 059 kontrol, prevažne hraníc hodnôt generátorov nad pevnými seedmi.

- Generátory: rozsahy, opakovateľnosť, empirické váhy a približné teoretické priemery exponenciálneho a trojuholníkového rozdelenia.
- Kalendár: stabilné poradie pri zhodnom čase, čistenie medzi replikáciami, časový horizont, odmietnutie neplatných časov a prenos výnimky z udalosti.
- Ovládanie: zastavenie simulácie, ktorá čaká počas pauzy.
- Sklad: všetky stratégie, opakovateľnosť seedov, denný súčet a kontrola plánu.
- Nábytok: dokončené objednávky, seed, počty replikácií a čistenie agregovaných štatistík.
- Štatistiky: priemer, výberová smerodajná odchýlka a Studentov interval pre známu vzorku.

Pri chybe sa vyhodí výnimka a proces skončí neúspešným návratovým kódom. Dočasný plán skladu sa vytvára v unikátnom dočasnom priečinku a po kontrole sa odstráni.

Testy nenahrádzajú validáciu modelov voči reálnym prevádzkovým dátam. Náhodné generátory používajú implementáciu `System.Random`; reprodukovateľnosť porovnávaj v rovnakom prostredí .NET.
