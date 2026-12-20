---
kind: codebase
slug: evennia
title: Evennia
summary: A Python framework rather than a finished game. Two Evennia games may share nothing but the underlying code.
codebase: Evennia
home: https://www.evennia.com/
see-also: codebases/aresmush
see-also: collaborative-roleplay
see-also: protocols/gmcp
---

Evennia is a **MU\* framework**, not a game, so comparing one Evennia game with another tells you
little. It is a Python library built on Django and Twisted. It provides accounts, objects, rooms,
commands, storage and networking, and leaves the game itself to you.

So "runs Evennia" tells you much less about a game than "runs PennMUSH" does. There are combat MUDs
and roleplay games on Evennia, and two Evennia games may not have a single command in common.

For a developer who already knows Python it is the quickest way to get a world running, and a good
share of the games started since the mid-2010s use it.

## What it looks like from outside

Evennia offers **MSSP** and publishes a player count through it. The game we measured also
negotiated **MCCP2** compression.

Because Evennia is a framework, each game decides part of what it negotiates. The protocol pages
count what servers offered us, not what the framework can do, and for Evennia those two differ more
than for most codebases.
