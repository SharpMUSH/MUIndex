---
kind: protocol
slug: charset
title: CHARSET
summary: RFC 2066's telnet option for agreeing on a text encoding. It is why accented names arrive intact, and its absence causes some subtle failures.
protocol: CHARSET
home: https://www.rfc-editor.org/rfc/rfc2066
see-also: protocols/ttype
see-also: connecting
see-also: codebases/tinymux
---

CHARSET is telnet option 42, from RFC 2066. One side offers a list of character sets, the other
picks one, and both then agree how bytes map to characters.

In practice the two sides settle on **UTF-8** or never negotiate at all. The MUSH family negotiates
it more often than the MUD family. TinyMUX, RhostMUSH and PennMUSH all do, which suits players who
write a lot of prose containing names.

## What happens without it

The client has to guess, usually ASCII or Latin-1. If it guesses ASCII, every byte above 0x7F
becomes a question mark. If it guesses Latin-1 on a UTF-8 server, every accented character turns
into two symbols. Both look like the game's fault and are not.

This matters for a crawler too. Most servers never negotiate CHARSET, so a crawler that decodes with
whatever the negotiation left behind is guessing for most of the catalogue. We keep the raw bytes and
decide once per session. If everything the server sent is well-formed UTF-8, we read it as UTF-8;
text in an older encoding almost never passes that test by accident. Otherwise we read it as
Latin-1, which keeps every byte and guesses nothing, and an operator can set the right encoding for
a game whose screen is in Big5 or a Cyrillic code page. We do not choose between older encodings on
a game's behalf.

## MSSP can be in a different encoding

An MSSP report travels in a subnegotiation, not in the text, and it is often written years later
than the world it describes, in a different editor. We have measured more than one Taiwanese LPMud
with a Big5 connect screen and a UTF-8 report. So we judge the report by its own bytes. A report
that is well-formed UTF-8 and contains anything outside ASCII is read as UTF-8 whatever the screen
turned out to be. A report that proves nothing either way is read the same way as the screen.

If you see a garbled character in a declared field on this site but not in the game's own output,
the report and the screen disagree in a way the bytes alone cannot settle. We can fix that by
setting the report's encoding for that game.
