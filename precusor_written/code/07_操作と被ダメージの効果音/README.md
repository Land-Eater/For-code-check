# 状態が確定した後の効果音通知

コピー・ペースト成功とプレイヤー状態の変化を購読し、既存のSE基盤へ再生要求を送る処理を担当しました。

対象版: 現在の実装。 `b1ad331131833a8978970e7aa115a0215f4e3cb0`。

処理の流れ: 成功・被ダメージ・ジャンプイベント／移動・接地の変更 → イベント購読 → 足音の開始停止・再生Command

## 読む順番

| 順番 | コード | 注目するメソッド・箇所 |
|---|---|---|
| 1 | [PlayerDamageSoundPlayer.cs](<PlayerDamageSoundPlayer.cs>) | 最初に読む。Awake・RefreshFootsteps・PlayFootstepsで再生条件を確認。 |
| 2 | [ClipBoardSoundPlayer.cs](<ClipBoardSoundPlayer.cs>) | OnCopied・OnPastedで成功した操作だけをSEへ通知。 |

## 実装のポイント

- 実行時にリスナーを生成して重複を避け、シーンをまたいで保持します。
- 移動中かつ接地中だけ足音のコルーチンを動かし、購読は破棄時に解除します。

## コードの見どころ

[PlayerDamageSoundPlayer.cs](<PlayerDamageSoundPlayer.cs>) の元ファイル94〜101行です。抜粋のみ先頭の共通字下げを除いています。共同編集を含む文脈であり、本人の行はコード冒頭とマーカーで確認してください。

```csharp
if (_isMoving && _isGrounded)
{
    if (_footstepCoroutine == null)
    {
        _footstepCoroutine = StartCoroutine(PlayFootsteps());
    }

    return;
```

## 担当範囲と共同編集

イベントから音を鳴らす条件と通知の実装です。音素材の制作やSEController・PlaySoundCommand等の再生基盤そのものは対象作者の実装として数えていません。コピー検出ではリスナー共通部分の帰属が変わるため、独自性を断定しません。

- `PlayerDamageSoundPlayer.cs`: 担当中心、132/132行。 コピー検出(-M -C -C)では帰属行が127/132（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
- `ClipBoardSoundPlayer.cs`: 担当中心、66/66行。 コピー検出(-M -C -C)では帰属行が60/66（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。

根拠コミット（現在残る本人行の由来。using削除は差分を使用）: `fd94e833`。ファイル別の完全SHAと元の行範囲は入口のindex.csvに記録しています。

Gitの最終変更者は、設計者・原著者・実際の入力者と一致するとは限りません。

[入口へ戻る](<../../README.md>)
