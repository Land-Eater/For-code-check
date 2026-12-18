# タイトルボタン・設定画面とポーズの接続

タイトルの開始・オプション・終了操作、設定パネル開閉とポーズの基本接続を担当しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: ボタンクリック／入力 → 設定パネル開閉 → ChangePauseStatusCommand → PauseModel → PauseManagerで時間・入力状態へ反映

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [TitleController.cs](<TitleController.cs>) | 最初に読む。Start・OnStartButtonClicked・OnOptionButtonClickedで操作先を確認。 |
| 2 | [SettingsMenu.cs](<SettingsMenu.cs>) | TogglePanel・OpenPanel・ClosePanel・ReturnToTitleで開閉と遷移を確認。 |
| 3 | [ChangePauseStatusCommand.cs](<ChangePauseStatusCommand.cs>) | OnExecuteでポーズ状態をModelへ渡す。 |
| 4 | [PauseModel.cs](<PauseModel.cs>) | SetIsPausedとIsPausedで基本の公開口を確認。集約処理の多くは他作者。 |
| 5 | [PauseManager.cs](<PauseManager.cs>) | OnEnable・UpdatePauseで状態購読と時間への反映を確認。本人の残存行は少ない。 |

## 実装のポイント

- タイトルから設定画面を開き、開始時には既存のシーン遷移Commandを使います。
- 設定画面の基礎と開閉、タイトルへ戻る操作を現在の共同編集コードで確認できます。

## コードの見どころ

[SettingsMenu.cs](<SettingsMenu.cs>) の元ファイル139〜143行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
public void ReturnToTitle()
{
    ClosePanel();
    GameArchitecture.Interface.SendCommand(new LoadSceneCommand("TitleScene"));
}
```

## 担当範囲と共同編集

タイトルの初期接続と設定パネル開閉・ポーズの基本構成が担当範囲です。現在の音量保存・スライダー同期・多理由ポーズ・復帰処理との調整には他作者の実装が含まれます。Continueボタンはログ出力のみで、セーブ再開機能を実装したとは扱いません。

- `TitleController.cs`: 担当中心、36/69行。
- `SettingsMenu.cs`: 部分担当、59/149行。 コピー検出(-M -C -C)では帰属行が57/149（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
- `ChangePauseStatusCommand.cs`: 担当中心、17/25行。
- `PauseModel.cs`: 部分担当、14/92行。
- `PauseManager.cs`: 部分担当、19/61行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `176645a5`、`23a97a4a`、`8e99713f`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
