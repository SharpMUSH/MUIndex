---
kind: protocol
slug: tls
title: TLS
summary: Versleutelde verbindingen. Meestal een aparte poort in plaats van een onderhandelde opwaardering, en de enige mogelijkheid op deze site die we vaststellen door verbinding te maken in plaats van door te vragen.
protocol: TLS
see-also: connecting
see-also: protocols/charset
see-also: clients/potato
---

Telnet is platte tekst. Alles wat je naar een MU\* stuurt — je wachtwoord inbegrepen — gaat over het
netwerk, leesbaar voor alles wat onderweg meekijkt, tenzij het spel TLS aanbiedt.

In deze hobby betekent TLS bijna altijd **een tweede poort die vanaf de eerste byte TLS spreekt**, en
niet een opwaardering in band. Een spel met een gewone poort op 4201 en een TLS-poort op 4202 is de
gebruikelijke vorm. Er bestaat een onderhandelde variant, en die is zeldzaam genoeg dat de
documentatie van minstens één client uitdrukkelijk zegt dat hij niet ondersteund wordt.

## Waarom de spelpagina's dit apart markeren

TLS is de enige mogelijkheid op deze site die vaststaat doordat we het *gedaan* hebben: een eindpunt
is als TLS gemarkeerd omdat we er een TLS-handshake mee hebben voltooid. Een poort die een spel in
zijn MSSP-veld `SSL` noemt, wordt tot die tijd als opgegeven getoond; daarom kan een spelpagina
zeggen dat een spel TLS opgeeft terwijl wij er geen hebben gemeten.

Zo'n poort vinden is lastiger dan het klinkt. Een TLS-listener stuurt niets tot de client als eerste
spreekt, en ziet er voor een gewone telnet-verbinding precies zo uit als een spel dat de verbinding
aannam en niets zei. Blijft een adres stil, dan proberen we het één keer met een TLS-handshake, en
onthouden we langs welke weg het antwoordde, zodat het adres de extra verbinding maar één keer kost.
Dezelfde poging loopt ook andersom, voor een spel dat zijn TLS-poort weer naar gewone telnet heeft
teruggezet.

We accepteren elk certificaat, ook zelfondertekende en verlopen. Een voltooide handshake betekent
dat de verbinding versleuteld was, niet dat iemand heeft gecontroleerd wie er aan de andere kant
zat.

Daarom worden de TLS-poort en de gewone poort van een spel ook als aparte eindpunten vermeld in
plaats van samengevoegd. Het zijn verschillende metingen van verschillende dingen. Een
`wss://`-WebSocket-adres is ook versleuteld en staat bij de adressen van het spel, maar telt niet
mee in het getal op deze pagina, dat TLS-telnetpoorten telt.

## Praktisch advies

Biedt een spel dat je speelt een TLS-poort aan, gebruik hem dan. Doet het dat niet en vind je het
belangrijk, vraag er dan om — het is weinig werk voor een beheerder, en dat het niet overal is, komt
vooral doordat niemand erom gevraagd heeft en niet doordat iemand bezwaar maakt.

Controleer of je client het ondersteunt voordat je erop vertrouwt. Verschillende in het onderdeel
[clients](/reference) doen dat; minstens één documenteert in plaats daarvan een omweg met een extern
`stunnel`-proces, wat werkt en meer opzetwerk is dan de meeste mensen zullen doen.
