# 被ダメージ・無敵時間と死亡時の要求

接触ダメージを受け取り、HPを減らして無敵時間を開始し、HPが尽きた際に復帰要求を送る処理を担当しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: Receiverで接触取得 → ControllerからCommand → Systemでダメージ検証・HP変更 → DamagedEvent → Timerで無敵解除／DeathControllerから復帰要求

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [PlayerDamageSystem.cs](<PlayerDamageSystem.cs>) | 最初に読む。TakeDamage・EndInvincibilityで減算と無敵状態を確認。 |
| 2 | [PlayerDamageReceiver.cs](<PlayerDamageReceiver.cs>) | TryReceiveDamageで接触からControllerへの経路を確認。 |
| 3 | [TakePlayerDamageCommand.cs](<TakePlayerDamageCommand.cs>) | OnExecuteでダメージSystemを呼ぶ。 |
| 4 | [PlayerDamageInvincibilityTimer.cs](<PlayerDamageInvincibilityTimer.cs>) | OnPlayerDamaged・InvincibilityCoroutineで無敵終了まで待つ。 |
| 5 | [PlayerDeathController.cs](<PlayerDeathController.cs>) | OnHpChangedでHPを戻し既存の復帰処理へ要求。 |
| 6 | [SetDamageInvincibleCommand.cs](<SetDamageInvincibleCommand.cs>) | OnExecuteで無敵状態を変更する付属Command。 |
| 7 | [IPlayerDamageSystem.cs](<IPlayerDamageSystem.cs>) | TakeDamage・EndInvincibilityのSystem契約。 |
| 8 | [DamageInfo.cs](<DamageInfo.cs>) | Amountとコンストラクタでダメージ量を運ぶ。 |
| 9 | [IDamageReceiver.cs](<IDamageReceiver.cs>) | ダメージ受信の契約。現在のReceiverの継承関係とは分けて読む。 |
| 10 | [PlayerDamagedEvent.cs](<PlayerDamagedEvent.cs>) | ダメージ成立を通知するイベント。 |

## 実装のポイント

- 無敵中と0以下のダメージを除外し、HPを0未満にしないようにします。
- 成立したダメージをイベントで通知し、無敵時間の計測を分離します。
- 死亡判定はHP変更を購読して、既存の復帰システムへ要求します。

## コードの見どころ

[PlayerDamageSystem.cs](<PlayerDamageSystem.cs>) の元ファイル31〜36行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
int newHP = Math.Max(
    0,
    _playerModel.CurrentHP.Value - damageInfo.Amount
);

GameArchitecture.Interface.SendCommand(new SetCurrentHPCommand(newHP));
```

共有する[PlayerModel](../01_プレイヤーの操作と接地/PlayerModel.cs)と[PlayerController](../01_プレイヤーの操作と接地/PlayerController.cs)は、操作機能側に一度だけ収録しています。

## 担当範囲と共同編集

ダメージ受信の基礎・減算と無敵制御・死亡から復帰要求までが担当範囲です。現在のDamageDealerのヒット判定、Receiverの弾の経路検出対応、SetCurrentHPCommand、復帰先の記録と移動は他作者の実装です。PlayerModelとPlayerControllerは操作機能のフォルダに一度だけ配置しています。

- `PlayerDamageSystem.cs`: 担当中心、52/52行。
- `PlayerDamageReceiver.cs`: 担当中心、83/95行。 コピー検出(-M -C -C)では帰属行が81/95（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `TakePlayerDamageCommand.cs`: 担当中心、22/22行。
- `PlayerDamageInvincibilityTimer.cs`: 担当中心、48/48行。 コピー検出(-M -C -C)では帰属行が37/48（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `PlayerDeathController.cs`: 担当中心、36/36行。 コピー検出(-M -C -C)では帰属行が25/36（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `SetDamageInvincibleCommand.cs`: 担当中心、20/20行。
- `IPlayerDamageSystem.cs`: 担当中心、11/11行。
- `DamageInfo.cs`: 担当中心、12/12行。
- `IDamageReceiver.cs`: 担当中心、7/7行。
- `PlayerDamagedEvent.cs`: 担当中心、6/6行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `1461691d`、`6a630017`、`9d130c71`、`adc38f58`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
