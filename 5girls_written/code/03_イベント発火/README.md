# 時刻に応じたイベントの検索と発火

日別に登録したイベントを時刻で検索し、既存のイベント実行コマンドへ渡す仕組みを追加しました。

処理の流れ: 日別のEventNodeを読み込む → 発火時刻を照合 → 該当ノードを実行コマンドへ渡す

## 読む順番

| 順番 | コード | 注目する箇所 |
| --- | --- | --- |
| 1 | [EventNodeRegistryModel.cs](EventNodeRegistryModel.cs) | 最初に読む。InitializeList、Get、Contains。 |
| 2 | [CompareTimeCmd.cs](CompareTimeCmd.cs) | OnExecuteで該当する全イベントを既存コマンドへ渡す。 |

## 実装のポイント

- ResourcesのDay別フォルダからEventNodeを読み込み、日付に応じてリストを初期化します。
- 同じfireTimeを持つノードを列挙し、複数イベントにも対応する照合処理を作成しました。
- EventNodeへの時刻・日付フィールド追加などの接続箇所は補足資料にあります。

## コードの見どころ

[CompareTimeCmd.cs](CompareTimeCmd.cs) の元ファイル18〜31行からの抜粋です。先頭の字下げだけを読みやすく調整しました。抜粋する行は本人のGit帰属範囲に含まれます。

```csharp
{
    var model = this.GetModel<IEventNodeRegistryModel>();
    int count = model.Contains(_eventTime);
    List<EventNode> fireEventNodes = new List<EventNode>();
    //Debug.Log("CompareTimeCmd is Active");
    if (count != 0)
    {
        fireEventNodes = model.Get(_eventTime);
        foreach (var e in fireEventNodes)
        {
            this.SendCommand(new FireEventNodeCommand(e.nodeId));
        }
    }
}
```

## 担当範囲について

EventNode本体、条件判定、実行コマンドの基盤はチームの既存実装です。本人担当は登録・検索・照合と接続です。初期ロード日をDay1へ変更した過去の修正と、現在のDay0開始も区別しています。

各コード冒頭に役割・担当区分・元パスを記載しています。部分担当は連続する担当行をマーカーで囲んでいます。

根拠コミット: [`16bf8ac8`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/16bf8ac8)、[`ead419f7`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/ead419f7)、[`f8234433`](https://github.com/PandD-Aizu/Minge2025Summer_Team4/commit/f8234433)。

[担当機能の一覧](../../担当機能まとめ.md) ／ [入口へ戻る](../../README.md)
