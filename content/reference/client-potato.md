---
kind: client
slug: potato
title: Potato MUSHclient
summary: A cross-platform Tcl/Tk client written for MUSH players. Good encoding support, and documentation that says nothing about most protocols.
home: https://www.potatomushclient.com/
platform: Windows
platform: Linux
platform: macOS
capability: screen reader | unknown |
capability: TLS | yes | https://github.com/potatomushclient/potato/wiki/ConfigureWorldsBasics
capability: UTF-8 | yes | https://github.com/potatomushclient/potato/wiki/Features
capability: MCCP | unknown |
capability: GMCP | unknown |
capability: MSDP | unknown |
capability: ATCP | unknown |
capability: MXP | unknown |
capability: MSP | unknown |
capability: scripting | yes | https://github.com/potatomushclient/potato/wiki/FAQs
see-also: clients/beipmu
see-also: clients/mushclient
see-also: collaborative-roleplay
---

Potato is a Tcl/Tk client written for MUSH play, with multiple worlds, spawn windows, and defaults
that assume you are typing poses rather than combat commands. The same source runs on Windows,
Linux and macOS, though the macOS builds are usually a version or two behind.

It negotiates character encoding and supports full Unicode, which matters most on the MUSH side of
the hobby.

One documented limitation: it can connect to a port that uses SSL from the start, but its own
configuration page says negotiated SSL, in the STARTTLS style, is **not** supported.

## Why six rows say unknown

We searched the project's home page, its downloads page, all 103 of its wiki help files and its
whole source tree for GMCP, MSDP, MCCP, MXP, MSP and ATCP, and found no documented statement about
any of them. Some of its *code* touches some of them, but this section does not treat code as a
capability claim. A table that said "yes" because of a constant in a header file would be promising
something the project never promised.

The screen-reader row is unknown for the same reason. A case-insensitive search for "screen
reader", "text-to-speech", NVDA, JAWS, VoiceOver, "accessibility", "visually impaired" and "blind"
across everything the project publishes found nothing. That tells you about the documentation, not
about the software.
