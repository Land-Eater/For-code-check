// ============================================================
// 機能: ミントの行動と攻撃アニメーション
// このファイルの役割: 既存の行動基底クラスにAnimationへのアクセスを追加。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Behaviours/Actions/ActionBase.cs
// 帰属行: 2 / 36（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

namespace Actor
{
    public abstract class ActionBase : IActorAction
    {
        protected IActionContext Context { get; private set; }
        protected IReadOnlyModel Model => Context.ReadOnlyModel;
        protected ActorSensorHub Sensor => Context.Sensor;
        protected ActorSensorZone[]  SensorZones => Context.SensorZones;
        protected IntentBuffer Intents => Context.Intents;
//------ Land-Eater BEGIN (original lines 10-11) ------
        
        protected IActorAnimation Animation => Context.Animation;
//------ Land-Eater END ------

        public void Initialize(IActionContext context)
        {
            Context = context;

            OnInitialize();
        }

        protected virtual void OnInitialize()
        {
        }
        
        public virtual void Enter()
        {
        }

        public virtual void Tick()
        {
        }

        public virtual void Exit()
        {
        }
    }
}