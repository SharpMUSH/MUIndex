---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: 一台用 C# 在 .NET 上写成、运行 PennMUSH 软代码的 MUSH 服务器。它的作者也运营本站。
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSH 的作者就是运营本站的那个人。下面凡是实测的内容，都和其他每个代码库页面一样来自爬虫，运行它的游戏也按和其他任何游戏相同的规则收录。

它是一台从零开始用 C# 在 .NET 上写成的 MUSH 服务器，不是任何东西的分叉。它运行 PennMUSH 软代码，差异列在它自己的文档里，并能导入 PennMUSH、TinyMUX 和 RhostMUSH 的数据库。除了 telnet 端口，它还自带一个网页门户和一个 Discord 桥接，所以同一个游戏可以从 MU\* 客户端、浏览器和 Discord 频道里玩。

## 从外面看是什么样

和 MUSH 一脉的大多数不同，SharpMUSH 通过 telnet 选项 70 应答 MSSP。它的报告把 `CODEBASE` 写成 `SharpMUSH` 后面跟着版本号，并把 `FAMILY` 设为 `TinyMUD`。这没错，但没有说 MUSH，所以本站是根据代码库的名字把 SharpMUSH 归入 [MUSH](/reference/mush-mud-muck-moo) 的。一个没改过的安装会自称 `PennMUSH Emulation by SharpMUSH`，在报告里和对 `VERSION` 的回复里都是如此。一个只取它找到的第一个引擎名的爬虫会把它记成 PennMUSH。我们把它记成 SharpMUSH。

SharpMUSH 也能通过 WebSocket 提供 telnet，这样做的游戏会在 MSSP 的 `WEBSOCKET` 字段里给出地址。我们用一次握手检查每个自述的地址，游戏页面会列出握手成功的地址，以及服务器选择的子协议。这对客户端意味着什么，见[如何连接](/reference/connecting)。收录的 SharpMUSH 游戏向我们提供了哪些协议，见本页顶部的数字。

每个游戏页面的变更记录都会记下每一次 `CODEBASE` 的变化，所以也能看出一个游戏多久更新一次。
