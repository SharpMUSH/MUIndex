---
kind: codebase
slug: cobramush
title: CobraMUSH
summary: A PennMUSH fork with its own division and power model. Few games run it, and they still answer.
codebase: CobraMUSH
home: https://cobramush.org/
see-also: codebases/pennmush
see-also: codebases/rhostmush
---

CobraMUSH forked from PennMUSH and added a *division* model: a hierarchy of staff authority with
powers that can be delegated, instead of the simple wizard and royalty levels PennMUSH uses. It
suits games that want to give out parts of staff authority without giving out all of it.

Most PennMUSH softcode runs on it. The differences are mostly in the permissions system the fork
was made to change.

## What it looks like from outside

No MSSP, a working pre-login `WHO`, and no telnet options negotiated on the game we measured. Every
client in the hobby can handle plain text over a plain socket, so negotiating nothing causes no
problems.
