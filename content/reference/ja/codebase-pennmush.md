---
kind: codebase
slug: pennmush
title: PennMUSH
summary: 最も広く使われているMUSHサーバー。softcode、長いリリースの歴史、そして当サイトの調査でMSSPとログイン前のWHOの両方に応答した2つだけのコードベースの一つ。
codebase: PennMUSH
home: https://www.pennmush.org/
see-also: codebases/tinymux
see-also: codebases/rhostmush
see-also: codebases/cobramush
see-also: codebases/sharpmush
see-also: mush-mud-muck-moo
see-also: protocols/mssp
---

PennMUSHは1991年のフォークを経てTinyMUSHから受け継がれたもので、長く続いているロールプレイMUSHの多くが
動かしているサーバーです。その決定的な特徴は**softcode**です。関数型の式言語で、しかるべきビットが
立っている人なら誰でもゲームの内側から編集でき、あるMUSHの振る舞いの大きな部分がそれで書かれています。
PennMUSHのゲームは、設定されるというより、プレイヤーたちによってプログラムされるものです。

バージョンは `1.8.8p0` のように読めます — メジャー、マイナー、そしてパッチレベル — そしてパッチレベルは
よく動きます。パッチレベルがいくつか遅れたバージョンでゲームが動いていることはよくあり、特筆すべき
ことではありません。

## 外から見たときの姿

PennMUSHは、当サイト自身の38サーバーの調査で、探査する経路の*両方*に応答した2つだけのコードベースの
一つです。求めればMSSPを提供し、ログイン画面で打ち込まれた `WHO` にも答えます。そして実測したゲームでは
その2つが一致していました — これは聞こえるより珍しいことで、そのおかげでPennMUSHは、他のサーバーを
試すときの対照になりました。

ログイン前の `WHO` は、便利さを超えた意味を持ちます。MUSHのファミリーがそもそも接続数を公開する手立てが
それだからです — このファミリーの残りの大半は、MSSPをまったく提供しません。この分断こそ、当サイトが
1層ではなく4層を探査する理由であり、それについては[MSSP](/reference/protocols/mssp)を参照してください。

現代のPennMUSHではCHARSETのネゴシエーションが普通であり、だからアクセント付きの名前も道中を無事に
生き延びます。

## 関連するサーバー

PennMUSH、**TinyMUX**、**RhostMUSH**、**CobraMUSH**は、共通の祖先と共有された語彙を持つ4つのサーバー
です — 一つを知っているビルダーなら、努力すれば別のもののsoftcodeも読めます。互換性はありません。
データベースは変換なしにこれらの間を移動しませんし、関数ライブラリも意味のある形で異なります。

## SharpMUSH

PennMUSHのソフトコードを実行する.NETのサーバーで、当サイトと同じ作者によるものです。フォークではなく、このページのどの内容もそこから実測されたものではありません。[専用のページ](/reference/codebases/sharpmush)があります。
