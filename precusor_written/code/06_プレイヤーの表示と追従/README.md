# 状態に応じた表示と遅延追従

向き・移動・接地・HP・無敵状態を表示へ反映し、過去の位置をたどる追従処理を担当しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: PlayerModelの状態変化 → Animator・SpriteRenderer・追従体の有効化へ反映／位置履歴を記録 → 遅延時刻の2点を補間

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [PlayerView.cs](<PlayerView.cs>) | 最初に読む。Initialize・UpDateFollowViews・ApllyDamageViewで状態の表示反映。 |
| 2 | [FollowPlayer.cs](<FollowPlayer.cs>) | Updateで位置履歴の更新と時刻補間。 |
| 3 | [PlayerFollowerView.cs](<PlayerFollowerView.cs>) | Initialize・SetActiveで追従体の向き・動作・表示を制御。 |

## 実装のポイント

- 状態値を購読し、Animatorのパラメータと左右反転を更新します。
- HPに応じて追従体を表示し、無敵中は本体の透明度を変えます。
- 時刻付き位置履歴から遅延時刻の座標を補間します。

## コードの見どころ

[FollowPlayer.cs](<FollowPlayer.cs>) の元ファイル74〜82行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
float t = Mathf.InverseLerp(
    from.time,
    to.time,
    targetTime
);

Vector3 targetPosition = Vector3.Lerp(
    from.position,
    to.position,
```

表示元の[PlayerModel](../01_プレイヤーの操作と接地/PlayerModel.cs)は操作機能側にあります。

## 担当範囲と共同編集

表示連携と遅延追従が担当範囲です。FollowPlayerの再出現時の履歴初期化などには他作者の変更があります。Animator Controller・スプライト制作は今回のコード抽出の対象外です。

- `PlayerView.cs`: 担当中心、96/96行。
- `FollowPlayer.cs`: 担当中心、79/89行。
- `PlayerFollowerView.cs`: 担当中心、52/52行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `288717b7`、`2a5fc407`、`6a630017`、`8fff99c4`、`cf047d61`、`ff5e117d`、`039dcf54`、`9de71861`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
