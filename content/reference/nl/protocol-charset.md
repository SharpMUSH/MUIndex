---
kind: protocol
slug: charset
title: CHARSET
summary: De telnet-optie uit RFC 2066 om een codering af te spreken. De reden dat namen met accenten in een spel de reis overleven, en de bron van een paar subtiele fouten wanneer hij ontbreekt.
protocol: CHARSET
home: https://www.rfc-editor.org/rfc/rfc2066
see-also: protocols/ttype
see-also: connecting
see-also: codebases/tinymux
---

CHARSET is telnet-optie 42, gespecificeerd in RFC 2066. De ene kant biedt een lijst met tekensets
aan, de andere kiest er een, en daarna zijn beide het eens over hoe bytes op tekens worden afgebeeld.

In de praktijk komt de onderhandeling uit op **UTF-8** of vindt ze helemaal niet plaats. De
MUSH-familie onderhandelt er merkbaar vaker over dan de MUD-familie — TinyMUX, RhostMUSH en PennMUSH
doen het alle drie — en dat past bij een bevolking die proza schrijft met namen erin.

## Wat er gebeurt zonder

Een client moet raden, en de gebruikelijke gok is ASCII of Latin-1. Gok ASCII en elke byte boven 0x7F
wordt een vraagteken; gok Latin-1 op een UTF-8-server en elk letterteken met een accent wordt twee
leestekens. Beide fouten zien eruit als de schuld van het spel en zijn dat niet.

Voor een crawler bijt dit op één bepaalde plek: de meeste servers onderhandelen nooit over CHARSET,
dus een crawler die decodeert met wat de onderhandeling heeft achtergelaten, gokt voor het grootste
deel van de catalogus. Wij bewaren in plaats daarvan de bytes en beslissen één keer per sessie. Is
alles wat de server stuurde welgevormde UTF-8, dan lezen we het als UTF-8; tekst in een oudere
codering doet dat vrijwel nooit per ongeluk. Anders lezen we het als Latin-1, dat geen byte verliest
en niets gokt, en een beheerder kan de juiste codering opgeven voor een spel waarvan het scherm in
Big5 of een Cyrillische codepagina staat. Tussen oude coderingen kiezen we niet namens een spel.

## MSSP kan een andere codering hebben

Een MSSP-rapport reist in een subonderhandeling en niet in de tekst, en het is vaak in een andere
editor geschreven, jaren later, dan de wereld die het beschrijft. Een Taiwanese LPMud met een
verbindingsscherm in Big5 en een rapport in UTF-8 is een vorm die we meer dan eens gemeten hebben.
Daarom wordt het rapport op zijn eigen bytes beoordeeld: een rapport dat welgevormde UTF-8 is en
iets buiten ASCII bevat, wordt als UTF-8 gelezen, wat het scherm ook bleek te zijn, en een rapport
dat niets bewijst, wordt net zo gelezen als het scherm.

Zie je op deze site een verminkt teken in een opgegeven veld en niet in de eigen uitvoer van het
spel, dan spreken het rapport en het scherm elkaar tegen op een manier die de bytes alleen niet
beslechten. Dat is aan onze kant te verhelpen, door voor dat spel de codering van het rapport op te
geven.
