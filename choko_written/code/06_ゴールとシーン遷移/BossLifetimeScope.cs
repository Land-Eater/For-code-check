// ============================================================
// 機能: ゴールへの接触とクリア後のカカオ移動
// このファイルの役割: カカオ参照のDI登録への追加対応。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Boss/BossLifetimeScope.cs
// 帰属行: 7 / 102（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using Boss.Climb;
using MessagePipe;
using UnityEngine;
using VContainer;
using VContainer.Unity;
//------ Land-Eater BEGIN (original lines 6-6) ------
using Goal;
//------ Land-Eater END ------

namespace Boss
{
    public class BossLifetimeScope : LifetimeScope
    {
        [SerializeField] private StartSensor _startSensor;
        [SerializeField] private BossViewRoot _viewRoot;
        [SerializeField] private BossHandView _handView;
        [SerializeField] private BossBodyView _bodyView;
        [SerializeField] private BossBackgroundView _backgroundView;
        [SerializeField] private BossCameraController _cameraController;
        [SerializeField] private BossParticleView _particleView;
        
        
        
        [Header("Climb 用の設定")]
        [SerializeField] private ClimbFloorRegistryInitData _climbFloorRegistryInitData;

//------ Land-Eater BEGIN (original lines 25-27) ------
        [Header("ゴール用のカカオ")]
        [SerializeField] private GoalCacaoBreakPresenter _goalCacao;

//------ Land-Eater END ------
        private void Reset()
        {
            _startSensor = FindAnyObjectByType<StartSensor>();
            _viewRoot = FindAnyObjectByType<BossViewRoot>();
            _handView = FindAnyObjectByType<BossHandView>();
            _bodyView = FindAnyObjectByType<BossBodyView>();
            _backgroundView = FindAnyObjectByType<BossBackgroundView>();
            _cameraController = FindAnyObjectByType<BossCameraController>();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            if (_startSensor == null)
            {
                throw new MissingReferenceException(
                    "BossLifetimeScope の StartSensor が未設定です。");
            }
            
            // ここから各種アタックState
            // ボスStateのサンプルです。登録方法はこれをマネしてね。
            builder.Register<SampleAttackState>(Lifetime.Singleton).As<IBossState>();

            builder.Register<EnemySpawnAttackState>(Lifetime.Singleton).As<IBossState>();
            builder.Register<PunchAttackState>(Lifetime.Singleton).As<IBossState>();
            builder.Register<CrapAttackState>(Lifetime.Singleton).As<IBossState>();

            // アタックState以外
            builder.Register<IdleState>(Lifetime.Singleton).As<IBossState>();
            builder.Register<StartState>(Lifetime.Singleton).As<IBossState>();
            builder.Register<DamageState>(Lifetime.Singleton).As<IBossState>();
            builder.Register<DeadState>(Lifetime.Singleton).As<IBossState>();
            builder.Register<AttackIntervalState>(Lifetime.Singleton)
                .As<IBossState>()
                .WithParameter("attackInterval", 2.0f);
            builder.Register<Interval1State>(Lifetime.Singleton).As<IBossState>();
            builder.Register<ClimbState>(Lifetime.Singleton).As<IBossState>();
            
            // アタックセレクター
            builder.Register<BossAttackSelector>(Lifetime.Singleton);

            // 2種のステートマシン
            builder.RegisterEntryPoint<BossStateMachine>().AsSelf();
            builder.RegisterEntryPoint<FlowStateMachine>().AsSelf();

            // MVC
            builder.Register<BossModel>(Lifetime.Singleton).As<IBossModel>();
            builder.RegisterEntryPoint<BossController>().AsSelf();
            builder.RegisterComponent(_viewRoot);
            builder.RegisterComponent(_handView);
            builder.RegisterComponent(_bodyView);
            builder.RegisterComponent(_backgroundView);
            builder.RegisterComponent(_particleView);
            
            
            // スタートセンサー
            builder.RegisterComponent(_startSensor);
            
            // カメラコントローラー
            builder.RegisterInstance<IBossCameraController>(_cameraController);
            
            
            // ClimbFloor 関係
            builder.Register<ClimbFloorRegistry>(Lifetime.Singleton);
            builder.RegisterInstance(_climbFloorRegistryInitData).As<IClimbFloorRegistryInitData>();

            // MessagePipe 登録
            builder.RegisterMessagePipe();

            builder.RegisterComponent(transform);
//------ Land-Eater BEGIN (original lines 97-99) ------
            
            //ゴールカカオ 登録
            builder.RegisterComponent<GoalCacaoBreakPresenter>(_goalCacao);
//------ Land-Eater END ------
        }
    }
}
