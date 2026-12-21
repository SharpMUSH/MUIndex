---
kind: client
slug: vipmud
title: VIP Mud
summary: A commercial Windows client designed for blind players. It names seven screen readers and publishes almost nothing about protocol support.
home: https://www.gmagames.com/vipmud.shtml
platform: Windows
capability: screen reader | yes | https://www.gmagames.com/vipmud.shtml
capability: TLS | unknown |
capability: UTF-8 | unknown |
capability: MCCP | unknown |
capability: GMCP | unknown |
capability: MSDP | unknown |
capability: ATCP | unknown |
capability: MXP | unknown |
capability: MSP | yes | https://www.gmagames.com/vipmud.shtml
capability: scripting | yes | https://www.gmagames.com/vipmud.shtml
see-also: clients/mudlet
see-also: clients/blightmud
---

VIP Mud is the only client in this section designed around accessibility from the start. It is a
commercial Windows program costing thirty dollars, with a thirty-day full trial, after which it
keeps working with fewer features.

Its accessibility claim is the strongest here and also the most specific. The product page names
**JAWS, Window-Eyes, System Access, NVDA, Cobra, SuperNova/Hal and Microsoft SAPI** as working out
of the box. It describes features built for screen-reader users: different voices for each window
and type of output, keeping spam out of speech while still showing it, and several ways of
suppressing ASCII art, which is one of the hardest things a MUD sends for a screen reader to handle.

## Why the rest of the table is empty

The vendor publishes a product page but no manual. The page does not mention GMCP, MSDP, MCCP, MXP,
ATCP, TLS or character encoding, and calls the product "a Telnet-based client" without further
detail. **Nine unknowns in a row is not a verdict on the software.** It is what the table looks like
when the only source is one page. Showing them as nine noes would misrepresent a product that may
support all of them.

We also could not establish a release date for the current version, or whether it is still being
developed. The vendor was acquired in February 2025, and the product page shows a 2016 copyright.
