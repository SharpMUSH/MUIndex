---
kind: codebase
slug: dikumud
title: DikuMUD
summary: The root of the combat-MUD family. Levels, classes, equipment and area files, and a licence that shaped the servers derived from it.
codebase: DikuMUD
home: https://dikumud.com/
see-also: codebases/circlemud
see-also: codebases/rom
see-also: codebases/smaug
see-also: mush-mud-muck-moo
---

DikuMUD was written at Datalogisk Institut at the University of Copenhagen and released in 1991.
Most of what people mean by "MUD" without qualification comes from it: levels, character classes,
hit points, mobs, equipment slots, and an area file format that builders write offline. Games that
share no Diku source still tend to follow its design.

Its licence matters too. Diku was free to use, but the licence forbade charging for access and
required the original credits to be shown. That is why games several forks removed still show the
Diku credits on their login screen.

Its direct descendants, **Merc**, then **ROM**, **CircleMUD**, **SMAUG**, **tbaMUD** and dozens of
others, make up a large share of every MUD listing there has been.

## What our July 2026 survey found

Most servers that publish MSSP are in the Diku family. MUSH servers publish a count through a
login-screen `WHO` and usually offer no MSSP, while Diku-line servers mostly answer telnet option 70
with a structured report. That report is where their numbers on this site come from.

**MCCP2** stream compression is also common in this family. A client that negotiates it but cannot
decompress the stream receives the whole connect screen as unreadable bytes. This project's own
telnet library had that bug, and it has been fixed; see [MCCP](/reference/protocols/mccp).
