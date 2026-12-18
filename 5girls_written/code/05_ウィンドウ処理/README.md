# ウィンドウの画面内復帰

ドラッグで画面外へ大きく移動したウィンドウを、画面内へ戻す処理を追加しました。

処理の流れ: ポインターを離す → WindowGripの四隅を取得 → 画面外の割合を計算 → 位置補正とアニメーション

## 読む順番

| 順番 | コード | 注目する箇所 |
| --- | --- | --- |
| 1 | [WindowView.cs](WindowView.cs) | 最初に読む。OnPointerUp → ReturnInsideScreen。 |

## 実装のポイント

- WindowGripと画面が重なる面積から、はみ出した割合を求めます。
- 80%以上が画面外にある場合に、画面内へ戻る補正位置を計算します。
- DOTweenのDOMoveとEase.OutQuadで0.25秒の復帰アニメーションを行います。

## コードの見どころ

[WindowView.cs](WindowView.cs) の元ファイル148〜168行からの抜粋です。先頭の字下げだけを読みやすく調整しました。抜粋する行は本人のGit帰属範囲に含まれます。

```csharp
float insideWidth = Mathf.Max(0, insideMaxX - insideMinX);
float insideHeight = Mathf.Max(0, insideMaxY - insideMinY);
float insideArea = insideWidth * insideHeight;

float outsideRatio = 1f - (insideArea / windowArea); 
float threshold = 0.8f; // ★ 80% 画面外なら戻す

// 80% 以上画面外に出ていたら戻す
if (outsideRatio < threshold)
    return;

// --- ここから画面内へ戻す位置の計算 ---
Vector3 pos = rect.position;

if (minX < 0) pos.x += -minX;
if (minY < 0) pos.y += -minY;
if (maxX > screenW) pos.x -= (maxX - screenW);
if (maxY > screenH) pos.y -= (maxY - screenH);

// --- Dotween アニメーションで戻す ---
rect.DOMove(pos, 0.25f).SetEase(Ease.OutQuad);
```

## 担当範囲について

元のドラッグ・最前面化は他作者の実装です。本人担当は主に復帰判定と補正処理です。対応するPrefabのGrip設定も変更していますが、Prefab自体はこのコード集に含めていません。

各コード冒頭に役割・担当区分・元パスを記載しています。部分担当は連続する担当行をマーカーで囲んでいます。

根拠コミット: [`5b97f32d`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/5b97f32d)、[`ea6f8a56`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/ea6f8a56)。

[担当機能の一覧](../../担当機能まとめ.md) ／ [入口へ戻る](../../README.md)
