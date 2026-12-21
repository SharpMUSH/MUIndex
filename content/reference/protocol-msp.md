---
kind: protocol
slug: msp
title: MSP
summary: The MUD Sound Protocol. The server names a sound file and the client plays it. Old, simple, and often confused with two other things.
protocol: MSP
home: https://www.zuggsoft.com/zmud/msp.htm
see-also: protocols/mxp
see-also: clients/vipmud
---

MSP lets a server ask a client to play a sound. The server sends a bracketed directive giving a
file name, a volume, a repeat count, and a URL to download the file from if the client lacks it. MSP
negotiates on telnet option 90, and some servers send it in the text stream without negotiating at
all.

It is old and still in use. Ambient sound adds a lot to a text game, and for players who rely on
audio cues rather than the display it carries real information.

## Three things that are not MSP

The client tables in this section had to keep these apart:

- **MCMP** (the Mud Client Media Protocol) is a different protocol for a similar job. At least one
  client implements MCMP and not MSP, and treating one as the other would put a claim in a table
  that nobody made.
- **A client's own "play a sound" scripting call** is not MSP. It plays a local file when a script
  tells it to. MSP is the server telling the client what to play.
- **Plugin support should be described as plugin support.** One client's MSP support ships as a
  plugin that does no telnet negotiation, so it works with servers that send MSP in the text and not
  with servers that expect to negotiate it.

## What we measure

Servers that offered telnet option 90. Because MSP is often sent in the text without negotiation,
this figure understates how widely it is used, by an amount we cannot estimate. That is a limit of
what a handshake shows.
