---
kind: protocol
slug: tls
title: TLS
summary: Encrypted connections. Usually a separate port rather than a negotiated upgrade, and the one capability on this site we confirm by connecting.
protocol: TLS
see-also: connecting
see-also: protocols/charset
see-also: clients/potato
---

Telnet is not encrypted. Everything you send to a MU\*, including your password, can be read by
anything on the network path, unless the game offers TLS.

In this hobby TLS nearly always means **a second port that speaks TLS from the first byte**, not an
upgrade negotiated inside telnet. A plain port on 4201 and a TLS port on 4202 is the usual
arrangement. A negotiated form exists, but it is rare enough that at least one client's
documentation says it is not supported.

## Why game pages mark TLS separately

TLS is the one capability on this site that we confirm by *using* it. An endpoint is marked TLS
because we completed a TLS handshake with it. A port that a game names in its MSSP `SSL` field is
shown as declared until then, so a game page can say a game declares TLS while we have measured
none.

Finding such a port is harder than it sounds. A TLS listener sends nothing until the client speaks
first, so to a plain telnet connection it looks exactly like a game that accepted the connection and
said nothing. When an address stays silent, we try it once more with a TLS handshake and remember
which way it answered, so the extra connection happens only once per address. The same check runs
the other way for a game that has moved its TLS port back to plain telnet.

We accept any certificate, including self-signed and expired ones. A completed handshake means the
connection was encrypted. It does not mean anyone checked who was at the other end.

For the same reason, a game's TLS port and its plain port are listed as separate endpoints rather
than merged: they are separate measurements. A `wss://` WebSocket address is also encrypted and is
listed with the game's addresses, but it is not included in this page's figure, which counts TLS
telnet ports.

## Practical advice

If a game you play has a TLS port, use it. If it does not and you care, ask the staff. It is a small
job for an administrator, and most games without it simply have not been asked.

Check that your client supports TLS before relying on it. Several in the [clients](/reference)
section do. At least one documents a workaround using a separate `stunnel` process, which works but
takes more setup than most people will bother with.
