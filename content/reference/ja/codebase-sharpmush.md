---
kind: codebase
slug: sharpmush
title: SharpMUSH
summary: C#と.NETで書かれ、PennMUSHのソフトコードを実行するMUSHサーバー。当サイトと同じ作者によるもので、このページは何よりも先にそのことを述べます。
codebase: SharpMUSH
home: https://sharpmush.com/
see-also: codebases/pennmush
see-also: protocols/mssp
see-also: connecting
---

SharpMUSHは、このサイトを運営しているのと同じ人物が書いています。以下で実測とあるものはすべて、他のコードベースのページと同じくクローラーによるもので、これを使うゲームも他のどのゲームとも同じ規則で掲載しています。そのことを踏まえて、続きを読んでください。

これは、何かのフォークではなく、C#と.NETで一から書かれたMUSHサーバーです。PennMUSHのソフトコードを実行し、違いは自身のドキュメントに列挙されています。また、PennMUSH、TinyMUX、RhostMUSHのデータベースを取り込めます。telnetのポートに加えてWebポータルとDiscordとの橋渡しを備えているので、同じゲームをMU\*クライアント、ブラウザー、Discordのチャンネルから遊べます。

## 外から見たときの姿

MUSHの系統の大半とは違い、SharpMUSHはtelnetオプション70でMSSPに応じます。そのレポートはコードベースとバージョンを`SharpMUSH 1.2.3`のように名指しし、`FAMILY`を`TinyMUD`と申告します。これは正確ですがMUSHとは言っていないので、当サイトの[MUSH](/reference/mush-mud-muck-moo)という分類は、引き続きレポートから読み取るのではなく、コードベースの名前から導出しています。手を加えていないインストールは、レポートでも`VERSION`への返答でも自分を`PennMUSH Emulation by SharpMUSH`と呼びます。最初に見つけたエンジン名を採るクローラーなら、これをPennMUSHと読むでしょう。当サイトはSharpMUSHと読みます。

当サイトが実測したゲームでは、ハンドシェイクでCHARSET、MCCP、MXP、Puebloが提供され、テキストはUTF-8です。どのゲームもMSSPで`WEBSOCKET`のアドレスを申告しており、そこにあるサーバーは`telnet.mudstandards.org`のサブプロトコルを選んだので、それらのアドレスはゲームのページに、WebSocketの上を通る標準のtelnetとして載っています。それがクライアントにとって何を意味するかは、[接続のしかた](/reference/connecting)を参照してください。

バージョン番号の動きは速いです。ゲームのページの変更履歴は`CODEBASE`の変更をすべて記録しており、あるSharpMUSHのゲームでは、2026年12月12日から19日までの間に3回のパッチリリースが記録されています。
