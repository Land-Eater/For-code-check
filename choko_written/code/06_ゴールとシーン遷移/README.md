# ゴールへの接触とクリア後のカカオ移動

ゴール接触時のシーン遷移を作成し、ボスクリア後のカカオ移動も進行へ接続しました。

処理の流れ: プレイヤー接触 → 読み込みフラグを立てる → シーン遷移 ／ ボスクリア → カカオを移動

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [LoadSceneController.cs](<LoadSceneController.cs>) | 最初に読む。プレイヤー接触とシーン読み込み。 |
| 2 | [LoadSceneModel.cs](<LoadSceneModel.cs>) | 読み込み状態の管理。 |
| 3 | [LoadSceneRoot.cs](<LoadSceneRoot.cs>) | Model・View・Controllerの初期化。 |
| 4 | [LoadSceneView.cs](<LoadSceneView.cs>) | 表示側へのModelの受け渡し。 |
| 5 | [SceneName.cs](<SceneName.cs>) | 遷移先名の定義。 |
| 6 | [GoalCacaoBreakPresenter.cs](<GoalCacaoBreakPresenter.cs>) | 末尾のMoveGoalCacaoが担当した移動処理。 |
| 7 | [FlowStateMachine.cs](<FlowStateMachine.cs>) | クリア後にカカオを移動する呼び出しへの追加対応。 |
| 8 | [BossLifetimeScope.cs](<BossLifetimeScope.cs>) | カカオ参照のDI登録への追加対応。 |

## 実装のポイント

- 接触を検出し、読み込み済みフラグで遷移の重複実行を防ぎます。
- DOTweenのDOMoveとEase.OutQuadで、カカオを設定した位置へ移動させます。
- ボス進行への参照追加とVContainerへの登録を行いました。

## コードの見どころ

[GoalCacaoBreakPresenter.cs](<GoalCacaoBreakPresenter.cs>) の元ファイル102行目からの抜粋です。読みやすさのため先頭の字下げだけ調整しています。文脈として他の人の変更を含む場合があり、担当区分は同名のコードの冒頭・マーカーで確認できます。

```csharp
public void MoveGoalCacao()
{
    transform.DOMove(_endPotiion, _moveInterval).SetEase(Ease.OutQuad);
}
```

## 担当範囲について

シーン遷移の基礎と、カカオの移動・接続が担当範囲です。カカオ破壊・報酬生成や現在のGameFlow全体を本人の実装として扱っていません。

根拠コミット: `4ec3497e`、`3d652465`。

[入口へ戻る](../../README.md)
