---
kind: protocol
slug: charset
title: CHARSET
summary: Die Telnet-Option aus RFC 2066, mit der eine Kodierung vereinbart wird. Der Grund, warum die Namen eines Spiels ihre Akzente über die Strecke retten, und die Ursache einiger subtiler Fehler, wenn sie fehlt.
protocol: CHARSET
home: https://www.rfc-editor.org/rfc/rfc2066
see-also: protocols/ttype
see-also: connecting
see-also: codebases/tinymux
---

CHARSET ist Telnet-Option 42, festgelegt in RFC 2066. Die eine Seite bietet eine Liste von
Zeichensätzen an, die andere wählt einen aus, und beide sind sich danach einig, wie Bytes auf Zeichen
abgebildet werden.

In der Praxis einigt sich die Aushandlung auf **UTF-8** oder findet gar nicht erst statt. Die
MUSH-Familie handelt sie merklich häufiger aus als die MUD-Familie — TinyMUX, RhostMUSH und PennMUSH
tun es alle —, was eine Bevölkerung widerspiegelt, die Prosa schreibt, in der Namen vorkommen.

## Was ohne sie passiert

Ein Client muss raten, und geraten wird üblicherweise entweder ASCII oder Latin-1. Rät er ASCII, wird
jedes Byte oberhalb von 0x7F zu einem Fragezeichen; rät er Latin-1 bei einem UTF-8-Server, wird aus
jedem Zeichen mit Akzent ein Paar Satzzeichen. Beide Fehler sehen aus wie ein Fehler des Spiels und
sind keiner.

Für einen Crawler wird das an einer bestimmten Stelle unangenehm: Die meisten Server handeln CHARSET
nie aus, also rät ein Crawler, der mit dem dekodiert, was die Aushandlung übrig gelassen hat, für
den größten Teil des Katalogs. Wir behalten stattdessen die Bytes und entscheiden einmal pro
Sitzung. Ist alles, was der Server gesendet hat, wohlgeformtes UTF-8, lesen wir es als UTF-8; Text
in einer älteren Kodierung ergibt das so gut wie nie zufällig. Andernfalls lesen wir es als Latin-1,
das kein Byte verliert und nichts errät, und ein Betreiber kann die richtige Kodierung für ein Spiel
angeben, dessen Bildschirm in Big5 oder einer kyrillischen Codepage ist. Zwischen Altkodierungen
wählen wir nicht im Namen eines Spiels.

## MSSP kann eine andere Kodierung haben

Ein MSSP-Bericht reist in einer Subnegotiation und nicht im Text, und er ist oft in einem anderen
Editor geschrieben, Jahre später, als die Welt, die er beschreibt. Ein taiwanesisches LPMud mit
einem Verbindungsbildschirm in Big5 und einem Bericht in UTF-8 ist eine Form, die wir mehr als
einmal gemessen haben. Deshalb wird der Bericht nach seinen eigenen Bytes beurteilt: Ein Bericht,
der wohlgeformtes UTF-8 ist und etwas jenseits von ASCII enthält, wird als UTF-8 gelesen, was auch
immer der Bildschirm war, und einer, der nichts beweist, wird so gelesen wie der Bildschirm.

Wenn Sie auf dieser Website in einem angegebenen Feld ein verstümmeltes Zeichen sehen und in der
Ausgabe des Spiels selbst nicht, dann widersprechen sich Bericht und Bildschirm auf eine Weise, die
die Bytes allein nicht klären. Das lässt sich auf unserer Seite beheben, indem für dieses Spiel die
Kodierung des Berichts angegeben wird.
