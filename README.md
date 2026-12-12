# DISS · Simulačné modely

Dva projekty z predmetu **Diskrétna simulácia** v C#: zásobovanie skladu a udalostná simulácia výroby nábytku. Oba modely majú samostatné WPF aplikácie, spoločné generátory náhodných čísel a simulačné jadro.

| Projekt | Model | Návod |
|---|---|---|
| DISS 1 · Zásobovanie skladu | Dodávatelia, týždenné dodávky, dopyt a náklady pri piatich stratégiách | [Warehouse](apps/Warehouse/README.md) |
| DISS 2 · Výroba nábytku | Objednávky, pracoviská, skupiny stolárov, rady a čas dokončenia | [Furniture](apps/Furniture/README.md) |

## Spustenie

Potrebuješ **Windows a .NET 10 SDK**. Solution `DISS.slnx` možno zostaviť z terminálu alebo otvoriť v IDE s podporou .NET 10 a SLNX.

```powershell
dotnet build DISS.slnx -c Release
dotnet run --project apps/Warehouse -c Release
dotnet run --project apps/Furniture -c Release
```

Príkazy spúšťaj z koreňa repozitára. Obnovenie balíkov pri prvom zostavení potrebuje internet. Aplikácie používajú NuGet balík `LiveCharts.Wpf 0.9.7`; vzhľadom na jeho cieľový .NET Framework môže NuGet vypísať upozornenie NU1701. Knižnice modelov a automatické testy grafický balík nepotrebujú.

## Prvé skúšanie

- **Sklad:** nechaj stratégiu A, spusti 1000 replikácií a sleduj priemerné náklady. Tlačidlo **Jedna replikácia** zobrazí denné náklady.
- **Nábytok:** na začiatok zadaj 20 replikácií, výpis každú 1. a skupiny pracovníkov A = 2, B = 2, C = 18. **Jedna replikácia** prepne aplikáciu do živého priebehu, ktorý môžeš pozastaviť a zastaviť.
- **Seed:** rovnaký seed a rovnaké parametre reprodukujú rovnakú postupnosť v rámci rovnakého prostredia .NET. Prázdne pole používa náhodnú inicializáciu.
- **Graf od (%):** skrýva úvodné body grafu. Neodstraňuje replikácie z priemerov ani zo štatistík.

![Zásobovanie skladu](docs/images/warehouse.png)

## Knižnice

| Knižnica | Účel |
|---|---|
| [Randomization](src/Randomization/README.md) | Rovnomerné, empirické, exponenciálne a trojuholníkové rozdelenie |
| [Simulation](src/Simulation/README.md) | Životný cyklus replikácií a kalendár udalostí |
| [Warehouse](src/Warehouse/README.md) | Doménový model skladu a dodávateľských stratégií |
| [Furniture](src/Furniture/README.md) | Doménový model výrobného procesu a štatistiky |

Aplikácie odkazujú na modely cez `ProjectReference`. Knižnice nemajú závislosť od WPF. Prehľad závislostí je v [architektúre](docs/ARCHITECTURE.md).

## Overenie

```powershell
dotnet run --project tests/Verification -c Release
```

Kontroly preverujú rozdelenia a ich hranice, opakovateľnosť seedov, poradie udalostí, koniec simulovaného času, zastavenie pri pauze, stratégie skladu, model nábytku a výpočet štatistík. Pri chybe proces skončí neúspešným návratovým kódom. Viac v [návode na testy](tests/Verification/README.md).

GitHub Actions vykonáva zostavenie a overenie na Windows.

Autor: **Peter Neupauer**. NuGet balíky podliehajú vlastným licenčným podmienkam. Repozitár neurčuje spoločnú open source licenciu.
