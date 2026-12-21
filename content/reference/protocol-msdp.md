---
kind: protocol
slug: msdp
title: MSDP
summary: The Mud Server Data Protocol. It does GMCP's job with a compact binary encoding and a way to ask what a game supports, which GMCP lacks.
protocol: MSDP
home: https://www.mudhalla.net/tintin/protocols/msdp/
see-also: protocols/gmcp
see-also: clients/tintin
see-also: clients/blightmud
---

MSDP is telnet option 69. It solves the same problem as [GMCP](/reference/protocols/gmcp): sending
structured data alongside the text, so a client does not have to pull numbers out of prose.

It differs from GMCP in two ways. Its encoding is **binary and compact**, marking variables and
values with single control bytes instead of wrapping them in JSON. And it defines **discovery**: a
client can send `LIST` for `COMMANDS`, `REPORTABLE_VARIABLES` and so on, and learn what a particular
game supports. GMCP has nothing equivalent, which is why a GMCP client usually needs configuring for
each game.

GMCP is more widely adopted. MSDP remains in the servers and clients that implemented it, often
alongside GMCP.

## What we measure

A game counts here when its server offered MSDP in a handshake we observed. As with every figure in
this section, the games not counted are not games without MSDP. Some may not implement it, and some
we may not have read a handshake from yet.
