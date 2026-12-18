# 過去：直接入力を読む初期プレイヤー制御

基礎操作を完成させた8fff99c4時点の構成です。Updateで直接キー入力を読み、専用Architectureを使っていました。現在の実装ではありません。

対象版: 過去の実装。 `8fff99c442c2848deec812ffa2ff4fa3a4c51f2a`。

処理の流れ: Awakeで初期化 → UpdateでA／D／Spaceを読む → PlayerPhysicsで移動・重力 → PlayerArchitectureのModelを更新

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [PlayerController.cs](<PlayerController.cs>) | 最初に読む。Updateで直接キー入力と左右優先を処理。 |
| 2 | [PlayerPhysics.cs](<PlayerPhysics.cs>) | FixedUpdate・Jump・ApplyGravityで当時の物理処理。 |
| 3 | [PlayerArchitecture.cs](<PlayerArchitecture.cs>) | Initで当時の専用Model登録を確認。 |

## 実装のポイント

- 現在の入力受信とControllerの分離前の構成を確認できます。
- 専用PlayerArchitectureは705d82d0で削除され、共通GameArchitectureへの登録へ置き換わりました。

## コードの見どころ

[PlayerController.cs](<PlayerController.cs>) の元ファイル41〜48行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
if (_direction == 1 && keyboard.dKey.wasReleasedThisFrame)
{
    _direction = keyboard.aKey.isPressed ? -1 : 0;
}
else if (_direction == -1 && keyboard.aKey.wasReleasedThisFrame)
{
    _direction = keyboard.dKey.isPressed ? 1 : 0;
}
```

## 担当範囲と共同編集

初期版の担当コードです。現在のPlayerController・PlayerPhysicsとは同名でも対象版が異なります。ここに示す3ファイルは初期版全体の依存コードをそろえた構成ではなく、単体ではビルドできません。

- `PlayerController.cs`: 担当中心、68/68行。
- `PlayerPhysics.cs`: 担当中心、87/87行。
- `PlayerArchitecture.cs`: 担当中心、14/14行。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `288717b7`、`8fff99c4`、`ff5e117d`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../../README.md>)
