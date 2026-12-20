---
kind: client
slug: atlantis
title: Atlantis
summary: A macOS-only client, long-lived and long in beta. Its own site says its scripting no longer works, the only sourced "no" in this section.
home: https://www.riverdark.net/atlantis/
platform: macOS
capability: screen reader | unknown |
capability: TLS | yes | https://www.riverdark.net/atlantis/history.php
capability: UTF-8 | yes | https://www.riverdark.net/atlantis/history.php
capability: MCCP | yes | https://www.riverdark.net/atlantis/history.php
capability: GMCP | unknown |
capability: MSDP | unknown |
capability: ATCP | unknown |
capability: MXP | unknown |
capability: MSP | unknown |
capability: scripting | no | https://www.riverdark.net/atlantis/
see-also: clients/mudlet
see-also: protocols/charset
---

Atlantis is a native macOS client that dates from Mac OS X 10.3 and was updated for 64-bit around
the Catalina release. It supports RFC 2066 character-set negotiation and Unicode, which is more than
its age suggests, and it supports MCCP and SSL.

## The one "no" in this section

Its scripting used Perl through the CamelBones bridge, and the project's home page says it no
longer works: Apple changed how it ships Perl, and the library's author died some years ago. That is
a documented absence, which is different from an unknown, and it is the only one in the client
section. Every other gap in these tables is something we could not establish.

## What we could not establish

The full version history is public. It mentions **MCCP**, **SSL** and **charset negotiation**, and
never mentions GMCP, MSDP, ATCP or MSP. MXP appears once, planned for a version after 1.0.0 that has
not been released.

The scripting API has a Perl `Atlantis::Speak()` call, which could be mistaken for screen-reader
support. It is a scripted text-to-speech call, in a scripting system the project says does not
work. VoiceOver, "accessible" and "screen reader" do not appear on the home page, the downloads
page, the version history or the archived user guide.

The current download is 0.9.9.8, still labelled beta, and the site gives no release date for it.
