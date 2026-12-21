---
kind: codebase
slug: pennmush
title: PennMUSH
summary: The most widely deployed MUSH server. Softcode, a long release history, and one of two codebases in our July 2026 survey that answered both MSSP and a pre-login WHO.
codebase: PennMUSH
home: https://www.pennmush.org/
see-also: codebases/tinymux
see-also: codebases/rhostmush
see-also: codebases/cobramush
see-also: codebases/sharpmush
see-also: mush-mud-muck-moo
see-also: protocols/mssp
---

PennMUSH comes from a 1991 fork of TinyMUSH, and most long-running roleplay MUSHes run it. Its main
feature is **softcode**, a functional language edited from inside the game by anyone with the right
permission. Much of any MUSH's behaviour is written in it, so a PennMUSH game is programmed by its
players as much as it is configured.

Versions look like `1.8.8p0`: a major version, a minor version and a patchlevel. The patchlevel
changes often, and many games run a version a few patchlevels behind.

## What our July 2026 survey found

Of the 38 codebases in that survey, PennMUSH was one of two that answered *both* ways we ask for a
player count. It offers MSSP when asked, and it answers a `WHO` typed at the login screen. On the
game we probed the two numbers agreed, so we used PennMUSH as the control when testing other
servers.

The pre-login `WHO` matters because it is how the MUSH family publishes a player count at all; most
of the family offers no MSSP. The [MSSP](/reference/protocols/mssp) page explains why that split is
the reason this site checks four layers rather than one.

Modern PennMUSH negotiates CHARSET, so accented names arrive intact.

## Related servers

PennMUSH, **TinyMUX**, **RhostMUSH** and **CobraMUSH** share an ancestor and most of their
vocabulary, so a builder who knows one can read the others' softcode with some effort. They are not
compatible, though. Moving a database between them needs a conversion, and their function libraries
differ in ways that matter.

## SharpMUSH

A .NET server that runs PennMUSH softcode, written by the same person who runs this site. It is not
a fork, and nothing on this page was measured from it. It has [its own
page](/reference/codebases/sharpmush).
