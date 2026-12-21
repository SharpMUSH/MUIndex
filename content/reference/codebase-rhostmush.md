---
kind: codebase
slug: rhostmush
title: RhostMUSH
summary: A MUSH server known for detailed permissions and a large built-in function set. No MSSP; answers a pre-login WHO.
codebase: RhostMUSH
home: https://github.com/RhostMUSH/trunk
see-also: codebases/pennmush
see-also: codebases/tinymux
see-also: codebases/cobramush
---

RhostMUSH is the fourth widely used server descended from TinyMUSH. Its permission and flag system
is much finer-grained than its relatives', and that is usually why a game picks it.

Its built-in function library is large. Softcode written for Rhost often needs rewriting before it
runs on PennMUSH or TinyMUX, wherever it uses functions those servers lack.

## What our July 2026 survey found

No MSSP. A pre-login `WHO` that answers with a count. CHARSET is negotiated.

No MSSP and a working `WHO` is the usual pattern in the MUSH family, and it is why this site reads
the login screen at all. In that survey, the codebases that publish counts through MSSP and those
that publish them through `WHO` barely overlap: 28 used MSSP, seven used `WHO`, and two used both.
