---
kind: protocol
slug: pueblo
title: Pueblo
summary: The older scheme for HTML in a MUD, from the client of the same name. Still supported by MUSH clients, and often confused with MXP.
protocol: PUEBLO
home: https://pueblo.sourceforge.net/
see-also: protocols/mxp
see-also: clients/beipmu
---

Pueblo came from the client of the same name in the mid-nineties. Its approach was direct: let the
server send **HTML**, and let the client render it. A server announces Pueblo support in a line when
you connect, the client replies, and after that the stream may contain markup.

It caught on more with MUSHes than with MUDs, and MUSH servers that supported it generally still do.

## Not MXP

[MXP](/reference/protocols/mxp) came later and is more widely implemented. The two do a similar job
and are not compatible. Reading a client's Pueblo support as MXP support, or the reverse, is the
easiest mistake to make when comparing clients. The client pages here keep them separate, and when a
project documents one and not the other, the other says *unknown*.

## What we measure

Pueblo's handshake is not an ordinary telnet option, so we can observe less of it than of the
negotiated protocols. Read a low figure here as a limit of what we can see, not as low use.
