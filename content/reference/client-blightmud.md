---
kind: client
slug: blightmud
title: Blightmud
summary: A terminal client in Rust, with Lua scripting, built-in text-to-speech and a screen-reader mode that it reports to the server.
home: https://github.com/Blightmud/Blightmud
platform: Linux
platform: macOS
platform: Windows (WSL only)
capability: screen reader | yes | https://github.com/Blightmud/Blightmud
capability: TLS | yes | https://github.com/Blightmud/Blightmud
capability: UTF-8 | yes | https://github.com/Blightmud/Blightmud
capability: MCCP | yes | https://github.com/Blightmud/Blightmud
capability: GMCP | yes | https://github.com/Blightmud/Blightmud
capability: MSDP | yes | https://github.com/Blightmud/Blightmud
capability: ATCP | unknown |
capability: MXP | unknown |
capability: MSP | unknown |
capability: scripting | yes | https://github.com/Blightmud/Blightmud
see-also: clients/tintin
see-also: clients/mudlet
see-also: protocols/ttype
---

Blightmud is a terminal client written in Rust under GPL 3, and one of the most frequently released
clients in this section. Scripting is in Lua. It runs only in a terminal and has no native Windows
build, so Windows users run it under WSL.

## Accessibility

Blightmud has three separate accessibility features:

- A **screen-reader mode** (`--reader-mode`, or the `reader_mode` setting) that changes the terminal
  interface into something a screen reader can follow. It does not support the status area.
- **Built-in text-to-speech**, an optional build feature with a Lua API for scripts, including
  `tts.gag()` to stop a matched line from being spoken. The documentation says that running its TTS
  alongside a screen reader does not always work well.
- **Automatic MTTS reporting**: in reader mode, or with TTS on, it adds `MTTS_SCREEN_READER` to what
  it tells the server about itself, so a game can adapt.

As with TinTin++, the documentation names no particular screen reader, so this is a documented mode
rather than tested support for a specific product.

## Where the table says unknown

**MXP**, **MSP** and **ATCP** do not appear in the project's README or built-in help. **MCCP** is
documented as version 2; we did not establish whether version 1 also works.
