# 会話JSONからの時刻指定

会話データのsetTime指定から時間モデルを操作できるよう、データと実行処理を接続しました。

処理の流れ: 会話JSONのsetTime → DialogueData → Runner → Ports → 時刻Modelの初期化

## 読む順番

| 順番 | コード | 注目する箇所 |
| --- | --- | --- |
| 1 | [DialogueData.cs](DialogueData.cs) | 最初に読む。setTimeと時間進行用のデータ項目。 |
| 2 | [ConversationPorts.cs](ConversationPorts.cs) | SetTimeという通知口の追加。 |
| 3 | [ConversationRunner.cs](ConversationRunner.cs) | 会話セクションからSetTimeを通知する3行。 |
| 4 | [ConversationSystem.cs](ConversationSystem.cs) | SetTimeを解析してModelのInitializeTimeへ渡す。 |

## 実装のポイント

- 会話セクションに時間に関する指定を追加しました。
- PortsのActionを通して、会話進行側と時刻を操作する側を接続しています。
- 日付更新後の時刻初期化や、イベントリストの再構築への接続も修正しました。

## コードの見どころ

[ConversationRunner.cs](ConversationRunner.cs) の元ファイル99〜101行からの抜粋です。先頭の字下げだけを読みやすく調整しました。抜粋する行は本人のGit帰属範囲に含まれます。

```csharp
if (sec.setTime != null)
    ports.SetTime?.Invoke(sec.setTime);
```

## 担当範囲について

PortsやFacadeを用いる会話基盤全体は他作者の実装です。本人担当はsetTime等の追加と接続です。入力形式はHH:mmを前提とし、一般的な不正入力の検証まで完成した実績として扱っていません。

各コード冒頭に役割・担当区分・元パスを記載しています。部分担当は連続する担当行をマーカーで囲んでいます。

根拠コミット: [`17810005`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/17810005)、[`601cf585`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/601cf585)、[`7c70ced3`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/7c70ced3)。

[担当機能の一覧](../../担当機能まとめ.md) ／ [入口へ戻る](../../README.md)
