---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: C#と.NETで書かれ、PennMUSHのソフトコードを実行するMUSHサーバー。作者はこのサイトの運営者でもあります。
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSHは、このサイトを運営しているのと同じ人物が書いています。以下で実測とあるものはすべて、他のコードベースのページと同じくクローラーによるもので、これを使うゲームも他のどのゲームとも同じ規則で掲載しています。

これは、何かのフォークではなく、C#と.NETで一から書かれたMUSHサーバーです。PennMUSHのソフトコードを実行し、違いは自身のドキュメントに列挙されています。また、PennMUSH、TinyMUX、RhostMUSHのデータベースを取り込めます。telnetのポートに加えてWebポータルとDiscordとの橋渡しを備えているので、同じゲームをMU\*クライアント、ブラウザー、Discordのチャンネルから遊べます。

## 外から見たときの姿

MUSHの系統の大半とは違い、SharpMUSHはtelnetオプション70でMSSPに応じます。そのレポートは`CODEBASE`を`SharpMUSH`とその後に続くバージョンで示し、`FAMILY`を`TinyMUD`と申告します。これは正確ですがMUSHとは言っていないので、当サイトはコードベースの名前に基づいてSharpMUSHを[MUSH](/reference/mush-mud-muck-moo)の分類に入れています。手を加えていないインストールは、レポートでも`VERSION`への返答でも自分を`PennMUSH Emulation by SharpMUSH`と呼びます。最初に見つけたエンジン名を採るクローラーなら、これをPennMUSHと記録するでしょう。当サイトはSharpMUSHと記録します。

SharpMUSHはWebSocketの上でtelnetを提供することもでき、そうしているゲームはMSSPの`WEBSOCKET`フィールドでそのアドレスを示します。当サイトは申告されたアドレスをそれぞれハンドシェイクで確かめ、成功したものを、サーバーが選んだサブプロトコルとともにゲームのページに載せます。それがクライアントにとって何を意味するかは、[接続のしかた](/reference/connecting)を参照してください。掲載中のSharpMUSHのゲームがどのプロトコルを提供したかは、このページの上部の数字が示しています。

各ゲームのページの変更履歴は`CODEBASE`の変更をすべて記録しているので、ゲームがどのくらいの頻度で更新されているかもわかります。
