---
kind: client
slug: mudlet
title: Mudlet
summary: Cross-platform, scripted in Lua, and the client in this section with the most detailed documentation of screen-reader support.
home: https://www.mudlet.org/
platform: Windows
platform: macOS
platform: Linux
capability: screen reader | yes | https://wiki.mudlet.org/w/Manual:Screen_Readers
capability: TLS | yes | https://wiki.mudlet.org/w/Manual:Supported_Protocols
capability: UTF-8 | yes | https://wiki.mudlet.org/w/Manual:Supported_Protocols
capability: MCCP | unknown |
capability: GMCP | yes | https://wiki.mudlet.org/w/Manual:Supported_Protocols
capability: MSDP | yes | https://wiki.mudlet.org/w/Manual:Supported_Protocols
capability: ATCP | yes | https://wiki.mudlet.org/w/Manual:Supported_Protocols
capability: MXP | yes | https://wiki.mudlet.org/w/Manual:Supported_Protocols
capability: MSP | yes | https://wiki.mudlet.org/w/Manual:Supported_Protocols
capability: scripting | yes | https://github.com/Mudlet/Mudlet
see-also: clients/blightmud
see-also: clients/tintin
see-also: protocols/gmcp
see-also: connecting
---

Mudlet is a graphical client with a mapper, a package system and a Lua API that much of its own
functionality is written in. It is GPL-licensed, releases regularly, and is the usual
recommendation for someone starting on a modern combat MUD.

## Accessibility

Mudlet documents its screen-reader support in more detail than any other client here.

Its manual has a chapter on screen readers, with a page for each operating system naming Narrator,
NVDA and JAWS on Windows, Orca on Linux and VoiceOver on macOS. It has a `mudlet access on` command
and an option to have the screen reader announce incoming game text. A setting reports screen-reader
use to the server over MTTS, so a game can adapt if it wants to.

It also says where the support falls short. Its Windows page says JAWS does not read the output
window the way the other readers do, and recommends Narrator or NVDA instead. That is more useful
to a reader than a plain checkmark.

## Where the table says unknown

**MCCP.** Mudlet's source implements MCCP versions 1 and 2, but the manual's list of supported
protocols leaves it out. In this section a capability needs a citation from the project's own
documentation, and a constant in a header file does not count, so the cell says unknown.

## Encoding

Mudlet's default encoding for server data is ASCII rather than UTF-8, and CHARSET negotiation was
added in 4.10. If a game's text looks wrong in a new profile, check that setting first.
