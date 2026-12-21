---
kind: codebase
slug: coffeemud
title: CoffeeMUD
summary: A MUD server in Java, with the largest MSSP report in our July 2026 survey, and support for many protocols.
codebase: CoffeeMUD
home: https://www.coffeemud.net/
see-also: codebases/dikumud
see-also: protocols/mssp
---

CoffeeMUD is a MUD server written in Java, which makes it one of the few in the hobby not written
in C. It has a lot of built-in features, including its own web server, mail, forums and a large
class and skill system.

It is still actively maintained, which is uncommon among the servers in this section.

## What our July 2026 survey found

MSSP and **MCCP2**. CoffeeMUD was one of three servers, out of twenty we tried, that also answered
the *plaintext* `MSSP-REQUEST` form, an older variant that some servers still support.

Its MSSP report was the largest in the survey, at **47 fields**, and it lists `PORT` nine times
for nine ports. That is valid: MSSP variables can hold lists. A crawler that joins a multi-valued
`PORT` into one string turns `"80" "23" "4201"` into the number `80234201`. This project shipped
that bug and fixed it, and the parser now keeps values as lists throughout.
