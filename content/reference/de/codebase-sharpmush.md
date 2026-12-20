---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: Ein MUSH-Server, in C# auf .NET geschrieben, der PennMUSH-Softcode ausführt, von demselben Autor wie diese Website, was diese Seite vor allem anderen sagt.
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSH wird von derselben Person geschrieben, die diese Website betreibt. Alles Gemessene unten
stammt vom Crawler, genau wie auf jeder anderen Codebase-Seite, und die Spiele, die es nutzen,
werden nach denselben Regeln geführt wie jedes andere Spiel. Lesen Sie den Rest in diesem Wissen.

Es ist ein MUSH-Server, von Grund auf in C# auf .NET geschrieben, und kein Fork von irgendetwas. Er
führt PennMUSH-Softcode aus, mit den Unterschieden, die seine eigene Dokumentation auflistet, und
importiert Datenbanken von PennMUSH, TinyMUX und RhostMUSH. Neben dem Telnet-Port bringt er ein
Webportal und eine Discord-Brücke mit, sodass dasselbe Spiel aus einem MU\*-Client, einem Browser
und einem Discord-Kanal gespielt werden kann.

## Wie es von außen aussieht

Anders als der größte Teil der MUSH-Familie antwortet SharpMUSH auf MSSP über Telnet-Option 70. Sein
Bericht nennt Codebase und Version, als `SharpMUSH 1.2.3`, und gibt `FAMILY` als `TinyMUD` an, was
zutrifft und nicht MUSH sagt; die Gruppierung [MUSH](/reference/mush-mud-muck-moo) auf dieser
Website wird also weiterhin aus dem Namen der Codebase abgeleitet und nicht aus dem Bericht
gelesen. Eine unveränderte Installation nennt sich `PennMUSH Emulation by SharpMUSH`, in ihrem
Bericht und in ihrer Antwort auf `VERSION`, was ein Crawler, der den ersten gefundenen Engine-Namen
nimmt, als PennMUSH lesen würde. Wir lesen es als SharpMUSH.

Bei den Spielen, die wir gemessen haben, bietet der Handshake CHARSET, MCCP, MXP und Pueblo an, und
der Text ist UTF-8. Jedes gibt außerdem in MSSP eine `WEBSOCKET`-Adresse an, und der Server dort
wählte das Subprotokoll `telnet.mudstandards.org`, weshalb diese Adressen auf den Spielseiten als
Standard-Telnet über einen WebSocket geführt werden. Was das für einen Client bedeutet, steht unter
[Wie man sich verbindet](/reference/connecting).

Versionsnummern bewegen sich schnell. Der Änderungsverlauf einer Spielseite hält jede Änderung von
`CODEBASE` fest, und bei einem SharpMUSH-Spiel zeigt er drei Patch-Releases zwischen dem 12. und dem
19. Dezember 2026.
