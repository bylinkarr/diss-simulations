# DISS 2 · Výroba nábytku

Udalostný model objednávok stolov, stoličiek a skríň. Obsahuje skupiny pracovníkov A/B/C, prípravu materiálu, rezanie, morenie a lakovanie, montáž, balenie a presuny.

```powershell
dotnet run --project apps/Furniture -c Release
```

## Ovládanie

1. Zadaj počet replikácií a pracovníkov v každej skupine. UI vyžaduje aspoň jedného pracovníka v každej skupine. Predvolené zloženie je A = 2, B = 2, C = 18.
2. **Spustiť replikácie** vykoná dávkový beh. Záložka **Replikácie** ukazuje priemerný čas dokončených objednávok a počet nezačatých objednávok na konci replikácie. Čas v súhrne je v hodinách, graf je v minútach.
3. **Štatistiky pracovníkov** obsahujú výsledky skupín a jednotlivých pracovníkov.
4. **Jedna replikácia** spustí živý priebeh. Záložka **Priebeh replikácie** zobrazuje čas, rady, dostupných pracovníkov a priebežné výsledky. **Stolári a objednávky** a **Miesta** zobrazujú podrobnosti aktuálneho stavu.
5. Posuvníky upravujú krok simulovaného času v minútach a čakanie medzi krokmi v milisekundách. Vyšší krok a menšie čakanie zrýchlia sledovanie priebehu.
6. **Pozastaviť** sa prepne na **Pokračovať**. **Zastaviť** funguje aj počas pozastavenia. Rozpracovaná replikácia sa nezapočíta do agregovaných výsledkov.

Horizont jednej replikácie je 119 520 simulovaných minút. Kalendár spracúva udalosti pred týmto horizontom. Zobrazený kalendár používa pracovný deň s dĺžkou 480 minút, päť dní v týždni a začiatok o 06:00.

**Graf od (%)** skrýva len úvodné body grafu. Všetky dokončené replikácie zostávajú v priemeroch. Pole **Seed** je voliteľné. Na zobrazenie intervalu spoľahlivosti sú potrebné aspoň dve pozorovania; pri jednej hodnote sa zobrazí len priemer s vysvetlením.

Údaje sú v pamäti počas behu aplikácie. Model nemá uloženie rozpracovanej simulácie na disk. Pri porovnávaní personálnych variantov používaj rovnaký horizont, počet replikácií a seed; zmena variantu môže zmeniť aj poradie spotrebovania náhodných hodnôt.

![Dávkový beh](../../docs/images/furniture.png)

![Živý priebeh](../../docs/images/furniture-live.png)
