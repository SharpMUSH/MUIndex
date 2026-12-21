---
kind: protocol
slug: mssp
title: MSSP
summary: The Mud Server Status Protocol, how a game describes itself to a crawler. Everything it reports is declared rather than measured, and this site labels it that way.
protocol: MSSP
home: https://www.mudhalla.net/tintin/protocols/mssp/
see-also: protocols/gmcp
see-also: codebases/dikumud
see-also: codebases/pennmush
---

MSSP is telnet option 70. A crawler sends `IAC DO MSSP`, and a server that supports it replies with
a table of names and values describing itself: name, player count, codebase, uptime, hostname,
port, genre, and anything else it chooses to publish.

It is the nearest thing the hobby has to a machine-readable directory entry, and several
directories are built on it.

## Everything in an MSSP report is a claim

This is where this site differs from other directories. An MSSP report is the game *telling you*
about itself. `GMCP 1` in an MSSP table means someone typed `1` into a configuration file, possibly
in 2011. It is not evidence that the server offers GMCP, and the two disagree often enough to be
worth showing.

So facts taken from MSSP are labelled **declared** here. Where we can measure the same fact, for
example by seeing whether a capability is actually negotiated, the site shows both side by side,
each with its age. If a game's MSSP has declared GMCP for six years and the server has never offered
it in a handshake, you can see that here and nowhere else.

The one field we do not use for anything is `CREATED`. It is a single hand-typed line, and using it
for anything would make that thing easy to game.

## Who answers it

MSSP is mostly a **Diku and LP** feature. In our July 2026 survey of 38 codebases, 28 published a player count
through MSSP and seven through a login-screen `WHO`, and only two did both, so the two groups barely
overlap. AresMUSH, TinyMUX, MUCK, RhostMUSH, CobraMUSH and TinyMUSH offer no MSSP at all.

That is why we check four layers rather than one: **a crawler that relies only on MSSP cannot see
most of the MUSH family**, which is a large part of the hobby and much of this site's audience.

## Ask instead of waiting

Many servers that fully support MSSP never send it unprompted. They answer `IAC DO MSSP` and stay
silent otherwise. A crawler that opens with `IAC WILL NAWS` and waits will report those games as
publishing nothing, which turns the crawler's silence into a claim about the server. We send
`IAC DO MSSP` when we connect.

## The plaintext form

An older variant has the client send the literal line `MSSP-REQUEST` at the login screen. We tested
it on twenty games. Three answered, and all three also answered telnet option 70. Eight servers
read the request as a **character name** and said so, using up one of the login attempts a stranger
gets.

So we use it sparingly. An address that has reported over option 70 never gets the plaintext form.
An address that has not gets **one** try, on a separate connection after the measurement. That way,
if a server takes the line as a name and asks for a password, our next command never lands in that
password prompt. An address that answers is asked again on later visits, and one that does not is
never asked again. A report that arrives this way is shown like any other MSSP report, and we do not
count it as the server offering option 70, because it did not.
