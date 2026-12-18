# 動作確認用コードと未完成のCommand

キー入力やテスト用物体で状態を確認するコードと、実処理が空のCommandを集めています。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: テスト入力／Inspector変更 → 状態や表示を確認

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [PTestController.cs](<PTestController.cs>) | 最初に読む。Updateで状態ログとHP変更キーを確認。 |
| 2 | [IrisTester.cs](<IrisTester.cs>) | Updateでアイリス演出の確認操作。 |
| 3 | [TestBox.cs](<TestBox.cs>) | Awake・GetDataでコピー対象の確認用物体を用意。 |
| 4 | [TestBoxView.cs](<TestBoxView.cs>) | changeViewでペースト状態に応じた透明度変更。 |
| 5 | [EditorTest.cs](<EditorTest.cs>) | ShowIf属性の表示条件を試すためのフィールド。 |
| 6 | [ChangeSlotCountCommand.cs](<ChangeSlotCountCommand.cs>) | OnExecuteはModel取得後に空ブロック。未完成の処理。 |

## 実装のポイント

- 完成した主要機能の件数へは加えていません。
- ChangeSlotCountCommandはModel取得後の実処理が空です。現在の解放処理は別のSetClipBoardSlotCountCommandを利用します。

## 担当範囲と共同編集

確認用コードであり、検証済みテストスイートや完成機能を示すものではありません。TestBoxViewには他作者の変更があります。

- `PTestController.cs`: 担当中心、40/40行。
- `IrisTester.cs`: 担当中心、18/18行。
- `TestBox.cs`: 担当中心、27/27行。
- `TestBoxView.cs`: 担当中心、25/27行。
- `EditorTest.cs`: 担当中心、9/9行。
- `ChangeSlotCountCommand.cs`: 担当中心、20/20行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `1461691d`、`cf047d61`、`f691d1b2`、`4afbc6a5`、`0da092a3`、`04923c6c`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
