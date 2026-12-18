# 既存基盤への接続と日付の保存

主要機能から既存基盤への接続に必要だった変更をまとめています。

## 読む順番

| 順番 | コード・データ | 注目する箇所 |
| --- | --- | --- |
| 1 | [EventNode.cs](EventNode.cs) | fireTimeとeventDayの2フィールド追加。 |
| 2 | [GameArchitecture.cs](GameArchitecture.cs) | Model等の登録・接続に関する追加。 |
| 3 | [SaveButtonController.cs](SaveButtonController.cs) | 保存する日付の参照先をCalendarModelへ変更。 |
| 4 | [CalendarEvents.cs](CalendarEvents.cs) | 日付・予定を扱うイベント型の定義。 |

## 担当範囲について

- EventNode全体やゲーム全体のArchitecture、セーブ機能全体を本人実績として扱いません。
- CalendarEventsは型の定義が存在しますが、本編での利用を実行検証したものではありません。

根拠コミット: [`16bf8ac8`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/16bf8ac8)、[`671a3c34`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/671a3c34)、[`7c70ced3`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/7c70ced3)、[`e68af052`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/e68af052)、[`e729d18a`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/e729d18a)。

[履歴と判定について](../履歴と判定.md) ／ [入口へ戻る](../../README.md)
