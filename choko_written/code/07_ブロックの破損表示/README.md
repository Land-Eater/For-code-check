# HPに応じたブロックの表示変更

ブロックのHPが指定値に達したとき、見た目を一部非表示にする処理を実装しました。

処理の流れ: 現在HPを確認 → 設定値と一致 → 対象オブジェクトを非表示

## 読む順番

| 順番 | コード | 注目する箇所 |
|---|---|---|
| 1 | [BreakableBlockView.cs](<BreakableBlockView.cs>) | HP条件による表示変更。 |

## 実装のポイント

- 既存のHPの仕組みを参照し、破損段階の表示だけをViewに実装しています。
- 対象がすでに非表示かどうかを確認してから切り替えます。

## コードの見どころ

[BreakableBlockView.cs](<BreakableBlockView.cs>) の元ファイル12行目からの抜粋です。読みやすさのため先頭の字下げだけ調整しています。文脈として他の人の変更を含む場合があり、担当区分は同名のコードの冒頭・マーカーで確認できます。

```csharp
public override void Apply()
{
    if (Model.Hp == _changeHp)
    {
        //ここに、あれをあれする
        if (_firstBreakBlock.activeInHierarchy)
        {
            _firstBreakBlock.SetActive(false);
            //Instantiate(_breakParticle, transform.position, Quaternion.identity);
        }
    }
}
```

## 担当範囲について

破損表示の切り替えが対象です。パーティクル生成はコメントアウトされているため、完成済み機能として数えていません。

根拠コミット: `8617ea1e`。

[入口へ戻る](../../README.md)
