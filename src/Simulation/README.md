# Simulačné jadro

Knižnica .NET 10 bez grafických závislostí. Menový priestor: `Diss.Simulation`.

`SimulatedCore` definuje fázy `BeforeSimulation`, `BeforeReplication`, `Replication`, `AfterReplication` a `AfterSimulation`. `Simulate(count)` vyžaduje kladný počet replikácií; `CompletedReplications` počíta len dokončené behy. Príznak `Stop` umožňuje ukončenie z iného vlákna.

`EventCore` pridáva kalendár s prioritou `(čas, poradie vloženia)`, takže udalosti v rovnakom čase majú stabilné poradie. `AddEvent` odmieta nečíselné a nekonečné časy aj udalosť pred aktuálnym časom. Odvodený model vyčistí kalendár cez `ClearCalendar()` pred naplánovaním novej replikácie.

`Freeze` pozastaví spracovanie a `Stop` ho ukončí aj počas pauzy. Udalosti na horizonte `MaxSimulatedTime` a po ňom sa nevykonajú. Výnimka v udalosti sa prenáša volajúcemu.

Ukážky použitia sú v `WareHouseCore`, `FurnitureCore` a [testoch](../../tests/Verification/README.md).
