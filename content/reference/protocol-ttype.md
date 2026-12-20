---
kind: protocol
slug: ttype
title: TTYPE and MTTS
summary: How a client tells a server what it is and what it can do, including, if the client chooses, that a screen reader is in use.
protocol: TTYPE
home: https://www.mudhalla.net/tintin/protocols/mtts/
see-also: protocols/charset
see-also: clients/tintin
see-also: clients/blightmud
---

TTYPE is telnet option 24, from RFC 1091. The server asks the client what terminal it is, and the
client answers. The answer used to be something like `VT100` or `ANSI`.

**MTTS**, the Mud Terminal Type Standard, adds a convention on top. The client answers three times:
with its name, its terminal type, and then `MTTS <bitmask>`, where each bit declares a capability,
such as 256 colours, true colour, UTF-8, MNES, out-of-band MSP, and **`MTTS_SCREEN_READER`**.

## The screen-reader bit

That last bit is the only place in the hobby's protocol stack where accessibility is built in.

A client that sets it tells the server that a screen reader is in use. A server that checks for it
can adapt: leave out ASCII art, drop the decorative boxes around a room description, or lay out a
table differently. [TinTin++](/reference/clients/tintin) and
[Blightmud](/reference/clients/blightmud) both set it, and [Mudlet](/reference/clients/mudlet) has a
setting for it.

Whether a particular game acts on it is another question, and one this site cannot measure, since we
cannot ask a server what it would do differently.

## What a crawler should do

A crawler should identify itself through TTYPE. Ours answers `MUINDEX-CRAWLER`, then `MUINDEX`, then
`MTTS 9`, and gives the same name to MNES. An administrator reading their logs can see who has been
connecting, and the [about](/about) page explains how to ask us to stop. A crawler that answers only
`ANSI` hides who it is, and there is no good reason to do that.

TTYPE has a neighbour, NAWS (option 31), which a client uses to report its window size. We offer it
to every game, and to a game that accepts we report 100 columns by 24 rows, the width this site
draws connect screens at. A game that wraps text to the client's window therefore wraps it to the
width you see. The 24 rows are a conventional value, not a measurement.

## What we measure

Servers that negotiated TTYPE with us. This is one of the few options where *we* are the side being
asked, so the figure counts servers that chose to ask.
