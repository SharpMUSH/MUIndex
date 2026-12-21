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

Unlike most of the MUSH family, SharpMUSH answers MSSP over telnet option 70. Its report gives
`CODEBASE` as `SharpMUSH` followed by the version, and sets `FAMILY` to `TinyMUD`. That is correct,
but it does not say MUSH, so this site puts SharpMUSH in the [MUSH](/reference/mush-mud-muck-moo)
group based on the codebase name. An unedited install calls itself `PennMUSH Emulation by SharpMUSH`
in its report and in its reply to `VERSION`. A crawler that took the first engine name it found
would record that as PennMUSH. We record it as SharpMUSH.

SharpMUSH can also serve telnet over a WebSocket, and a game that does gives the address in MSSP's
`WEBSOCKET` field. We check each declared address with a handshake, and the game page lists the ones
that succeed, along with the subprotocol the server chose. [How to connect](/reference/connecting)
explains what that means for a client. The figures at the top of this page show which protocols the
listed SharpMUSH games offered us.

Each game page's change feed records every `CODEBASE` change, so it also shows how often a game
updates.
