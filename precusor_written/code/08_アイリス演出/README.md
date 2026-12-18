# プレイヤーを中心に開閉するアイリス演出

画面上の円形マスクの半径を時間で変化させるアイリス演出と、そのShaderを担当しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: IrisIn／IrisOut → AnimateRadiusで半径補間 → Materialの_Radius更新 → fragで中心からの距離に応じ透明化

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [IrisController.cs](<IrisController.cs>) | 最初に読む。IrisIn・IrisOut・AnimateRadiusで半径更新を確認。 |
| 2 | [IrisShader.shader](<IrisShader.shader>) | fragで画面比率の補正と円形マスクを確認。 |

## 実装のポイント

- 開始中のコルーチンを止めて、新しい目標半径へ切り替えます。
- Shaderは画面比率を補正して中心からの距離を計算します。

## コードの見どころ

[IrisController.cs](<IrisController.cs>) の元ファイル171〜178行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
float currentRadius = Mathf.Lerp(
    startRadius,
    targetRadius,
    t
);

_irisMaterial.SetFloat("_Radius", currentRadius);

```

## 担当範囲と共同編集

半径の補間と円形マスクが担当の中心です。IrisControllerは共同編集で、対象の実行時設定・待機用Routine・即時リセットなども現在の本文に含まれます。導入コミットの作者情報だけではShaderや定型処理の原著性は保証できません。

- `IrisController.cs`: 担当中心、98/185行。
- `IrisShader.shader`: 担当中心、82/82行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `f691d1b2`、`0fabd8da`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
