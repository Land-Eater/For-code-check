# クリック・踏圧スイッチとシャッター

クリック型と踏圧型のスイッチを実装し、状態変化をシャッターの移動へ接続しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: クリック／接触 → CommandからModel更新 → IsOnの購読 → 単一またはAND／OR集約 → シャッター移動

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [FootSwitchController.cs](<FootSwitchController.cs>) | 最初に読む。OnTriggerEnter2D・RemoveActivatorで接触集合を管理。 |
| 2 | [FootSwitchModel.cs](<FootSwitchModel.cs>) | SetIsOnで踏圧状態を変更。 |
| 3 | [ChangeFootSwitchStateCommand.cs](<ChangeFootSwitchStateCommand.cs>) | OnExecuteで踏圧Modelへ状態を渡す。 |
| 4 | [SwitchActivator.cs](<SwitchActivator.cs>) | OnDisableで踏圧対象の消失を通知。 |
| 5 | [FootSwitchRoot.cs](<FootSwitchRoot.cs>) | AwakeでModel・Controller・Viewを組み立てる。 |
| 6 | [FootSwitchView.cs](<FootSwitchView.cs>) | initialize・ChangeViewで状態を表示へ反映。 |
| 7 | [NormalSwitchController.cs](<NormalSwitchController.cs>) | IPointerClickHandler.OnPointerClickで左クリックを受け取る。 |
| 8 | [NormalSwitchModel.cs](<NormalSwitchModel.cs>) | SwitchOn・SwitchOffでクリック型の状態を保持。 |
| 9 | [ChangeSwitchStatusCommand.cs](<ChangeSwitchStatusCommand.cs>) | OnExecuteでクリック型の状態を反転。 |
| 10 | [NormalSwitchRoot.cs](<NormalSwitchRoot.cs>) | Awakeでクリック型の構成要素を初期化。 |
| 11 | [NormalSwitchView.cs](<NormalSwitchView.cs>) | Initialize・ChangeViewで状態に対応する表示へ変更。 |
| 12 | [ISwitch.cs](<ISwitch.cs>) | IsOnを公開する共通契約。 |
| 13 | [SwitchReference.cs](<SwitchReference.cs>) | ValueでシリアライズしたComponentをISwitchとして参照。 |
| 14 | [ShutterInitializer.cs](<ShutterInitializer.cs>) | Startで単一スイッチとシャッターを接続。 |
| 15 | [ShutterView.cs](<ShutterView.cs>) | Initialize・ChangeViewで開閉位置とTweenを更新。 |
| 16 | [MultiSwitchShutterInitializer.cs](<MultiSwitchShutterInitializer.cs>) | Start・BoolCheckでAND／ORを集約。 |
| 17 | [MultiSwitchShutterView.cs](<MultiSwitchShutterView.cs>) | Initialize・ChangeViewで集約状態に応じて移動。 |

## 実装のポイント

- 踏圧型はActivatorごとにCollider集合を持ち、複数Colliderでの二重反転を防ぎます。
- 無効化イベントとOnDisableで購読と接触情報を片付けます。
- ISwitchで入力源をそろえ、複数スイッチではAND／ORを選んで集約します。

## コードの見どころ

[FootSwitchController.cs](<FootSwitchController.cs>) の元ファイル30〜35行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
if (!_contacts.TryGetValue(activator, out var colliders))
{
    colliders = new HashSet<Collider2D>();
    _contacts.Add(activator, colliders);
    activator.Deactivated += OnActivatorDeactivated;
}
```

## 担当範囲と共同編集

スイッチのModel・Controller・Viewとシャッターの連携が担当範囲です。配線表示のIConnectableWire基盤、音声再生基盤、および表示・効果音の一部変更は他作者の実装を利用しています。小さなRootや契約型はこの機能の組み立てに必要な付属コードです。

- `FootSwitchController.cs`: 担当中心、128/132行。
- `FootSwitchModel.cs`: 担当中心、17/17行。
- `ChangeFootSwitchStateCommand.cs`: 担当中心、18/18行。
- `SwitchActivator.cs`: 担当中心、12/12行。
- `FootSwitchRoot.cs`: 担当中心、19/19行。
- `FootSwitchView.cs`: 担当中心、23/29行。
- `NormalSwitchController.cs`: 担当中心、32/36行。 コピー検出(-M -C -C)では帰属行が28/36（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `NormalSwitchModel.cs`: 担当中心、25/25行。
- `ChangeSwitchStatusCommand.cs`: 担当中心、24/24行。
- `NormalSwitchRoot.cs`: 担当中心、20/20行。
- `NormalSwitchView.cs`: 担当中心、22/32行。
- `ISwitch.cs`: 担当中心、8/8行。
- `SwitchReference.cs`: 担当中心、13/13行。
- `ShutterInitializer.cs`: 担当中心、25/25行。
- `ShutterView.cs`: 担当中心、29/49行。
- `MultiSwitchShutterInitializer.cs`: 担当中心、53/57行。 コピー検出(-M -C -C)では帰属行が51/57（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `MultiSwitchShutterView.cs`: 担当中心、42/47行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `35f457a3`、`5bcee394`、`9e67991b`、`eaf871b4`、`fd94e833`、`d43be649`、`572d8b96`、`68fde6aa`、`44ebb317`、`46cabafa`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
