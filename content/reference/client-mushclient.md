---
kind: client
slug: mushclient
title: MUSHclient
summary: The long-established Windows client. Five scripting languages, plugins that carry most of its protocol support, and releases that have slowed.
home: https://www.mushclient.com/
platform: Windows
platform: Linux (Wine)
capability: screen reader | unknown |
capability: TLS | unknown |
capability: UTF-8 | unknown |
capability: MCCP | yes | https://www.mushclient.com/mushclient/mccp.htm
capability: GMCP | unknown |
capability: MSDP | unknown |
capability: ATCP | yes | https://www.mushclient.com/gmcp
capability: MXP | yes | https://www.mushclient.com/mushclient/doc/general/features.html
capability: MSP | yes | https://github.com/nickgammon/mushclient/blob/master/plugins/msp.xml
capability: scripting | yes | https://www.mushclient.com/mushclient/doc/general/features.html
see-also: clients/mudlet
see-also: clients/potato
see-also: protocols/mccp
---

MUSHclient is Nick Gammon's MIT-licensed Windows client, and for many years it was the usual choice
on Windows. It can be scripted in Lua, VBScript, JScript, PerlScript and Python, and plugins rather
than the core provide much of what it does. That design is also why several rows in its table are
hard to answer.

The last tagged release is **5.06, from March 2019**. Commits still go into the repository, and
release notes exist for a 5.07 that has not been released.

## Why so many rows say unknown

In each case we could not establish an answer, for different reasons:

- **GMCP**: the project's page on GMCP shows an *example* plugin you could write, not a feature the
  client has, so the cell says unknown rather than yes.
- **TLS**: the documented method is to run a separate `stunnel` process. A commit adding TLS through
  OpenSSL landed on the master branch in 2026 but is not in any release, so there is nothing a user
  can install today that we can point to.
- **UTF-8**: CHARSET negotiation appears in the unreleased 5.07 notes, and in no documentation for a
  released version that we could find.
- **MSDP**: no information either way.
- **Screen reader**: the client ships a text-to-speech plugin that uses Windows SAPI, which is not
  screen-reader support. The manual has no accessibility section, and the author has explained on
  his forum why the output window is hard for a screen reader to use: it has no concept of a current
  line. We could not establish an answer, so the table gives none.

None of these is a *no*, and several may well be a yes that we could not confirm.
