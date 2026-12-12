# Architektúra

```mermaid
flowchart LR
  WUI[Sklad WPF] --> W[Warehouse]
  FUI[Nábytok WPF] --> F[Furniture]
  W --> S[Simulation]
  F --> S
  W --> R[Randomization]
  F --> R
  T[Verification] --> W
  T --> F
```

Modely a spoločné jadro sú knižnice `net10.0`. UI projekty cielia na `net10.0-windows` a používajú WPF a LiveCharts. Grafické callbacky sa prenášajú na dispatcher okna, samotný model beží v pracovnej úlohe.

Počas behu sú parametre a ďalšie spustenie zablokované. Ukončenie okna požiada model o zastavenie a počká na pracovnú úlohu. Štýl obsluhy udalostí zostáva priamy; doménové pravidlá sú v modelových knižniciach.

`samples/custom.txt` sa kopíruje k aplikácii skladu. Projekty nemajú absolútne cesty na školské priečinky. NuGet a zostavovacie medzisúbory sa neukladajú do Gitu.
