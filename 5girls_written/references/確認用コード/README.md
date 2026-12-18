# 機能の確認用コードとデータ

キー入力やコマンド送信で対象機能を呼び出す、Unity上での確認用コードです。

## 読む順番

| 順番 | コード・データ | 注目する箇所 |
| --- | --- | --- |
| 1 | [GameTimeTest.cs](GameTimeTest.cs) | 時間操作の確認。 |
| 2 | [FireTimeTest.cs](FireTimeTest.cs) | 時刻とイベント発火の確認。 |
| 3 | [NotFireEventDebugger.cs](NotFireEventDebugger.cs) | 日付・時刻に関する確認。 |
| 4 | [HealMethodTest.cs](HealMethodTest.cs) | 状態変更の確認。 |
| 5 | [_DebugForDailyEvent.cs](_DebugForDailyEvent.cs) | 日常イベントを起動。 |
| 6 | [DialogDebugger.cs](DialogDebugger.cs) | 既存の起動対象を変更。 |
| 7 | [data/A_day1_chat01.json](data/A_day1_chat01.json) | 時間・日付更新を含む確認用データ。会話文の原著は本人と断定しない。 |
| 8 | [data/TestJson.json](data/TestJson.json) | 時間・日付更新を含む確認用データ。会話文の原著は本人と断定しない。 |

## 担当範囲について

- 自動テストとして実装・成功した実績ではありません。今回の資料作成でUnityを実行したものでもありません。
- data内のJSONは既存の会話文を含む確認用データです。TestJsonの長いtext値48件は当時の既存データと一致し、シナリオの執筆実績には含めません。

JSONの部分担当には、指定のコメントで担当範囲を表示しています。閲覧用であり、JSONの構文としてそのまま利用するためのファイルではありません。会話文の執筆者と、Git上の追加・最終変更者は区別しています。

根拠コミット: [`16bf8ac8`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/16bf8ac8)、[`601cf585`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/601cf585)、[`7c70ced3`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/7c70ced3)、[`99097d29`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/99097d29)、[`b0d27e47`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/b0d27e47)、[`e68af052`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/e68af052)、[`ead419f7`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/ead419f7)。

[履歴と判定について](../履歴と判定.md) ／ [入口へ戻る](../../README.md)
