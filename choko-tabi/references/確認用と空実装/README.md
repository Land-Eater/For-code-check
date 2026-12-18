# 確認用コード・空実装

動作確認用や未実装のファイルです。抽出の記録として保存しており、代表的な実装例には含めません。

処理の流れ: 必要な場合だけ参照

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [ActorSpawnerDeleteTest.cs](<ActorSpawnerDeleteTest.cs>) | キー入力による生成と削除の確認用。 |
| 2 | [RotateWithWASD.cs](<RotateWithWASD.cs>) | キー入力でモデルを回転する確認用。 |
| 3 | [MintBreathFunction.cs](<MintBreathFunction.cs>) | StartとUpdateが空のひな型。 |

## 実装のポイント

- 公開向けの主要コードとは分けて収録しています。

## 担当範囲について

MintBreathFunction.csは中身が空で、クラス名はAnimationFunctionです。ミントの実際の行動制御はcode/01にあります。

根拠コミット: `8790da7e`、`4392b5cf`。

[入口へ戻る](../../README.md)
