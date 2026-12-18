# プレイヤー状態の操作とモデル拡張

状態変更を呼び出すControllerを作成し、眠気・ストレスの上限値や範囲制限を既存Modelへ追加しました。

処理の流れ: Controllerから状態変更 → Modelで値を範囲内に制限 → 変更を通知

## 読む順番

| 順番 | コード | 注目する箇所 |
| --- | --- | --- |
| 1 | [PlayerController.cs](PlayerController.cs) | 最初に読む。HealHP、Sleep、AddStressの委譲。 |
| 2 | [PlayerStatusModel.cs](PlayerStatusModel.cs) | 眠気・ストレスの上限値、SetStress、ClampStatus等の追加箇所。 |

## 実装のポイント

- Controller側からModelの回復・状態変更メソッドを呼び出します。
- 眠気・ストレスに上限値を追加し、設定値を範囲内に制限する処理を実装しました。

## 担当範囲について

HPの基本Modelは既存実装です。プレイヤー名設定、命名変更、後続の状態処理にも他作者の変更を含みます。プレイヤーシステム全体を担当したという意味ではありません。

各コード冒頭に役割・担当区分・元パスを記載しています。部分担当は連続する担当行をマーカーで囲んでいます。

根拠コミット: [`99097d29`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/99097d29)。

[担当機能の一覧](../../担当機能まとめ.md) ／ [入口へ戻る](../../README.md)
