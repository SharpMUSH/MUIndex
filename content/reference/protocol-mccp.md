---
kind: protocol
slug: mccp
title: MCCP
summary: Stream compression. Cheap, widely used, and the source of the most instructive bug in this project's history.
protocol: MCCP
home: https://www.mudhalla.net/tintin/protocols/mccp/
see-also: codebases/rom
see-also: codebases/dikumud
see-also: protocols/gmcp
---

MCCP compresses the stream from server to client with zlib. Version 1 is telnet option 85 and is
mostly historical. **Version 2** is option 86, and modern servers negotiate that one. After the
server sends `IAC SB MCCP2 IAC SE`, every byte that follows belongs to one continuous zlib stream.

Version 1 is not entirely gone. One line of GodWars-derived servers responds to our request for
version 2 by starting the stream after version 1's marker, `IAC SB 85 WILL SE`. Until our library
recognised that marker, we lost everything after those servers' banners, including the MSSP report
sent inside the compressed stream. Game pages now show such a stream as MCCP like any other.

MUD output compresses very well, so the saving is real. MCCP is common in the Diku and LP families:
about a third of the codebases we surveyed there negotiate it.

## How it fails, and why that matters here

If a client negotiates MCCP2 and then does not decompress the stream, everything **from the
compression marker onward is unreadable bytes**. There is no error and no disconnection. The connect
screen arrives as rows of replacement characters, and everything after it is lost, including the
`WHO` reply and any later MSSP.

Our own telnet library did exactly this. It negotiated the option, reported that compression was
on, and never decompressed a byte. The data decompressed cleanly with a standard zlib call, which
showed that the servers were right and we were wrong. Thirteen of the thirty-eight codebases in our
survey were affected. Until the fix, we could not see what those servers negotiated after
compression began, so our record of their capabilities was too low.

It was fixed upstream. A follow-on defect, where the decompressor was recreated on every read
instead of kept for the whole connection and so failed partway through a large connect screen, has
since been fixed upstream as well.

Two lessons follow. **A protocol figure on these pages measures our crawler as well as the hobby**,
and where we know it was wrong we say so. And if you write a client, negotiating MCCP is easy;
decompressing it correctly is the hard part.
