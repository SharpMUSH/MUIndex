---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: Ein MUSH-Server, in C# auf .NET geschrieben, der PennMUSH-Softcode ausführt. Sein Autor betreibt auch diese Website.
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSH wird von derselben Person geschrieben, die diese Website betreibt. Alles Gemessene unten
stammt vom Crawler, genau wie auf jeder anderen Codebase-Seite, und die Spiele, die es nutzen,
werden nach denselben Regeln geführt wie jedes andere Spiel.

Es ist ein MUSH-Server, von Grund auf in C# auf .NET geschrieben, und kein Fork von irgendetwas. Er
führt PennMUSH-Softcode aus, mit den Unterschieden, die seine eigene Dokumentation auflistet, und
importiert Datenbanken von PennMUSH, TinyMUX und RhostMUSH. Neben dem Telnet-Port bringt er ein
Webportal und eine Discord-Brücke mit, sodass dasselbe Spiel aus einem MU\*-Client, einem Browser
und einem Discord-Kanal gespielt werden kann.

## Wie es von außen aussieht

Anders als der größte Teil der MUSH-Familie antwortet SharpMUSH auf MSSP über Telnet-Option 70. Sein
Bericht gibt `CODEBASE` als `SharpMUSH` mit nachfolgender Version an und setzt `FAMILY` auf
`TinyMUD`. Das trifft zu, sagt aber nicht MUSH; diese Website ordnet SharpMUSH deshalb anhand des
Namens der Codebase der Gruppe [MUSH](/reference/mush-mud-muck-moo) zu. Eine unveränderte
Installation nennt sich `PennMUSH Emulation by SharpMUSH`, in ihrem Bericht und in ihrer Antwort auf
`VERSION`. Ein Crawler, der den ersten gefundenen Engine-Namen nimmt, würde das als PennMUSH
erfassen. Wir erfassen es als SharpMUSH.

SharpMUSH kann Telnet auch über einen WebSocket anbieten, und ein Spiel, das das tut, nennt die
Adresse im MSSP-Feld `WEBSOCKET`. Wir prüfen jede angegebene Adresse mit einem Handshake, und die
Spielseite führt die erfolgreichen auf, zusammen mit dem Subprotokoll, das der Server gewählt hat.
Was das für einen Client bedeutet, steht unter [Wie man sich verbindet](/reference/connecting). Die
Zahlen oben auf dieser Seite zeigen, welche Protokolle uns die eingetragenen SharpMUSH-Spiele
angeboten haben.

Der Änderungsverlauf jeder Spielseite hält jede Änderung von `CODEBASE` fest und zeigt damit auch,
wie oft ein Spiel aktualisiert wird.
