---
kind: orientation
slug: mush-mud-muck-moo
title: MUSH, MUD, MUCK, MOO — what the words mean
summary: Four words for four families of server software, none of which is a genre. What each one tells you about a game.
see-also: collaborative-roleplay
see-also: connecting
see-also: codebases/pennmush
see-also: codebases/aresmush
see-also: codebases/muck
see-also: codebases/moo
see-also: codebases/evennia
---

Each of these words names a **family of server software**, not a kind of game. That is why "is this
a MUSH or a MUD?" is hard to answer: the person asking usually wants to know about the game's
culture, and the word only tells you which server it runs.

## MUD

The oldest term, and now the broadest. It began as *Multi-User Dungeon*, Bartle and Trubshaw's 1978
game, and by the mid-nineties it covered every text-based multiplayer world.

In the narrow sense it means the **DikuMUD and LPMud lines**: servers built around levels, combat,
equipment, and area files of rooms that builders write in advance. When someone says "I play a MUD"
and means something specific, they usually mean this.

The listing can show each line on its own: [the DikuMUD games](/games?lineage=DikuMUD) and
[the LPMud games](/games?lineage=LPMud).

## MUSH

*Multi-User Shared Hallucination*, from the TinyMUD line. What defines a MUSH is its **softcode**,
not its theme. MUSH servers include a programming language that players use from inside the game,
so a player with build permissions can create rooms, objects and behaviour without editing source
files or restarting the server.

That design shaped the culture. MUSHes usually have few automated systems and a lot of human
activity, such as staff-run plots, written scenes and application processes, because the players
are also the builders.

PennMUSH, TinyMUSH, TinyMUX, RhostMUSH, CobraMUSH, AresMUSH and SharpMUSH all belong to this line,
and none of them says so. MSSP has no `MUSH` value to publish, and apart from PennMUSH and SharpMUSH
these servers publish no MSSP at all. So we group them ourselves rather than reading the grouping
from the games, and that is why [the MUSH games](/games?lineage=MUSH) are marked *derived* wherever
they appear.

## MUCK

Another TinyMUD descendant. It has its own softcode, MUF, a Forth-like language, and a long history
of social and furry-fandom worlds. Technically it is close to MUSH, but people who play both
generally treat them as different things. See [the MUCK games](/games?lineage=MUCK).

## MOO

*MUD, Object-Oriented*. In a MOO nearly everything is written in the MOO language by the people
using it, from inside the game. LambdaMOO is the ancestor, and MOOs have been used as much in
education and research as in games. See [the MOO games](/games?lineage=MOO).

## What to ask instead

These three questions tell you more than the four-letter word:

1. **Is there combat, and is it automated?** This separates the Diku and LP lines from the TinyMUD
   line more reliably than any name.
2. **Who builds?** Only staff, or anyone with build permission?
3. **Is play scheduled or drop-in?** Arranged scenes and posed roleplay, or log in and go?

The listing can answer part of the first question. The **codebase** we measured for a game tells
you which family its server comes from, and the **lineage** facet lets you filter by family. It
cannot tell you about a game's culture.

The codebase is measured and the lineage is not. Lineage is our own grouping of what a game told
us, so it carries its own label, **derived**, beside *measured* and *declared*. When a codebase has
no clear parent we leave it out of every lineage rather than file it under the closest one, and
several of those games say the same about themselves by publishing `FAMILY Custom`.
