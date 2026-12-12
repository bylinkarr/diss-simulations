# Model výroby nábytku

`FurnitureCore` je udalostný model nad `EventCore` a spoločnými generátormi. Konštruktor prijíma horizont, nastavenie spomalenia, počty pracovníkov A/B/C, nastavenie výpisu, režim jednej replikácie a voliteľný seed.

Triedy v `Furniture/Events` spracúvajú objednávky, materiál, pracovné operácie a presuny. Štatistiky v `StatisticG` obsahujú priemer, výberovú smerodajnú odchýlku, intervaly spoľahlivosti a zaťaženie skupín. Pri menej než dvoch pozorovaniach sa interval nevyhodnocuje.

Callbacky sú voliteľné. Pred každou replikáciou sa čistia rady, kalendár a stav modelu; agregované štatistiky sa čistia na začiatku `Simulate`. Knižnica neodkazuje na WPF ani na grafy.

[Návod na aplikáciu](../../apps/Furniture/README.md).
