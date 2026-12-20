---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: 一台用 C# 在 .NET 上写成、运行 PennMUSH 软代码的 MUSH 服务器，作者与本站相同，本页先把这一点说在前面。
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSH 的作者就是运营本站的那个人。下面凡是实测的内容，都和其他每个代码库页面一样来自爬虫，运行它的游戏也按和其他任何游戏相同的规则收录。请带着这一点读下去。

它是一台从零开始用 C# 在 .NET 上写成的 MUSH 服务器，不是任何东西的分叉。它运行 PennMUSH 软代码，差异列在它自己的文档里，并能导入 PennMUSH、TinyMUX 和 RhostMUSH 的数据库。除了 telnet 端口，它还自带一个网页门户和一个 Discord 桥接，所以同一个游戏可以从 MU\* 客户端、浏览器和 Discord 频道里玩。

## 从外面看是什么样

和 MUSH 一脉的大多数不同，SharpMUSH 通过 telnet 选项 70 应答 MSSP。它的报告写明代码库和版本，形如 `SharpMUSH 1.2.3`，并把 `FAMILY` 自述为 `TinyMUD`，这没错，但没有说 MUSH，所以本站的 [MUSH](/reference/mush-mud-muck-moo) 归类仍然是从代码库名字推算出来的，而不是从报告里读到的。一个没改过的安装会自称 `PennMUSH Emulation by SharpMUSH`，在报告里和对 `VERSION` 的回复里都是如此，一个只取它找到的第一个引擎名的爬虫会把它读成 PennMUSH。我们把它读成 SharpMUSH。

在我们实测过的游戏上，握手提供了 CHARSET、MCCP、MXP 和 Pueblo，文本是 UTF-8。每一个还在 MSSP 里自述了一个 `WEBSOCKET` 地址，那里的服务器选择了 `telnet.mudstandards.org` 子协议，所以这些地址在游戏页面上列为承载在 WebSocket 上的标准 telnet。这对客户端意味着什么，见[如何连接](/reference/connecting)。

版本号变得很快。游戏页面的变更记录会记下每一次 `CODEBASE` 的变化，在一个 SharpMUSH 游戏上，它显示 2026 年 12 月 12 日到 19 日之间有三次补丁发布。
