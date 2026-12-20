---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: Een MUSH-server, geschreven in C# op .NET, die PennMUSH-softcode draait, van dezelfde auteur als deze site, wat deze pagina vóór al het andere zegt.
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSH wordt geschreven door dezelfde persoon die deze site beheert. Alles wat hieronder gemeten
is, komt van de crawler, net als op elke andere codebasepagina, en de spellen die het draaien worden
vermeld volgens dezelfde regels als elk ander spel. Lees de rest met dat in gedachten.

Het is een MUSH-server, vanaf nul geschreven in C# op .NET, en geen fork van iets. Hij draait
PennMUSH-softcode, met de verschillen die zijn eigen documentatie opsomt, en importeert databases
van PennMUSH, TinyMUX en RhostMUSH. Naast de telnet-poort levert hij een webportaal en een
Discord-brug mee, zodat hetzelfde spel gespeeld kan worden vanuit een MU\*-client, een browser en
een Discord-kanaal.

## Hoe het er van buiten uitziet

Anders dan het grootste deel van de MUSH-familie antwoordt SharpMUSH op MSSP via telnet-optie 70.
Zijn rapport noemt codebase en versie, als `SharpMUSH 1.2.3`, en geeft `FAMILY` op als `TinyMUD`,
wat klopt en geen MUSH zegt; de groepering [MUSH](/reference/mush-mud-muck-moo) op deze site wordt
dus nog steeds afgeleid uit de naam van de codebase en niet uit het rapport gelezen. Een onbewerkte
installatie noemt zichzelf `PennMUSH Emulation by SharpMUSH`, in haar rapport en in haar antwoord op
`VERSION`, wat een crawler die de eerste enginenaam neemt die hij vindt als PennMUSH zou lezen. Wij
lezen het als SharpMUSH.

Bij de spellen die we gemeten hebben, biedt de handshake CHARSET, MCCP, MXP en Pueblo aan, en is de
tekst UTF-8. Elk geeft in MSSP ook een `WEBSOCKET`-adres op, en de server daar koos het subprotocol
`telnet.mudstandards.org`, dus die adressen staan op de spelpagina's als standaard-telnet over een
WebSocket. Zie [hoe je verbinding maakt](/reference/connecting) voor wat dat voor een client
betekent.

Versienummers bewegen snel. De wijzigingsfeed van een spelpagina legt elke wijziging van `CODEBASE`
vast, en bij één SharpMUSH-spel toont hij drie patchreleases tussen 12 en 19 december 2026.
