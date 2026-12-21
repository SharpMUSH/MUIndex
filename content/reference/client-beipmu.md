---
kind: client
slug: beipmu
title: BeipMU
summary: A Windows client aimed at MUSH players, with screen-reader support in the output window and Pueblo rather than MXP.
home: https://beipdev.github.io/BeipMU/
platform: Windows
capability: screen reader | yes | https://github.com/BeipDev/BeipMU/blob/master/Assets/Changes.txt
capability: TLS | yes | https://beipdev.github.io/BeipMU/
capability: UTF-8 | yes | https://beipdev.github.io/BeipMU/
capability: MCCP | unknown |
capability: GMCP | yes | https://github.com/BeipDev/BeipMU/blob/master/Documentation/GMCP.md
capability: MSDP | unknown |
capability: ATCP | unknown |
capability: MXP | unknown |
capability: MSP | unknown |
capability: scripting | yes | https://beipdev.github.io/BeipMU/
see-also: clients/mushclient
see-also: clients/potato
see-also: collaborative-roleplay
---

BeipMU is an MIT-licensed Windows client with regular releases, and one of the few designed for
MUSH-style play rather than combat MUDs. It has multiple input windows and spawn windows, and its
text display expects long paragraphs. Scripting is JavaScript by default, and other ActiveScript
engines also work.

## Accessibility

The output window implements Windows' `IAccessible` interface, which was added to make the client
usable for visually impaired players, and a **Speak** trigger action provides text-to-speech. The
documentation names no particular screen reader and has no accessibility chapter.

One page of the project's documentation still says BeipMU cannot use speech synthesis. That page is
out of date: the changelog and the maintainer's issue comments are both more recent.

## Two common mistakes about this client

**BeipMU implements MCMP, not MSP.** The two protocols have similar names and purposes but are not
the same, so the MSP row says unknown.

**It supports Pueblo, not MXP.** Pueblo is the older scheme for HTML in a MUD and MXP is the later
one. BeipMU documents basic Pueblo styles and clickable links. We could not establish MXP support
either way.
