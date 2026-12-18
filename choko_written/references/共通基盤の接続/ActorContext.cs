// ============================================================
// 機能: 既存のActor基盤への接続
// このファイルの役割: アニメーションとTransformの参照追加。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Core/ActorContext.cs
// 帰属行: 6 / 65（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Actor
{
    public sealed class ActorContext : IModelContext, IDriverContext, IIntentBufferContext, IMotorContext, IViewContext, IActionContext, IStepContext, ICapabilityContext, IModuleContext
    {

        // スポナー
        public ActorSpawner Spawner { get; set; }
        public Vector3 SpawnOrigin { get; set; }

        // ルート
        public ActorRoot Root { get; set; }
        public Transform RootTransform => Root.transform;

        // 個別設定
        public ActorProfile Profile { get; set; }
        public ActorBehaviour Behaviour { get; set; }

        // Unity 参照
        public Rigidbody2D Rb { get; set; }
        public ActorLifecycle Lifecycle { get; set; }
        public TerrainDetector TerrainDetector { get; set; }
        public Collider2D TerrainCollider { get; set; }
        public ActorSensorZone[] SensorZones { get; set; }
        public Animator Animator { get; set; }

        public ActorController Controller { get; set; }

        public ActorModel Model { get; set; }
        public IReadOnlyModel ReadOnlyModel => Model;

        public ActorSensorHub Sensor { get; set; }

        public IntentBuffer Intents { get; set; }
        IExternalSpawnerIntent IStepContext.ExternalSpawnerIntent => ExternalSpawnerIntent;

        public MotorIntent MotorIntent { get; set; }
        public LifecycleIntent LifecycleIntent { get; set; }
        public ModelIntent ModelIntent { get; set; }
        public ViewIntent ViewIntent { get; set; }
        public ExternalSpawnerIntent ExternalSpawnerIntent { get; set; }


        public IReadOnlyMotorIntent ReadOnlyMotorIntent => MotorIntent;
        public IReadOnlyLifecycleIntent ReadOnlyLifecycleIntent => LifecycleIntent;
        public IReadOnlyModelIntent ReadOnlyModelIntent => ModelIntent;
        public IReadOnlyViewIntent ReadOnlyViewIntent => ViewIntent;

        public IActorDriver Driver { get; set; }
        public IActorMotor Motor { get; set; }

        public List<IActorView> Views { get; set; }
        public List<IActorModule> Modules { get; set; }
        public StompableModule StompableModule { get; set; }
        public List<IActorCapabilityDefinition> CapabilityDefinitions { get; set; }
//------ Land-Eater BEGIN (original lines 58-63) ------
        
        //このアクター自身のTransform
        public Transform Transform { get; set; }
        
        //
        public IActorAnimation Animation { get; set; }
//------ Land-Eater END ------
    }
}