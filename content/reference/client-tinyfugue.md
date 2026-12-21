---
kind: client
slug: tinyfugue
title: TinyFugue
summary: The classic UNIX terminal client. The original has had no release since 2007; a maintained fork continues it.
home: https://tinyfugue.sourceforge.net/
platform: Linux
platform: macOS
platform: BSD
capability: screen reader | unknown |
capability: TLS | yes | https://tinyfugue.sourceforge.net/
capability: UTF-8 | unknown |
capability: MCCP | yes | https://tinyfugue.sourceforge.net/
capability: GMCP | unknown |
capability: MSDP | unknown |
capability: ATCP | unknown |
capability: MXP | unknown |
capability: MSP | unknown |
capability: scripting | yes | https://tinyfugue.sourceforge.net/
see-also: clients/tintin
see-also: clients/blightmud
---

TinyFugue, or "tf", is the terminal client much of the MUSH world used for twenty years. It has
separate input and output areas, its own macro language, and conventions that have outlasted
several competing clients.

**The original project is inactive.** Its last release is 5.0 beta 8, from January 2007. It still
builds and still works.

A maintained fork, *TinyFugue Rebirth*, has regular releases and adds GMCP, ATCP, wide-character
support through ICU, and Python and Lua scripting alongside the original macro language. The table
describes the **original**, because that is what "TinyFugue" refers to. If you are installing it
today, look at the fork first.

## A misleading name in the documentation

The original documentation has a topic called **"non-visual mode"**. It has nothing to do with
assistive technology; it is about keeping input on the bottom line of the screen, and it mentions no
screen reader, speech or blind users. A table built from keyword searches would turn that name into
a yes. This one says unknown, because the documentation supports nothing more.

UTF-8 is similar. The documented encoding support covers the 8-bit ISO 8859 character sets, and we
found no statement in the original documentation about UTF-8 either way.
