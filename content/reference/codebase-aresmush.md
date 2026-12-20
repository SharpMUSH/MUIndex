---
kind: codebase
slug: aresmush
title: AresMUSH
summary: A roleplay server written in Ruby, with a web portal and scene tools built in rather than written in softcode.
codebase: AresMUSH
home: https://aresmush.com/
see-also: collaborative-roleplay
see-also: codebases/pennmush
see-also: codebases/evennia
---

AresMUSH is the newest widely used server built for **collaborative roleplay**, and it works
differently from the TinyMUSH line before it. A PennMUSH game builds its scene system, character
sheets and job queue in softcode written by whoever was on staff at the time. Ares ships those as
features, and a game's staff configure them instead of programming them.

It includes a **web portal** with character wikis, scene logs, forums and the game itself, all in a
browser. In a part of the hobby where people read scene logs afterwards, that matters a lot.

Configuration is in YAML, and extensions are Ruby plugins. Players get no in-game programming
language. That is safer and simpler, and it gives up much of the improvised building that MUSHes
are known for.

## What it looks like from outside

No MSSP. It answers a pre-login `WHO` with a **list of players** rather than a single number, and
our parser counts the entries. The game we measured negotiated no telnet options.

If you are choosing between Ares and PennMUSH for a new roleplay game, the main question is whether
you want to configure a system or write one.
