# 会話・分岐データの接続調整

8日目以降の分岐、時刻、日付更新、表情・背景指定を調整したJSONです。

## 読む順番

| 順番 | コード・データ | 注目する箇所 |
| --- | --- | --- |
| 1 | [共通/D08_0900_event_Himari_Date4_SpaceTree.json](共通/D08_0900_event_Himari_Date4_SpaceTree.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 2 | [A1_定刻/D08_1200_event_Ramune_Date4_RoundTwoCancel.json](A1_定刻/D08_1200_event_Ramune_Date4_RoundTwoCancel.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 3 | [A1_定刻/D08_1400_event_Shion_Date4_Job_Early.json](A1_定刻/D08_1400_event_Shion_Date4_Job_Early.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 4 | [A1_定刻/D08_1830_event_Shion_Date4_SleepOver.json](A1_定刻/D08_1830_event_Shion_Date4_SleepOver.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 5 | [A1_定刻/D11_2000_rine_Mashiro_GoodWeather.json](A1_定刻/D11_2000_rine_Mashiro_GoodWeather.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 6 | [A1_定刻/D12_2200_rine_Mashiro_Contact.json](A1_定刻/D12_2200_rine_Mashiro_Contact.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 7 | [A1_定刻/D13_1600_event_Shuka_Date5.json](A1_定刻/D13_1600_event_Shuka_Date5.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 8 | [A1_定刻/WL_Ramune/D08_1400_event_Shion_Date4_Job_Early.json](A1_定刻/WL_Ramune/D08_1400_event_Shion_Date4_Job_Early.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 9 | [A2_遅刻/D08_1200_event_Ramune_Date4_No.json](A2_遅刻/D08_1200_event_Ramune_Date4_No.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 10 | [A2_遅刻/D08_1400_event_Shion_Date4_Job_Early.json](A2_遅刻/D08_1400_event_Shion_Date4_Job_Early.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 11 | [A2_遅刻/D08_1830_event_Shion_Date4_SleepOver.json](A2_遅刻/D08_1830_event_Shion_Date4_SleepOver.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 12 | [A2_遅刻/D09_0800_event_Master_CollectNote.json](A2_遅刻/D09_0800_event_Master_CollectNote.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 13 | [A2_遅刻/D09_1030_event_Shuka_Date4_Lab.json](A2_遅刻/D09_1030_event_Shuka_Date4_Lab.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 14 | [A2_遅刻/WL_Shion/D09_0830_event_Shion_Stay.json](A2_遅刻/WL_Shion/D09_0830_event_Shion_Stay.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 15 | [日葵ルート/WL_Himari_D08_1200_event_Ramune_Date4_RoundTwoCancel.json](日葵ルート/WL_Himari_D08_1200_event_Ramune_Date4_RoundTwoCancel.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |
| 16 | [日葵ルート/WL_Himari_D08_1830_event_Shion_Date4_SleepOver.json](日葵ルート/WL_Himari_D08_1830_event_Shion_Date4_SleepOver.json) | ルート別の遷移・時刻・日付更新・演出指定の調整。シナリオ全体の執筆ではない。 |

## 担当範囲について

- nextNodeIdOnEnd、nextTag、setTime、日付更新指定などの接続・演出データの調整が対象です。
- 既存の会話文を含みます。JSONの追加・最終変更者を物語の原著者と見なさず、シナリオ全体の執筆実績には含めません。
- 関連するEventNodeとDialogueCmdの参照修正も履歴で確認していますが、Unity設定資産そのものはこの公開用フォルダに含めていません。

JSONの部分担当には、指定のコメントで担当範囲を表示しています。閲覧用であり、JSONの構文としてそのまま利用するためのファイルではありません。会話文の執筆者と、Git上の追加・最終変更者は区別しています。

根拠コミット: [`3c3d9497`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/3c3d9497)、[`4575285b`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/4575285b)、[`56e7e295`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/56e7e295)、[`d1be79b1`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/d1be79b1)。

[履歴と判定について](../履歴と判定.md) ／ [入口へ戻る](../../README.md)
