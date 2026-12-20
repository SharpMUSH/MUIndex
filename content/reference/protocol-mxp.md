---
kind: protocol
slug: mxp
title: MXP
summary: The MUD eXtension Protocol. HTML-like markup in the text stream for clickable links, images and forms. Widely specified and unevenly implemented.
protocol: MXP
home: https://www.zuggsoft.com/zmud/mxp.htm
see-also: protocols/pueblo
see-also: clients/mushclient
see-also: clients/mudlet
---

MXP puts a small HTML-like markup language into the text a server sends: `<send>` for a clickable
command, `<a href>` for a link, colour and font elements, and a way for a server to define its own
tags. It negotiates on telnet option 91.

Because the markup travels in the same stream as the text, a server has to take care with text that
*looks* like markup, and a client has to take care with what it renders. MXP defines security levels
for this reason: a tag that arrives in another player's chat line should not be trusted like a tag
the server sent itself.

## Clickable text is why people want it

MXP is mostly used to make directions and item names clickable. For a new player that makes a big
difference, which is why clients keep implementing it despite its complexity.

## Pueblo is the other one

[Pueblo](/reference/protocols/pueblo) is older than MXP and does a similar job in a way that is
closer to plain HTML. A client that supports one often does not support the other, and the two are
easy to mix up in a feature list. We had to be careful about that in this section's client tables.

## What we measure

Servers that offered telnet option 91 in a handshake we observed. MXP is negotiated less often than
the out-of-band protocols, partly because many servers send the markup without negotiating at all,
and we cannot see that.

After agreeing to MXP, a server may ask the client what it supports with a `<SUPPORT>` tag, and some
servers hold back their connect screen until they get an answer. CoffeeMUD waits up to three
seconds. We answer and claim support only for `IMAGE`. If a server places a picture on its connect
screen with MXP, the game page can show it. This site fetches the picture and serves it, so your
browser never loads it from the game's own host. We decline everything else the server asks about,
because we display nothing else.
