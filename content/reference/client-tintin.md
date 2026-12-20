---
kind: client
slug: tintin
title: TinTin++
summary: A terminal client with its own scripting language, available on every platform including phones, and a documented screen-reader mode.
home: https://tintin.mudhalla.net/
platform: Linux
platform: macOS
platform: Windows
platform: Android
platform: iOS
capability: screen reader | yes | https://tintin.mudhalla.net/manual/screen_reader.php
capability: TLS | yes | https://github.com/scandum/tintin
capability: UTF-8 | yes | https://github.com/scandum/tintin
capability: MCCP | yes | https://tintin.mudhalla.net/
capability: GMCP | yes | https://tintin.mudhalla.net/manual/event.php
capability: MSDP | yes | https://tintin.mudhalla.net/manual/msdp.php
capability: ATCP | unknown |
capability: MXP | unknown |
capability: MSP | unknown |
capability: scripting | yes | https://github.com/scandum/tintin
see-also: clients/blightmud
see-also: clients/mudlet
see-also: protocols/msdp
see-also: protocols/ttype
---

TinTin++ is a command-line client under GPL 3 with regular releases, and it runs on more platforms
than any other client here, including Android and iOS. It has its own short, powerful scripting
language, and much of what other clients do through a GUI is a single `#config` line here.

The same author maintains the specifications for **MSSP** and **MSDP**, so many of the protocol
pages in this section cite the same site.

## Accessibility

TinTin++ has a manual page for **screen reader mode** (`#config screen reader on`, or `-s` at
startup). It does two things: it removes or changes visual elements that make no sense read aloud,
and it reports screen-reader use to the server through [MTTS](/reference/protocols/ttype), so a game
can adapt its output.

The page names no screen reader, so this is a documented mode rather than tested support for a
particular product. That is weaker evidence than a client that names the readers it works with,
and stronger than no documentation at all.

## Where the table says unknown

**MXP** and **MSP** both have community scripts on the project's site, but a script is not the
client supporting a protocol, and the MXP script says it may not work on every MUD. We could not
establish native support for either. We found nothing on **ATCP** either way. ATCP has been largely
replaced by GMCP, which TinTin++ does support.
