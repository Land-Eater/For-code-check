# Inspectorでの設定支援

条件付きフィールド表示と、ISwitchを実装するComponentの参照設定を補助するコードです。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: 属性／参照フィールド → PropertyDrawer → 条件に応じ表示／Componentを検索

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [SwitchReferenceDrawer.cs](<SwitchReferenceDrawer.cs>) | 最初に読む。OnGUI・FindSwitchComponentで参照設定を支援。 |
| 2 | [ShowIfDrawer.cs](<ShowIfDrawer.cs>) | CreatePropertyGUIでbool条件から表示を切り替え。 |
| 3 | [ShowIfAttribute.cs](<ShowIfAttribute.cs>) | コンストラクタとConditionNameで表示条件を指定。 |

## 実装のポイント

- 実行時のゲーム機能とは分けて、Editor向け補助コードとして収録しています。

## 担当範囲と共同編集

この3ファイルの行帰属は対象作者ですが、定型的なEditor APIの利用と独自設計の区別はGitだけでは確定できません。

- `SwitchReferenceDrawer.cs`: 担当中心、82/82行。
- `ShowIfDrawer.cs`: 担当中心、36/36行。
- `ShowIfAttribute.cs`: 担当中心、11/11行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `eaf871b4`、`0da092a3`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
