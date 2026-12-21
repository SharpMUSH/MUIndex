---
kind: orientation
slug: connecting
title: How to connect
summary: A host, a port, and telnet. What the address on a game page means and what to do with it.
see-also: mush-mud-muck-moo
see-also: protocols/tls
see-also: protocols/charset
---

Every game listed here answers on a **host and a port**, and the protocol is telnet. In practice
that means a plain TCP connection with a little optional negotiation on top.

    telnet mush.pennmush.org 4201

That works, and many systems already have `telnet` installed. It is a poor way to play, though: it
has no useful echo control, no logging and no history, and it mangles anything outside ASCII. Use it
to check that a game answers, and use a MU\* client to play.

## What the address on a game page tells you

Each game page lists the endpoints we have measured and marks the ones where we observed **TLS**.
You can connect to a TLS port encrypted. It usually has a different number from the plain port, and
the system `telnet` cannot speak it, so you need a client that supports TLS.

Some games also list a `ws://` or `wss://` address. That is telnet carried over a WebSocket, which
lets a client running in a web browser connect. If the server named the
[mudstandards.org](https://mudstandards.org/websocket/) protocol it speaks there, the page's
`WEBSOCKET` row says which, and a client that supports that standard can connect to the address
directly. We list a WebSocket address only after a handshake there has succeeded.

When a game has several ports, they are often the same world reached in different ways rather than
different games. We list what we measured and do not guess which one is the main one.

## Choosing a client

The [clients](/reference) section has a page for each client, with a capability table. Check three
things before you install one:

- **Does it handle UTF-8?** If the game is not English-only, you will need it on your first evening.
- **Does it support TLS?** This only matters if the game offers TLS, but several do.
- **If you use a screen reader, does the project document support for it?** Client comparisons
  often leave this out, so it is the first row of ours. Where nobody has established an answer, it
  says *unknown*.

## If nothing answers

A game that does not answer may still exist. Games move hosts, domain names lapse, and firewalls
block connections. This site keeps every game it has measured, including ones that stopped
answering years ago, and keeps trying them. Check the [archive](/archive)
before you decide a game is gone.
