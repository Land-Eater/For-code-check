# ボスの手との接触・ノックバック

手との接触を種類別に処理し、奥行きに応じた判定切り替えとノックバックを実装しました。

処理の流れ: Triggerで接触検出 → Sensorで仲介 → Interactionで接触の種類に応じた反応

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [BossHandSensor.cs](<BossHandSensor.cs>) | 最初に読む。奥行きによるコライダーの切り替え。 |
| 2 | [BossHandInteraction.cs](<BossHandInteraction.cs>) | 接触の振り分けとノックバック。HP減算部分は共同編集。 |
| 3 | [BossHandTrigger.cs](<BossHandTrigger.cs>) | 接触イベントをSensorへ渡す入口。 |
| 4 | [BossHandTriggerType.cs](<BossHandTriggerType.cs>) | 接触部位の分類。 |

## 実装のポイント

- 手から接触対象へ向かうベクトルを正規化し、Rigidbody2Dへ力を加えます。
- 手のZ座標を監視し、設定した奥行き付近にあるときだけコライダーを有効にします。
- 検知、判定の管理、具体的な反応を別クラスに分けています。

## コードの見どころ

[BossHandSensor.cs](<BossHandSensor.cs>) の元ファイル43行目からの抜粋です。読みやすさのため先頭の字下げだけ調整しています。文脈として他の人の変更を含む場合があり、担当区分は同名のコードの冒頭・マーカーで確認できます。

```csharp
private void UpdateColliderState(float currentZ)
{
    bool shouldEnable =
        Mathf.Abs(currentZ - _activeZ) <= _zTolerance;

    foreach (Collider2D col in _colliders)
    {
        col.enabled = shouldEnable;
    }
}
```

## 担当範囲について

共同編集された機能です。現在の落下判定とボスHPの直接減算は他の人の変更を含みます。当初の踏みつけ反応・ダメージ状態への遷移要求は本人の履歴で確認できます。

根拠コミット: `afc373ce`。

[入口へ戻る](../../README.md)
