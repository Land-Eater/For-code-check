# カレンダーの初期実装と日付管理

日ごとの予定を保持するModelとControllerを初期実装し、その後の仕様変更と日付管理の整理に対応しました。

処理の流れ: 日ごとの予定を保持 → 全体Modelで日付を管理 → Controllerから画面へ接続

## 読む順番

| 順番 | コード | 注目する箇所 |
| --- | --- | --- |
| 1 | [CalendarDayModel.cs](CalendarDayModel.cs) | 最初に読む。DayTimeTable、SetEvent、ClearEvent。 |
| 2 | [CalendarModel.cs](CalendarModel.cs) | 現在の日付・予定を管理。現在の共同編集箇所を確認。 |
| 3 | [CalendarController.cs](CalendarController.cs) | ModelとViewの接続。本人の初期実装から他作者の更新を含む。 |

## 実装のポイント

- 初期実装では日単位のタイムテーブルをまとめるModelと操作用Controllerを作成しました。
- 時間モデルに重複していた日付管理を整理し、カレンダーの日付を参照するよう変更しました。
- 初期のCalendarWeekModelは、補足資料の過去の実装で確認できます。

## 担当範囲について

現在のCalendarModelとControllerは他作者による再構成を多く含みます。現在のカレンダー全体を本人の単独制作として扱いません。Viewの2行修正や保存先の変更は補足資料に分けています。

各コード冒頭に役割・担当区分・元パスを記載しています。部分担当は連続する担当行をマーカーで囲んでいます。

根拠コミット: [`671a3c34`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/671a3c34)、[`e729d18a`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/e729d18a)、[`7c70ced3`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/7c70ced3)。

[担当機能の一覧](../../担当機能まとめ.md) ／ [入口へ戻る](../../README.md)
