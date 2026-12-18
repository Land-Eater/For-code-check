# タイトル・設定UIと設定値管理

タイトルと設定画面の基礎を作成し、スライダーやトグルと設定値を連携させました。

処理の流れ: ユーザー操作 → Controllerで処理 → Modelの状態更新 → Viewへ反映

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [TitleUIController.cs](<TitleUIController.cs>) | 最初に読む。入力イベントと設定更新の接続。 |
| 2 | [TitleUIModel.cs](<TitleUIModel.cs>) | 設定パネルの表示状態。 |
| 3 | [TitleUIView.cs](<TitleUIView.cs>) | ボタンとスライダーの参照・表示更新。 |
| 4 | [UserDataModel.cs](<UserDataModel.cs>) | 音量・ミュート状態・アラザン数の共通データ。 |
| 5 | [ToggleSwitch.cs](<ToggleSwitch.cs>) | トグルの状態切り替えと表示アニメーション。 |

## 実装のポイント

- Model・View・Controllerに状態、表示、操作処理を分けています。
- ScriptableObjectとReactivePropertyで設定値を共有し、音量は0〜100に制限します。
- トグルは背景色とハンドル位置を変更し、移動中は連続操作を抑制します。

## コードの見どころ

[ToggleSwitch.cs](<ToggleSwitch.cs>) の元ファイル106行目からの抜粋です。読みやすさのため先頭の字下げだけ調整しています。文脈として他の人の変更を含む場合があり、担当区分は同名のコードの冒頭・マーカーで確認できます。

```csharp
IEnumerator SmoothMove(Vector3 startPos, Vector2 endPos)
{
    _isMove.Value = true;
    float elapsedTime = 0;
    while (elapsedTime < 1)
    {
        _handleRectTransform.anchoredPosition = Vector3.Lerp(startPos, endPos, elapsedTime);
        elapsedTime += Time.deltaTime * _moveSpeed;
        yield return null;
    }
    _handleRectTransform.anchoredPosition = endPos;
    _isMove.Value = false;
}
```

## 担当範囲について

クレジット画面、起動アニメーション、キーボード選択、ミリ秒タイマー設定は担当として含めません。設定の保持・通知を実装したもので、ファイルへの永続保存ではありません。現在のIsMuteは会話表示の抑制に使われています。

根拠コミット: `b3512989`、`1fc323f8`、`bb12bcf7`。

[入口へ戻る](../../README.md)
