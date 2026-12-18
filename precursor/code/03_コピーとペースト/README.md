# 物体のコピー・ペーストとスロット解放

物体のコピー情報を取得し、マウス位置へ生成する基本処理と、接触によるスロット解放を担当しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: ClipBoardInputで入力・座標取得 → CopyでICopyableを取得 → WriteClipBoardCommandで保存 → PasteでPrefab生成 → 成功イベント

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [ClipBoardController.cs](<ClipBoardController.cs>) | 最初に読む。Copy・Pasteで物体取得からPrefab生成までを追う。 |
| 2 | [ClipBoardInput.cs](<ClipBoardInput.cs>) | OnCopy・OnPaste・TryGetMouseWorldPositionで入力と座標を渡す。 |
| 3 | [WriteClipBoardCommand.cs](<WriteClipBoardCommand.cs>) | OnExecuteでコピー元を検証しModelへ格納。 |
| 4 | [ClipBoardModel.cs](<ClipBoardModel.cs>) | SetSlotCount・SetCurrentDataで現在の保存先と0スロット処理を確認。 |
| 5 | [ICopyable.cs](<ICopyable.cs>) | GetDataとIsPastedによるコピー対象の契約。 |
| 6 | [LockedCopyPasteSlot.cs](<LockedCopyPasteSlot.cs>) | OnTriggerEnter2D・IsPlayerで一度だけスロット解放。 |

## 実装のポイント

- 元の物体とペースト済み物体をIsPastedで区別します。
- スロット数が0の際のガードと、解放アイテムの多重接触防止を含みます。
- 現在のController・Modelは共同編集で大きく拡張されており、部分担当のマーカーから残っている行を確認できます。

## コードの見どころ

[ClipBoardController.cs](<ClipBoardController.cs>) の元ファイル38〜42行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
CopyableObjectData data = copyObj.GetData();
if (data == null || data.Prefab == null) return;

this.SendCommand(new WriteClipBoardCommand(copyObj));
GameArchitecture.Interface.SendEvent(new ClipBoardCopiedEvent());
```

## 担当範囲と共同編集

基本コピー取得・生成処理、入力接続、0スロット時の処理、解放アイテムが担当範囲です。現在の複数スロット管理、回数消費、状態保存、生成数制限、破棄とDisposeの多くは他作者の変更です。現在のコピー機能全体を単独実装したという意味ではありません。CopyableObjectDataとClipBoardViewの小さな帰属は補足に分けています。

- `ClipBoardController.cs`: 部分担当、52/166行。
- `ClipBoardInput.cs`: 部分担当、42/119行。 コピー検出(-M -C -C)では帰属行が39/119（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
- `WriteClipBoardCommand.cs`: 担当中心、17/22行。
- `ClipBoardModel.cs`: 部分担当、21/124行。
- `ICopyable.cs`: 担当中心、8/8行。
- `LockedCopyPasteSlot.cs`: 担当中心、31/31行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `1d828942`、`26374675`、`29e04221`、`48e09dcc`、`4afbc6a5`、`847ab5f2`、`fd94e833`、`dd9ff76c`、`071ca8ee`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
