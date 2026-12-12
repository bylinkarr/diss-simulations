# DISS 1 · Zásobovanie skladu

Model skladu tlmičov, brzdových doštičiek a svetiel s dvoma dodávateľmi. Sleduje náklady zásob a pokuty za neuspokojený dopyt.

```powershell
dotnet run --project apps/Warehouse -c Release
```

## Ovládanie

1. Vyber počet replikácií a počet týždňov jednej replikácie. Predvolených 30 týždňov predstavuje 210 simulovaných dní.
2. Vyber stratégiu. **A** používa prvého dodávateľa, **B** druhého. **C** a **D** striedajú dodávateľov po týždňoch s opačným začiatkom.
3. **Stratégia z plánu** používa vybraný textový súbor. Tlačidlo **Vybrať plán…** otvorí výber súboru. Pre ostatné stratégie sa plán nevyžaduje.
4. **Spustiť replikácie** zobrazuje priebežný priemer celkových nákladov za celú replikáciu. **Jedna replikácia** vykreslí jednotlivé denné náklady a výsledkom je ich súčet.
5. **Zastaviť** ukončí výpočet; neúplná replikácia sa nezapočíta medzi dokončené. Pri zatváraní okna aplikácia počká na ukončenie výpočtu.

**Graf od (%)** ovplyvňuje len vykresľovanie, nie výpočet priemeru. **Výpis každú N-tú** musí byť kladné celé číslo. Pri veľkom počte replikácií použi väčšie N, aby vykresľovanie nespomaľovalo výpočet.

## Vlastný plán

Súbor obsahuje jeden riadok pre každý simulovaný týždeň:

```text
dodávateľ,počet_tlmičov,počet_doštičiek,počet_svetiel
```

Hlavička sa do súboru nezapisuje. Dodávateľ `0` znamená prvého a `1` druhého. Množstvá sú nezáporné celé čísla. Príklad:

```text
1,50,60,30
0,100,200,150
```

[Ukážkový plán](../../samples/custom.txt) má 30 týždňov a zostavenie ho skopíruje vedľa aplikácie ako `custom.txt`. Relatívna cesta sa vyhodnocuje od priečinka spustenej aplikácie.

Dodávky sa spracúvajú v pondelok a dopyt v piatok. Pravdepodobnosť dodania sa mení podľa dodávateľa a časti simulovaného obdobia. Vstupné distribúcie a sadzby sú v `src/Warehouse/WareHouseCore.cs` a doménových triedach `WareHouse`.

![Sklad](../../docs/images/warehouse.png)
