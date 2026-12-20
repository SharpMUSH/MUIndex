---
kind: codebase
slug: muck
title: MUCK
summary: A TinyMUD descendant with its own Forth-like in-game language, and a social culture separate from the MUSH side.
codebase: MUCK
home: https://www.fuzzball.org/
see-also: mush-mud-muck-moo
see-also: codebases/tinymush
see-also: codebases/moo
---

MUCK, which nearly always means **Fuzzball MUCK**, is a sibling of the MUSH line rather than a
descendant. Both come from TinyMUD, and both put a programming language inside the game.

The language is the obvious difference. MUF (*Multi-User Forth*) is stack-based and looks nothing
like MUSH softcode, so a builder fluent in one is a beginner in the other. MUCK also has MPI, a
smaller inline language for the jobs softcode does on a MUSH.

Many of the hobby's social and fandom worlds are MUCKs. They tend to centre on hanging out and
conversation rather than on scenes with a start and an end, which sets them apart from roleplay
MUSHes in how people play, whatever the theme.

## What it looks like from outside

No MSSP. A pre-login `WHO` that answers with a count. No telnet options negotiated on the game we
measured. One detail from the survey: its `WHO` reply ended with a trailing space and no newline,
which is enough to make a careless parser report nothing.
