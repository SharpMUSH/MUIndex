---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: A MUSH server written in C# on .NET that runs PennMUSH softcode, by the same author as this site, which this page says before anything else.
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSH is written by the same person who runs this site. Everything below that is measured comes
from the crawler, the same as on every other codebase page, and the games running it are listed
under the same rules as any other game. Read the rest knowing that.

It is a MUSH server written from scratch in C# on .NET rather than a fork of anything. It runs
PennMUSH softcode, with the differences listed in its own documentation, and imports PennMUSH,
TinyMUX and RhostMUSH databases. Beside the telnet port it ships a web portal and a Discord bridge,
so the same game can be played from a MU\* client, a browser and a Discord channel.

## What it looks like from outside

Unlike most of the MUSH family, SharpMUSH answers MSSP over telnet option 70. Its report names the
codebase and version, as `SharpMUSH 1.2.3`, and declares `FAMILY` as `TinyMUD`, which is accurate
and does not say MUSH, so the [MUSH](/reference/mush-mud-muck-moo) grouping on this site is still
derived from the codebase name rather than read from the report. An unedited install calls itself
`PennMUSH Emulation by SharpMUSH`, in its report and in its reply to `VERSION`, which would read as
PennMUSH to a crawler that took the first engine name it found. We read it as SharpMUSH.

On the games we have measured, the handshake offers CHARSET, MCCP, MXP and Pueblo, and the text is
UTF-8. Each also declares a `WEBSOCKET` address in MSSP, and the server there chose the
`telnet.mudstandards.org` subprotocol, so those addresses are listed on the game pages as standard
telnet over a WebSocket. See [how to connect](/reference/connecting) for what that means for a
client.

Version numbers move quickly. A game page's change feed records each `CODEBASE` change, and on one
SharpMUSH game it shows three patch releases between 12 and 19 December 2026.
