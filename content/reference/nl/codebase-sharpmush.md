---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: Een MUSH-server, geschreven in C# op .NET, die PennMUSH-softcode draait. De auteur beheert ook deze site.
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSH wordt geschreven door dezelfde persoon die deze site beheert. Alles wat hieronder gemeten
is, komt van de crawler, net als op elke andere codebasepagina, en de spellen die het draaien worden
vermeld volgens dezelfde regels als elk ander spel.

Het is een MUSH-server, vanaf nul geschreven in C# op .NET, en geen fork van iets. Hij draait
PennMUSH-softcode, met de verschillen die zijn eigen documentatie opsomt, en importeert databases
van PennMUSH, TinyMUX en RhostMUSH. Naast de telnet-poort levert hij een webportaal en een
Discord-brug mee, zodat hetzelfde spel gespeeld kan worden vanuit een MU\*-client, een browser en
een Discord-kanaal.

## Hoe het er van buiten uitziet

Anders dan het grootste deel van de MUSH-familie antwoordt SharpMUSH op MSSP via telnet-optie 70.
Zijn rapport geeft `CODEBASE` op als `SharpMUSH` gevolgd door de versie, en zet `FAMILY` op
`TinyMUD`. Dat klopt, maar het zegt geen MUSH, dus deze site deelt SharpMUSH op basis van de naam
van de codebase in bij de groep [MUSH](/reference/mush-mud-muck-moo). Een onbewerkte installatie
noemt zichzelf `PennMUSH Emulation by SharpMUSH`, in haar rapport en in haar antwoord op `VERSION`.
Een crawler die de eerste enginenaam neemt die hij vindt, zou dat als PennMUSH vastleggen. Wij
leggen het vast als SharpMUSH.

SharpMUSH kan telnet ook over een WebSocket aanbieden, en een spel dat dat doet, geeft het adres op
in het MSSP-veld `WEBSOCKET`. We controleren elk opgegeven adres met een handshake, en de spelpagina
vermeldt de adressen waar dat lukt, samen met het subprotocol dat de server koos. Zie [hoe je
verbinding maakt](/reference/connecting) voor wat dat voor een client betekent. De cijfers bovenaan
deze pagina tonen welke protocollen de vermelde SharpMUSH-spellen ons aanboden.

De wijzigingsfeed van elke spelpagina legt elke wijziging van `CODEBASE` vast en laat dus ook zien
hoe vaak een spel bijgewerkt wordt.
