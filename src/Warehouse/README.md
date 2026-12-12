# Model skladu

`WareHouseCore` obsahuje päť stratégií zásobovania a používa knižnice `Simulation` a `Randomization`. Doménové triedy ostávajú v menových priestoroch `DISS_SEM1_Neupauer`.

Konštruktor prijíma počet týždňov, stratégiu, počet úvodných replikácií bez vykreslenia, interval výpisu a voliteľne režim jednej replikácie, seed a cestu k vlastnému plánu. `Simulate(count)` možno volať aj bez UI; callbacky sú voliteľné.

`OnUpdateChart` odovzdáva súčet nákladov a počet dokončených replikácií. `UpdateOneChart` odovzdáva denný náklad, deň týždňa a kumulatívny náklad. `AverageCost` obsahuje priemer dokončených replikácií.

[Návod na aplikáciu a formát plánu](../../apps/Warehouse/README.md).
