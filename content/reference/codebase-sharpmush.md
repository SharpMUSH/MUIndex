---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: A MUSH server written in C# on .NET that runs PennMUSH softcode. Its author also runs this site.
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

The person who writes SharpMUSH also runs this site. Everything measured below comes from the
crawler, as on every other codebase page, and games running SharpMUSH are listed by the same rules
as any other game.

SharpMUSH is a MUSH server written in C# on .NET. It is not a fork of another server. It runs
PennMUSH softcode, with the differences listed in its own documentation, and it can import PennMUSH,
TinyMUX and RhostMUSH databases. Alongside the telnet port it has a web portal and a Discord bridge,
so a game can be played from a MU\* client, a browser or a Discord channel.

## What it looks like from outside

Unlike most of the MUSH family, SharpMUSH answers MSSP over telnet option 70. The report gives the
codebase and version, for example `SharpMUSH 1.2.3`, and sets `FAMILY` to `TinyMUD`. That is
correct, but it does not say MUSH, so this site still puts SharpMUSH in the
[MUSH](/reference/mush-mud-muck-moo) group based on the codebase name. An unedited install calls
itself `PennMUSH Emulation by SharpMUSH` in its report and in its reply to `VERSION`. A crawler that
took the first engine name it found would record that as PennMUSH. We record it as SharpMUSH.

On the games we have measured, the handshake offers CHARSET, MCCP, MXP and Pueblo, and the text is
UTF-8. Each game also gives a `WEBSOCKET` address in MSSP, and the server at that address chose the
`telnet.mudstandards.org` subprotocol, so the game pages list it as standard telnet over a
WebSocket. [How to connect](/reference/connecting) explains what that means for a client.

New versions come out often. A game page's change feed records every `CODEBASE` change, and for one
SharpMUSH game it shows three patch releases between 12 and 19 December 2026.
