// ============================================================
// 機能: ミントの行動と攻撃アニメーション
// このファイルの役割: 既存Contextにアニメーション参照を追加。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Behaviours/Actions/IActionContext.cs
// 帰属行: 2 / 12（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

namespace Actor
{
    public interface IActionContext
    {
        public IReadOnlyModel ReadOnlyModel { get; }
        public ActorSensorHub Sensor { get; }
        public ActorSensorZone[] SensorZones { get; }
        public IntentBuffer Intents { get; }
//------ Land-Eater BEGIN (original lines 9-10) ------
        
        IActorAnimation Animation { get; }
//------ Land-Eater END ------
    }
}