---
kind: protocol
slug: gmcp
title: GMCP
summary: The Generic Mud Communication Protocol. Structured JSON messages sent alongside the text, and the out-of-band channel most modern clients use.
protocol: GMCP
home: https://www.mudhalla.net/tintin/protocols/gmcp/
see-also: protocols/msdp
see-also: protocols/atcp
see-also: clients/mudlet
---

GMCP is telnet option 201. Once it is negotiated, the server can send **structured data out of
band**: a package name and a JSON payload, in the same stream as the text but separate from it.

The usual example is `Char.Vitals { "hp": 412, "maxhp": 500 }`. A client can drive a health bar
from that without pulling numbers out of the text. A status display that pattern-matches the text
breaks when a game changes its prompt, and one built on GMCP keeps working.

Package names follow convention rather than a standard. `Char`, `Room`, `Comm` and `Client` are
widely used. Beyond those, games define what they need, and a client usually has to be told what a
particular game sends.

## Why it replaced ATCP

GMCP succeeded [ATCP](/reference/protocols/atcp), which did the same job with a looser payload
format. The switch to JSON was the improvement, and most games had moved over by the mid-2010s. Many
games still support both, but a new game that supported only ATCP would be unusual.

## What we measure

A game counts here when **its server offered GMCP in a handshake we observed**. That is not the same
as a game's MSSP report saying `GMCP 1`, which is what most protocol tables in the hobby rely on,
and the two often disagree.

For a while we could not see GMCP on servers that also negotiated
[MCCP](/reference/protocols/mccp). Our telnet library negotiated compression without decompressing
the stream, so everything after the compression marker was unreadable to us. At least one server in
our survey had been offering GMCP all along. If a figure here looks low for a family you know well,
suspect a defect of that kind on our side before you suspect the servers.
