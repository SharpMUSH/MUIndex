---
kind: codebase
slug: tinymux
title: TinyMUX
summary: The other big MUSH server. Softcode close to PennMUSH's, no MSSP, and a working pre-login WHO.
codebase: TinyMUX
home: https://www.tinymux.org/
see-also: codebases/pennmush
see-also: codebases/tinymush
see-also: codebases/rhostmush
see-also: mush-mud-muck-moo
---

TinyMUX is the other server that most established roleplay MUSHes run. For many players, whether a
game uses it or PennMUSH comes down to which one the staff learned first. Versions look like `2.12`.

Like PennMUSH it descends from TinyMUSH. Its softcode is close enough that a builder moving between
the two is translating rather than starting over. There are real differences in the function
libraries, some parsing edge cases and the `@`-command set, and they are why moving a database
between the two is a project rather than an export.

## What it looks like from outside

**No MSSP.** TinyMUX does not offer it at all. Along with AresMUSH, MUCK, RhostMUSH, CobraMUSH and
TinyMUSH, it is invisible to a directory that relies only on MSSP. Its player count comes from a
login-screen `WHO`, which it answers with a plain count.

It does negotiate CHARSET, so it handles non-ASCII text better than most of its relatives.

## Where the counts come from

If you compare this site's number for a TinyMUX game with another directory's, note that we read
the login-screen `WHO` and most crawlers do not. A directory built only on MSSP shows these games
with no count, or leaves them out.
