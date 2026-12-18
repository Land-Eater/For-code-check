# プレイヤーの操作・接地と移動速度

左右入力・ジャンプを受け取り、接地状態と足場の移動速度を使ってプレイヤーを動かす処理を担当しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: 入力イベント → PlayerControllerで操作可否を判定 → PlayerPhysicsで速度を更新 → 接地センサーから状態・足場速度を通知

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [PlayerController.cs](<PlayerController.cs>) | 最初に読む。Initialize・ApplyMovementで入力許可と移動をつなぐ。 |
| 2 | [PlayerInputReceiver.cs](<PlayerInputReceiver.cs>) | OnRightPressed・OnLeftReleasedで左右入力の優先と解除を処理。 |
| 3 | [PlayerPhysics.cs](<PlayerPhysics.cs>) | FixedUpdate・ApplyGravity・ClampFallSpeedで独自速度と重力を反映。 |
| 4 | [PlayerFootSensor.cs](<PlayerFootSensor.cs>) | TryGetSupportPoint・UpdateMainSupportCollider・UpdateSupportVelocityで足場を判定。 |
| 5 | [PlayerTopSensor.cs](<PlayerTopSensor.cs>) | isCeilingCollision・OnCollisionEnter2Dで頭上衝突を判定。 |
| 6 | [PlayerModel.cs](<PlayerModel.cs>) | OnInit・setIsGrounded等で状態値を保持する。HP系機能とも共有。 |
| 7 | [IPlayerPhysics.cs](<IPlayerPhysics.cs>) | Move・Jump・SetExternalVelocityの物理操作契約。 |
| 8 | [IPlayerFootSensor.cs](<IPlayerFootSensor.cs>) | 接地センサーから足場速度を受け取る契約。 |
| 9 | [CollisionGroundEvent.cs](<CollisionGroundEvent.cs>) | 接地状態の変化を運ぶイベント。 |
| 10 | [PlayerEnum.cs](<PlayerEnum.cs>) | Facing等の向き・状態に関する列挙。 |
| 11 | [ChangePlayerFacingCommand.cs](<ChangePlayerFacingCommand.cs>) | OnExecuteで向きの変更をModelへ反映。 |
| 12 | [ChangePlayerIsGroundCommand.cs](<ChangePlayerIsGroundCommand.cs>) | OnExecuteで接地状態をModelへ反映。 |
| 13 | [ChangePlayerIsMovingCommand.cs](<ChangePlayerIsMovingCommand.cs>) | OnExecuteで移動状態をModelへ反映。 |
| 14 | [ChangePlayerIsloadingCommand.cs](<ChangePlayerIsloadingCommand.cs>) | OnExecuteで読込中の状態をModelへ反映。 |

## 実装のポイント

- 左右同時押しでは直前の方向を保持し、キーを離した際の方向を決めます。
- 接触法線から足場を判定し、主な支持面の位置差と経過時間から外部速度を求めます。
- ポーズ・読込中・フォーカス喪失時の停止を、状態変化の購読から反映します。

## コードの見どころ

[PlayerFootSensor.cs](<PlayerFootSensor.cs>) の元ファイル56〜60行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
float elapsedTime = sampleTime - _previousSupportSampleTime;
if (elapsedTime <= 0f) return;

_mainSupportColliderVelocity.Value =
    (position - _previousSupportPosition) / elapsedTime;
```

[起動時の組み立て：PlayerToUnityBridge](../../references/共通基盤への接続/PlayerToUnityBridge.cs)

## 担当範囲と共同編集

基本の操作・物理・接地処理が担当範囲です。PlayerPhysicsのジャンプ台対応やリスポーン時の一部初期化、PlayerModelの追加状態には他作者の変更が含まれます。現在のリスポーン制御全体を本人の実装とするものではありません。起動時の組み立ては補足のPlayerToUnityBridgeを参照してください。

- `PlayerController.cs`: 担当中心、136/141行。 コピー検出(-M -C -C)では帰属行が135/141（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `PlayerInputReceiver.cs`: 担当中心、121/121行。 コピー検出(-M -C -C)では帰属行が119/121（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `PlayerPhysics.cs`: 担当中心、151/198行。
- `PlayerFootSensor.cs`: 担当中心、184/191行。
- `PlayerTopSensor.cs`: 担当中心、44/44行。
- `PlayerModel.cs`: 担当中心、61/88行。
- `IPlayerPhysics.cs`: 担当中心、11/11行。
- `IPlayerFootSensor.cs`: 担当中心、10/10行。
- `CollisionGroundEvent.cs`: 担当中心、10/10行。
- `PlayerEnum.cs`: 担当中心、17/17行。
- `ChangePlayerFacingCommand.cs`: 担当中心、17/18行。
- `ChangePlayerIsGroundCommand.cs`: 担当中心、17/18行。
- `ChangePlayerIsMovingCommand.cs`: 担当中心、18/19行。
- `ChangePlayerIsloadingCommand.cs`: 担当中心、22/22行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `1461691d`、`1ae540a0`、`288717b7`、`34f87aa0`、`583a0146`、`9d130c71`、`c94846ba`、`cc64f7a7`、`d1114a12`、`e2a427cf`、`ff5e117d`、`2a91a8d9`、`4bd5b139`、`74f885de`、`7a75834a`、`8984ac5c`、`8fff99c4`、`d045babd`、`fd94e833`、`0f208f9d`、`7a2dda41`、`3e76eb81`、`3f392fe4`、`6a630017`、`7f421139`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
