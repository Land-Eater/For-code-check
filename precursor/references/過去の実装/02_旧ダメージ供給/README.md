# 過去：単純なダメージ量の供給

削除前a19ba08c時点のDamageDealerです。Inspectorで指定した量をDamageInfoとして公開する旧構成を記録しています。

対象版: 過去の実装。 `a19ba08cbb54f6da4f4ae87bfa220a7a603fdab2`。

処理の流れ: Inspectorのdamage → Damageプロパティ → DamageInfo

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [DamageDealer.cs](<DamageDealer.cs>) | 最初に読む。DamageプロパティがDamageInfoを生成。 |

## 実装のポイント

- 8f93a7ceでこのパスのファイルが削除され、現在のDamage配下の構成へ移行しています。

## 担当範囲と共同編集

現在のDamageDealerの衝突・弾道・ヒット管理を実装したという意味ではありません。旧データ供給のみの小さなコードです。

- `DamageDealer.cs`: 担当中心、13/13行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `1461691d`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../../README.md>)
