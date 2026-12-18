# 小さな接続変更・空行・using削除

型名の置換、コンストラクタの初期値調整、空行だけの帰属、using削除だけの差分を分けています。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: 各ファイルの担当マーカー → 根拠コミットと担当行の照合

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [DialogueDirectionController.cs](<DialogueDirectionController.cs>) | PlayerToUnityBridgeへの参照型変更のみ。 |
| 2 | [BossDefeatController.cs](<BossDefeatController.cs>) | PlayerToUnityBridgeへの参照型変更のみ。 |
| 3 | [EndingController.cs](<EndingController.cs>) | PlayerToUnityBridgeの検索型変更1行。 |
| 4 | [EndingSequenceChecks.cs](<EndingSequenceChecks.cs>) | 確認コード中のPlayerToUnityBridge型変更4行。 |
| 5 | [BossStartController.cs](<BossStartController.cs>) | PlayerToUnityBridgeへの参照型変更のみ。 |
| 6 | [AreaTransitionController.cs](<AreaTransitionController.cs>) | 読込状態通知の追加とusing等の5行。 |
| 7 | [ClipBoardView.cs](<ClipBoardView.cs>) | using・括弧・空行の4行のみ。表示処理を本人の実装とは数えない。 |
| 8 | [MaterializingCubeModel.cs](<MaterializingCubeModel.cs>) | コンストラクタ引数と初期値代入の2行のみ。 |
| 9 | [MaterializingCubeView.cs](<MaterializingCubeView.cs>) | 空行1行のみ。 |
| 10 | [RevolveBearingView.cs](<RevolveBearingView.cs>) | 0b092432でEditor用usingを削除。現在の帰属行は0。 |
| 11 | [BeltConveyorController.cs](<BeltConveyorController.cs>) | 0b092432でUnityEditorのusingを削除。現在の帰属行は0。 |

## 実装のポイント

- 会話・ボス・エンディング全体を担当実績として扱っていません。
- 削除だけの変更は現在のblameへ残らず、帰属行が0です。マーカーはありません。

## 担当範囲と共同編集

各ファイルの本文全体は文脈確認のために収録しています。ClipBoardViewとMaterializingCubeViewの本人行はusing・括弧・空行であり、その表示処理の実装担当を意味しません。

- `DialogueDirectionController.cs`: 部分担当、4/337行。
- `BossDefeatController.cs`: 部分担当、3/432行。 コピー検出(-M -C -C)では帰属行が4/432（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
- `EndingController.cs`: 部分担当、1/260行。 コピー検出(-M -C -C)では帰属行が2/260（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
- `EndingSequenceChecks.cs`: 部分担当、4/322行。
- `BossStartController.cs`: 部分担当、3/928行。 コピー検出(-M -C -C)では帰属行が4/928（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
- `AreaTransitionController.cs`: 部分担当、5/305行。 コピー検出(-M -C -C)では帰属行が7/305（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
- `ClipBoardView.cs`: 部分担当、4/65行。
- `MaterializingCubeModel.cs`: 部分担当、2/17行。
- `MaterializingCubeView.cs`: 部分担当、1/44行。
- `RevolveBearingView.cs`: 部分担当、0/42行。
- `BeltConveyorController.cs`: 部分担当、0/38行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `c94846ba`、`d1114a12`、`48e09dcc`、`c50632ea`、`0da092a3`、`0b092432`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
