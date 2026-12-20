---
kind: codebase
slug: fluffos
title: FluffOS
summary: The maintained successor to MudOS, and the driver most remaining LPMud games run on. The game itself is written in LPC.
codebase: FluffOS
home: https://www.fluffos.info/
see-also: codebases/dikumud
see-also: mush-mud-muck-moo
---

LPMuds are split into two parts. The **driver** is a C program that runs an object-oriented
interpreter. The **mudlib** is the whole game, written in **LPC** and loaded by the driver. Rooms,
combat, commands and the login sequence are all mudlib objects, and the driver knows nothing about
any of them.

In that respect an LPMud is closer to a MUSH than its combat suggests. The game is written in a
language that runs inside it, and two LPMuds on the same driver may have nothing else in common.

**MudOS** was the main driver for years. **FluffOS** is its maintained successor, and a running LP
game today most likely uses it. Well-known mudlibs, such as Nightmare, Lima and Discworld's, are
separate projects.

## What it looks like from outside

MSSP and **MCCP2** on the FluffOS game we measured. MudOS was one of two codebases in our survey
that answered *both* MSSP and a login-screen `WHO`, although its `WHO` listed players rather than
giving a count.

Because the mudlib is the game, what an LP game negotiates depends on the mudlib as much as on the
driver. The protocol pages count what servers offered us, and for this family that says less about
the codebase than it does for others.
