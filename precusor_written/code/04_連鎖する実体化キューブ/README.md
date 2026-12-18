# 隣接キューブの実体化・解除

キューブの切り替えを隣接キューブへ伝播させる探索処理を担当しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: OnMouseDown → 連鎖の有無を選択 → visitedで訪問確認 → 自分を切り替え → 四方向の隣接キューブへ再帰

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [MaterializingCubeController.cs](<MaterializingCubeController.cs>) | 最初に読む。ChangeConnectedCubes・FindNeighborsで探索と反転を確認。 |

## 実装のポイント

- HashSetで処理済みのキューブを管理し、同じキューブを繰り返し反転しないようにします。
- 四方向のOverlapBoxで近傍を列挙し、状態変更と表示反映を呼び出します。

## コードの見どころ

[MaterializingCubeController.cs](<MaterializingCubeController.cs>) の元ファイル53〜60行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
if (!visited.Add(this))
{
    return;
}

// 自分自身を切り替える
ChangeToggleState();

```

状態保持と表示の文脈は、補足の[MaterializingCubeModel](../../references/微小な変更/MaterializingCubeModel.cs)と[MaterializingCubeView](../../references/微小な変更/MaterializingCubeView.cs)を参照してください。

## 担当範囲と共同編集

隣接探索と連鎖切り替えが中心です。既存のModel・Viewによる実体化と表示を利用しています。Modelのコンストラクタ変更2行とViewの空行1行は補足へ分けています。

- `MaterializingCubeController.cs`: 担当中心、78/100行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `0da092a3`、`30ac5537`、`3b6118ef`、`c50632ea`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
