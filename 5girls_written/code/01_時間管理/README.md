# ゲーム内の時間管理

時・分を保持するModelを作成し、時刻の初期化・進行・表示を接続しました。

処理の流れ: Controllerから操作 → Modelの時・分を更新 → 表示文字列を更新 → Viewへ通知

## 読む順番

| 順番 | コード | 注目する箇所 |
| --- | --- | --- |
| 1 | [GameTimeModel.cs](GameTimeModel.cs) | 最初に読む。InitializeTime、MinuteToHour、ToStringFormat。 |
| 2 | [GameTimeController.cs](GameTimeController.cs) | 時間操作をModelへ渡す公開メソッド。 |
| 3 | [GameTimeView.cs](GameTimeView.cs) | OnEnable、OnTimeChangedで時刻の購読・表示を確認。 |

## 実装のポイント

- QFrameworkのBindablePropertyで時・分・表示用の時刻を保持します。
- 分から時への繰り上げとHH:mm形式への整形をModelへまとめています。
- Controllerは操作をModelに委譲し、Viewが変更を購読します。

## コードの見どころ

[GameTimeModel.cs](GameTimeModel.cs) の元ファイル49〜56行からの抜粋です。先頭の字下げだけを読みやすく調整しました。抜粋する行は本人のGit帰属範囲に含まれます。

```csharp
public void InitializeTime(int hour, int minute)
{
    SetHour(hour);
    SetMinute(minute);
    MinuteToHour();
    ToStringFormat();
}
```

## 担当範囲について

現在のForwardTime(int minutes)の24時間周期への正規化・負数処理は他作者の改修です。本人の初期実装と区別しています。現在のViewにも他作者による日付表示を含みます。

各コード冒頭に役割・担当区分・元パスを記載しています。部分担当は連続する担当行をマーカーで囲んでいます。

根拠コミット: [`e68af052`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/e68af052)、[`17810005`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/17810005)、[`7c70ced3`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/7c70ced3)。

[担当機能の一覧](../../担当機能まとめ.md) ／ [入口へ戻る](../../README.md)
