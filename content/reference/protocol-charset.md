---
kind: protocol
slug: charset
title: CHARSET
summary: RFC 2066's telnet option for agreeing an encoding. The reason a game's accented names survive the trip, and the source of some subtle failures when it is absent.
protocol: CHARSET
home: https://www.rfc-editor.org/rfc/rfc2066
see-also: protocols/ttype
see-also: connecting
see-also: codebases/tinymux
---

CHARSET is telnet option 42, specified in RFC 2066. One side offers a list of character sets, the
other picks one, and both then agree on how bytes map to characters.

In practice the negotiation settles on **UTF-8** or is not held at all. The MUSH family negotiates it
noticeably more than the MUD family — TinyMUX, RhostMUSH and PennMUSH all do — which reflects a
population that writes prose with names in it.

## What happens without it

A client has to guess, and the usual guess is either ASCII or Latin-1. Guess ASCII and every byte
above 0x7F becomes a question mark; guess Latin-1 on a UTF-8 server and every accented character
becomes two pieces of punctuation. Both failures look like the game's fault and are not.

For a crawler this bites in a specific place: most servers never negotiate CHARSET, so a crawler that
decodes with whatever the negotiation left behind is guessing for most of the catalogue. We keep the
bytes instead and decide once per session. If everything the server sent is well-formed UTF-8, we
read it as UTF-8, which almost never happens by accident to text in an older encoding. Otherwise we
read it as Latin-1, which loses no byte and guesses at nothing, and an operator can name the right
encoding for a game whose screen is in Big5 or a Cyrillic code page. We do not choose between legacy
encodings on a game's behalf.

## MSSP can be in a different encoding

An MSSP report travels in a subnegotiation rather than in the text, and it is often written in a
different editor, years later, from the world it describes. A Taiwanese LPMud with a Big5 connect
screen and a UTF-8 report is a shape we have measured more than once. So the report is judged on its
own bytes: a report that is well-formed UTF-8 and contains anything beyond ASCII is read as UTF-8
whatever the screen turned out to be, and one that proves nothing is read the same way as the
screen.

If you see a mangled character in a declared field on this site and not in the game's own output,
the report and the screen disagree in a way the bytes alone do not settle. That can be fixed on our
side, by stating the report's encoding for that game.
