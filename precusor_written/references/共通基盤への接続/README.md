# 既存の構成・進行への接続

Model・Systemの登録、Unityライフサイクルとの接続、既存導入演出への追加条件を集めています。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: GameArchitectureで登録 → Bridgeで構成要素を初期化 → 状態変化から既存の進行・表示へ通知

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [GameArchitecture.cs](<GameArchitecture.cs>) | 最初に読む。InitのModel・System登録を確認。 |
| 2 | [PlayerToUnityBridge.cs](<PlayerToUnityBridge.cs>) | Awake・OnEnable・OnDisableで操作とUnityを接続。 |
| 3 | [TutorialRunner.cs](<TutorialRunner.cs>) | Start・Runでスイッチ変更から既存の演出を開く。 |
| 4 | [StartSceneBlocker.cs](<StartSceneBlocker.cs>) | Start・Disableでスイッチの通知から進行障害物を無効化。 |
| 5 | [StartSceneController.cs](<StartSceneController.cs>) | IsSwitchActivatedで接触直後に進行する追加条件を確認。 |
| 6 | [CopyableObjectData.cs](<CopyableObjectData.cs>) | Prefab参照の初期構成。追加の回数・状態項目は他作者。 |

## 実装のポイント

- 主要機能を動かすための接続コードとして参照してください。
- StartSceneControllerでは接触時点で進行する条件を追加しています。

## 担当範囲と共同編集

登録・初期化と小さな進行接続を補足として収録しています。GameArchitectureの他Model登録、導入演出全体、CopyableObjectDataの回数等の追加項目は他作者の実装を含みます。

- `GameArchitecture.cs`: 部分担当、11/27行。
- `PlayerToUnityBridge.cs`: 担当中心、60/60行。 コピー検出(-M -C -C)では帰属行が57/60（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `TutorialRunner.cs`: 担当中心、33/33行。
- `StartSceneBlocker.cs`: 担当中心、26/26行。 コピー検出(-M -C -C)では帰属行が24/26（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `StartSceneController.cs`: 部分担当、17/304行。 コピー検出(-M -C -C)では帰属行が20/304（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
- `CopyableObjectData.cs`: 部分担当、8/23行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `1461691d`、`48e09dcc`、`8e99713f`、`1ae540a0`、`34f87aa0`、`c94846ba`、`cc64f7a7`、`048522b1`、`20704d53`、`ea21ecc1`、`23a97a4a`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
