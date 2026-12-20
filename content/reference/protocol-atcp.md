---
kind: protocol
slug: atcp
title: ATCP
summary: GMCP's predecessor. Out-of-band data with a looser format, mostly replaced, and still offered by servers that never removed it.
protocol: ATCP
see-also: protocols/gmcp
see-also: protocols/msdp
see-also: clients/mudlet
---

ATCP (the Achaea Telnet Client Protocol) is telnet option 200. It was the first widely deployed way
to send structured data alongside MUD text: the server sends a module name and a payload, and the
client routes it.

Its payload format is looser than [GMCP](/reference/protocols/gmcp)'s JSON, which is the main reason
GMCP replaced it. Clients that still support ATCP usually mark it as deprecated and recommend GMCP.

## Why servers still offer it

Leaving it on breaks nothing. A server that added ATCP in 2008 and GMCP in 2014 usually still
offers both, and a client that supports both uses whichever it is offered.

A new implementation has no reason to choose ATCP.

## What we measure

Servers that offered telnet option 200 in a handshake we observed. Expect a low figure here,
because the protocol is old.
