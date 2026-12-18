# ミントの行動と攻撃アニメーション

プレイヤーを検知し、方向を合わせて攻撃と待機を繰り返す敵の行動を実装しました。

処理の流れ: 範囲への出入りを検知 → プレイヤー方向を向く → 攻撃アニメーション → 終了を確認 → 休止して再攻撃

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [MintBreathAction.cs](<MintBreathAction.cs>) | 最初に読む。検知・向き変更・攻撃間隔をまとめた行動処理。 |
| 2 | [ActorAnimator.cs](<ActorAnimator.cs>) | 再生、再生中判定、正規化時間の取得。 |
| 3 | [IActorAnimation.cs](<IActorAnimation.cs>) | 行動側からアニメーションを扱う窓口。 |
| 4 | [ActionBase.cs](<ActionBase.cs>) | 既存の行動基底クラスにAnimationへのアクセスを追加。 |
| 5 | [IActionContext.cs](<IActionContext.cs>) | 既存Contextにアニメーション参照を追加。 |

## 実装のポイント

- UniRxで検知センサーへの出入りを購読し、開始時の重なりも確認します。
- 範囲外では待機へ戻し、気絶中は行動処理を停止します。終了時には購読を解除します。
- AnimatorへのアクセスをIActorAnimationでまとめ、行動処理から再生状態と進行時間を参照できるようにしました。

## コードの見どころ

[MintBreathAction.cs](<MintBreathAction.cs>) の元ファイル107行目からの抜粋です。読みやすさのため先頭の字下げだけ調整しています。文脈として他の人の変更を含む場合があり、担当区分は同名のコードの冒頭・マーカーで確認できます。

```csharp
Vector2 currentPos = Model.Rb.position;

ActorFacing facing =
    PlayerX > currentPos.x
        ? ActorFacing.Right
        : ActorFacing.Left;

Intents.RequestSetFacing(facing);
```

## 担当範囲について

検知・行動・アニメーションの連携が担当範囲です。ブレスの当たり判定やダメージ処理全体を担当したという意味ではありません。

根拠コミット: `b5259ef5`。

[入口へ戻る](../../README.md)
