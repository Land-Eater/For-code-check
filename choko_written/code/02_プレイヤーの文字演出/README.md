# 形態と動作に応じた文字演出

プレイヤーの形態ごとに文字を切り替え、移動や落下に合わせて生成する処理を実装しました。

処理の流れ: 形態の変化を検知 → 文字Prefabを切り替え → 動作条件を満たしたら生成 → フェード → 消滅

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [PlayerV2TextView.cs](<PlayerV2TextView.cs>) | 最初に読む。形態によるPrefab選択と、動作による生成判断。 |
| 2 | [FadingAction.cs](<FadingAction.cs>) | 透明度を時間経過で下げる処理。 |
| 3 | [DestroyAction.cs](<DestroyAction.cs>) | Actorの消滅を要求する処理。 |

## 実装のポイント

- 液体・ムース・その他で生成するPrefabを変更します。
- ムースでは落下中、それ以外では移動中にスポナーへ生成を要求します。
- FadingActionで残り時間から透明度を算出し、Intentを通じて表示側へ渡します。DestroyActionで消滅を要求します。

## コードの見どころ

[PlayerV2TextView.cs](<PlayerV2TextView.cs>) の元ファイル25行目からの抜粋です。読みやすさのため先頭の字下げだけ調整しています。文脈として他の人の変更を含む場合があり、担当区分は同名のコードの冒頭・マーカーで確認できます。

```csharp
    switch (Model.CurrentForm)
    {
        case Form.Liquid: //液体の場合
            _playerActorSpawner.SetSpawnPrefab(_meltingUI);
            break;
        case Form.Mousse: //ムースの場合
            _playerActorSpawner.SetSpawnPrefab(_flyingUI);
            break;
        default: //その他
            _playerActorSpawner.SetSpawnPrefab(_walkingUI);
            break;
    }

    _beforeForm = Model.CurrentForm;
}

```

## 担当範囲について

文字の生成判断とフェード・消滅処理が中心です。現在のファイル名はPlayerV2TextView.csですが、内部クラス名はPlayerV2TextSubViewです。履歴には、後に再構成された透明度の表示処理・Intent拡張も残っています。

根拠コミット: `1d33ddcb`、`d6f26261`、`ced30777`、`88e7edbf`。

[入口へ戻る](../../README.md)
