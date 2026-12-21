---
kind: codebase
slug: tinymush
title: TinyMUSH
summary: The ancestor of the MUSH line, still running games. It showed this crawler that its own negotiation bytes could break the next command it sent.
codebase: TinyMUSH
home: https://github.com/TinyMUSH/TinyMUSH
see-also: codebases/pennmush
see-also: codebases/tinymux
see-also: mush-mud-muck-moo
---

TinyMUSH is the server that PennMUSH, TinyMUX, RhostMUSH and CobraMUSH all descend from, and games
still run it. Development continues slowly.

## What our July 2026 survey found

No MSSP. A pre-login `WHO` that answers with a sentence like `0 Players logged in, 22 record, no
maximum.`

## The bug it found in our crawler

TinyMUSH exposed a defect in this site's crawler, and the fix shows what "measured" is meant to
mean here.

For weeks our probe recorded TinyMUSH's player count as unknown. We had guessed that its reply
lacked a trailing newline, but it has one. When we captured the traffic, the cause turned out to be
ours. **TinyMUSH does not parse telnet at its login screen**, so the three bytes of `IAC DO MSSP` we
send on connecting went into its input buffer as if someone had typed them. The next line it read
was three control bytes followed by `WHO`. It has no such command, so it showed its connect screen
again and gave no player count.

The probe now sends a bare newline after negotiating and throws away whatever comes back. That
output is a reaction to bytes we chose to send, so it is neither the game's connect screen nor its
answer. TinyMUSH now reads correctly, and the probe takes a third of the time it did.

Without that check, a directory would have said "this game does not report its players"
indefinitely, and the statement would have been about the directory, not the game.
