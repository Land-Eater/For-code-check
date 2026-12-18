// ============================================================
// 機能: 既存のActor基盤への接続
// このファイルの役割: アニメーション参照の接続と削除要求の入口。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Core/ActorRoot.cs
// 帰属行: 24 / 245（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

// Actor を構成する参照をまとめ、Controller を初期化し、Manager に登録するクラス。
// MonoBehaviour と純粋な C#クラスの橋渡し役でもある。

using System.Collections.Generic;
using System.Linq;
using Manager;
using UnityEngine;

namespace Actor
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(ActorLifecycle))]
    public class ActorRoot : MonoBehaviour
    {
        [Header("アクター基本情報")]
        [SerializeField, Tooltip("この actor の能力値や設定")] private ActorProfile _profile;     // この actor の能力値や設定
        [SerializeField, Tooltip("この actor の行動パターン")] private ActorBehaviour _behaviour; // この actor の行動パターン
        [Header("コンポーネント参照")]
        [SerializeField, Tooltip("Top, Body, Bottom のセンサーを設定")] private ActorSensorZone[] _sensorZones;
        [SerializeField, Tooltip("地形判定に使う本体 collider")] private Collider2D _terrainCollider;

        [SerializeField] private bool _enableTopSensorZone = true;
        [SerializeField] private bool _enableBodySensorZone = true;
        [SerializeField] private bool _enableBottomSensorZone = true;

        [Header("View 選択・設定")]
        [SerializeReference, SubclassSelector, Tooltip("音や演出など見た目を担当するビュー。MVC の V だよ。")]
        private List<IActorView> _views = new();

        [Header("Module 選択・設定")]
        [SerializeReference, SubclassSelector]
        private List<IActorModule> _modules = new();

        [Header("Capability 選択・設定")]
        [SerializeReference, SubclassSelector]
        private List<IActorCapabilityDefinition> _capabilityDefinitions = new();

        [Header("TerrainDetector 設定")]
        [SerializeReference, SubclassSelector]
        private TerrainDetector _terrainDetector;

        private Rigidbody2D _rb;
        private ActorLifecycle _lifecycle;
        private ActorSpawner _spawner; // この actor を生成した spawner
        private ExternalSpawnerIntent _externalSpawnerIntent;

        private bool _initialized;     // runtime 初期化が終わったかどうか
        
        private ActorContext _context;
        
        // Unity 側の参照を自動取得する。
        // inspector 未設定のときだけ GetComponent 系で補完する。
        // あとで変わるかもね。ここは
        private void Awake()
        {
            if (_rb == null)  _rb = GetComponent<Rigidbody2D>();
            if (_lifecycle == null) _lifecycle = GetComponent<ActorLifecycle>();
        }

        // actor が消えるときに、Controller をシャットダウンさせ、 manager からも登録解除する。
        private void OnDestroy()
        {
            _context.Controller?.Shutdown();
            ActorManager.I?.Unregister(_context.Controller);

            if (_context?.Behaviour != null)
            {
                Destroy(_context.Behaviour);
            }
        }

        /// <summary>
        /// シーン直置きの actor が動く用の初期化処理。
        /// </summary>
        private void Start()
        {
            if (!_initialized)
            {
                InitializeRuntime();
            }
        }

        /// <summary>
        /// spawner から作られた際に行う初期化処理。
        /// </summary>
        /// <param name="profile">オーバーライドProfile</param>
        /// <param name="behaviour">オーバーライドBehaviour</param>
        /// <param name="spawner">スポナーの参照</param>
        public void Initialize(ActorProfile profile, ActorBehaviour behaviour, ActorSpawner spawner, ExternalSpawnerIntent externalSpawnerIntent)
        {
            if (_initialized)
            {
                Debug.LogWarning("[ActorRoot] 既に初期化は済んでいるが2度もする必要はないだろ？");
                return;
            }

            if (profile   != null) _profile   = profile;
            if (behaviour != null) _behaviour = behaviour;
            if (spawner   != null) _spawner   = spawner;
            if (externalSpawnerIntent != null) _externalSpawnerIntent = externalSpawnerIntent;

            InitializeRuntime();
        }
        
        // actor の runtime を組み立てる本体。
        // model, driver, motor, modules, controller を順番に作る。
        private void InitializeRuntime()
        {
            if (_initialized) return;

            _context = new ActorContext();
            _context.Root = this;
            _context.Profile = _profile;
            _context.Behaviour = _behaviour;
            _context.Rb = _rb;
            _context.Lifecycle = _lifecycle;
            _context.TerrainDetector = _terrainDetector;
            _context.TerrainCollider = _terrainCollider;
            _context.SensorZones = _sensorZones;
            _context.Views = _views;
            _context.Modules = _modules;
            _context.CapabilityDefinitions = _capabilityDefinitions;
//------ Land-Eater BEGIN (original lines 123-123) ------
            _context.Animator = GetComponentInChildren<Animator>();//nullになる可能性あり
//------ Land-Eater END ------

            _context.Spawner = _spawner;
            _context.SpawnOrigin = transform.position;

            _context.ExternalSpawnerIntent = _externalSpawnerIntent;
//------ Land-Eater BEGIN (original lines 129-130) ------
            
            _context.Transform = transform;
//------ Land-Eater END ------

            ConfigureCollisionObjects();

            var installer = new ActorInstaller();
            installer.Install(_context);

            _initialized = true;

            ActorManager.I.Register(_context.Controller);
//------ Land-Eater BEGIN (original lines 140-146) ------
            
            //LandEater追加
            ActorAnimator actorAnimator =
                GetComponentInChildren<ActorAnimator>(true);

            _context.Animation = actorAnimator;

//------ Land-Eater END ------
            /*
//------ Land-Eater BEGIN (original lines 148-153) ------
            Debug.Log(
                $"[ActorRoot] Actor={name}, " +
                $"ActorAnimator={actorAnimator?.gameObject.name}, " +
                $"ActorAnimatorID={actorAnimator?.GetInstanceID()}",
                this
            );
//------ Land-Eater END ------
            */
        }

        // coating を理由に sleep させる。
        public void SetSleepByCoating(bool active)
            => SetSleepReason(ActorSleepReason.Coated, active);
        
        // sleep の理由を切り替える共通入口。
        public void SetSleepReason(ActorSleepReason reason, bool active)
        {
            if (_context?.Model == null) return;

            if (reason == ActorSleepReason.Coated)
            {
                _context.Model.SleepingByCoated = active;
            }
            else if (reason == ActorSleepReason.Distance)
            {
                _context.Model.SleepingByDistance = active;
            }

            ApplySleep();
        }

        // 現在の sleep 状態を Rigidbody2D, collider, renderer に反映する。
        // 動きを止めるだけでなく、当たり判定と見た目もまとめて切り替える。
        private void ApplySleep()
        {
            if (_context?.Model == null) return;

            bool shouldSleep = _context.Model.SleepingByCoated || _context.Model.SleepingByDistance;
            bool shouldBeActive = !shouldSleep;

            gameObject.SetActive(shouldBeActive);
        }

        // コライダーを持つオブジェクトを設定する。
        private void ConfigureCollisionObjects()
        {
            foreach (var zone in _sensorZones)
            {
                if (zone == null) continue;
                zone.gameObject.SetActive(IsSensorZoneEnabled(zone.ZoneType));
            }
        }

        // どのセンサーが使える設定になっているか確認
        private bool IsSensorZoneEnabled(ActorSensorZoneType zoneType)
        {
            return zoneType switch
            {
                ActorSensorZoneType.Top => _enableTopSensorZone,
                ActorSensorZoneType.Body => _enableBodySensorZone,
                ActorSensorZoneType.Bottom => _enableBottomSensorZone,
                _ => false
            };
        }
//------ Land-Eater BEGIN (original lines 211-218) ------
        
        public void RequestDespawnFromSpawner(ActorSpawner requester)
        {
            if (requester == null) return;
            if (_context?.Spawner != requester) return;

            _context.Lifecycle.Despawn();
        }
//------ Land-Eater END ------

#if UNITY_EDITOR
        private void OnValidate()
        {
            bool usesTerrainCheck = _modules != null && _modules.Any(m => m is TerrainCheckModule);
            if (usesTerrainCheck && _terrainDetector == null)
            {
                Debug.LogWarning("[ActorRoot] TerrainCheckModule が選択されていますが TerrainDetector がついていません。", this);
            }

            if (usesTerrainCheck && _terrainCollider == null)
            {
                Debug.LogWarning("[ActorRoot] TerrainCheckModule が選択されていますが TerrainCollider がついていません。", this);
            }

            bool usesStompedCapability = _capabilityDefinitions != null &&
                                         _capabilityDefinitions.Any(c => c is StompedCapabilityDefinition);
            bool hasStompableModule = _modules != null && _modules.Any(m => m is StompableModule);

            if (usesStompedCapability && !hasStompableModule)
            {
                Debug.LogWarning("[ActorRoot] StompedCapabilityDefinition が選択されていますが StompableModule がついていません。", this);
            }
        }
#endif
    }
}