---
kind: codebase
slug: rom
title: ROM
summary: Merc's best-known descendant, and the combat engine behind many nineties MUDs.
codebase: ROM
see-also: codebases/dikumud
see-also: codebases/smaug
see-also: protocols/mccp
---

ROM (*Rivers of MUD*) is derived from **Merc**, which is itself derived from DikuMUD, and it is the
Merc derivative that lasted. Its combat model, skill and spell system and area format were the
starting point for a great many games in the nineties and later. ROM 2.4 is one of the most-forked
codebases in the hobby.

Like the rest of the Diku line it keeps the original credits requirement, so a game whose lineage
is otherwise unclear will often name Diku, Merc and ROM on its login screen.

## What it looks like from outside

MSSP, CHARSET and **MCCP2**, on the game we measured.

ROM is where this project found its own compression bug. Our probe negotiated MCCP2, the server
started compressing as it should, and the telnet library we use never decompressed the stream. The
connect screen arrived as rows of replacement characters, and for a while we recorded that as a
fault in the game. The data decompressed cleanly with a standard zlib call, which showed the bug
was ours. It was fixed upstream. The [MCCP](/reference/protocols/mccp) page has the details: from
outside, the defect looked exactly like a broken game.
