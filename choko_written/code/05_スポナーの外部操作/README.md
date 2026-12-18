# スポナーの生成内容切り替え・削除

既存のスポナーを拡張し、外部から生成内容を切り替えたり、古い生成物を削除したりできるようにしました。

処理の流れ: 外部から削除要求 → 最も古いActorを選択 → 要求元を確認 → ライフサイクルで消滅

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [ActorSpawner.cs](<ActorSpawner.cs>) | 最初に読む。TryDeleteと末尾のSetSpawnPrefab・SetProfile・SetBehaviour。 |
| 2 | [ActorLifecycle.cs](<ActorLifecycle.cs>) | 削除要求の状態を扱う補助API。 |

## 実装のポイント

- TryDelete()で、生成済みのActorを古い順に1体ずつ削除要求します。
- 生成するPrefab・Profile・Behaviourを外部から切り替えるメソッドを追加しました。
- ActorRoot側にも要求元スポナーを確認する入口を追加しています。

## コードの見どころ

[ActorSpawner.cs](<ActorSpawner.cs>) の元ファイル183行目からの抜粋です。読みやすさのため先頭の字下げだけ調整しています。文脈として他の人の変更を含む場合があり、担当区分は同名のコードの冒頭・マーカーで確認できます。

```csharp
public bool TryDelete()
{
    if (_spawnMode != ActorSpawnMode.ManualCommand) return false;
    if (_instances.Count <= 0) return false;

    _instances[0].RequestDespawnFromSpawner(this);

    return true;
}
```

## 担当範囲について

スポナーの外部操作を追加した範囲です。スポナーやActor管理全体の新規実装ではありません。ActorLifecycleには未使用の補助APIも含まれます。ActorRootの変更は補足資料「共通基盤の接続」にあります。

根拠コミット: `88e7edbf`、`8790da7e`。

[入口へ戻る](../../README.md)
