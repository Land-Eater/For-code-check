# 既存のActor基盤への接続

機能を既存のActor構成につなぐために追加した変更です。代表機能を読んだ後に参照してください。

処理の流れ: ActorRootで参照を取得 → Contextへ渡す → 行動側で利用

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [ActorRoot.cs](<ActorRoot.cs>) | アニメーション参照の接続と削除要求の入口。 |
| 2 | [ActorContext.cs](<ActorContext.cs>) | アニメーションとTransformの参照追加。 |
| 3 | [ActorModel.cs](<ActorModel.cs>) | Transform参照の受け渡し。 |

## 実装のポイント

- アニメーション参照とTransform参照の受け渡しを追加しました。
- 生成元スポナーからの削除要求を検証する入口を追加しました。

## 担当範囲について

ファイルの大半は他の人の実装です。BEGIN/ENDで囲まれた範囲がGitでLand-Eaterに帰属する行です。

根拠コミット: `b5259ef5`、`8790da7e`。

[入口へ戻る](../../README.md)
