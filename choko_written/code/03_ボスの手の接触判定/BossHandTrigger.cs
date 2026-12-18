// ============================================================
// 機能: ボスの手との接触・ノックバック
// このファイルの役割: 接触イベントをSensorへ渡す入口。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Boss/BossHand/BossHandTrigger.cs
// 帰属行: 22 / 67（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using Actor;
//------ Land-Eater BEGIN (original lines 2-3) ------
using Enemy;
using UnityEngine;
//------ Land-Eater END ------
using VContainer;
//------ Land-Eater BEGIN (original lines 5-8) ------

namespace Boss
{
    [RequireComponent(typeof(Collider2D))]
//------ Land-Eater END ------
    public sealed class BossHandTrigger : MonoBehaviour, IDamageDealer, ISensorZone, IStompedReceiver
//------ Land-Eater BEGIN (original lines 10-10) ------
    {
//------ Land-Eater END ------
        private const string PlayerTag = "Player";

        [SerializeField] private BossHandTriggerType _handSensorType;
//------ Land-Eater BEGIN (original lines 14-16) ------
        [Header("Damage")]
        [SerializeField, Min(0)]
        private int _damage = 1;
//------ Land-Eater END ------
        
        [Header("Bounce Height")]
        [SerializeField, Min(0)]
        private float _bounceHeight = 1;

        private BossHandSensor _sensor;

//------ Land-Eater BEGIN (original lines 24-24) ------
        public int GetDamage => _damage;
//------ Land-Eater END ------

        ActorSensorZoneType ISensorZone.ZoneType
        {
            get
            {
                switch (_handSensorType)
                {
                    case BossHandTriggerType.Top:
                        return ActorSensorZoneType.Top;
                    case BossHandTriggerType.Knockback:
                    default:
                        return ActorSensorZoneType.Body;
                }
            }
        }

        [Inject]
//------ Land-Eater BEGIN (original lines 42-48) ------
        public void InitializeBossHandTrigger(BossHandSensor sensor)
        {
            _sensor = sensor;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
//------ Land-Eater END ------
            if (!other.CompareTag(PlayerTag)) return;

            if (_handSensorType == BossHandTriggerType.Top) return;
            //Debug.Log($"{other.name} collided");
//------ Land-Eater BEGIN (original lines 53-54) ------
            _sensor.OnTriggerEntered(_handSensorType, other);
        }
//------ Land-Eater END ------

        /// <summary>
        /// 踏むを試みます。
        /// </summary>
        /// <param name="stompJumpHeight">すべき踏みジャンプ高さ</param>
        /// <returns>踏めたか否か</returns>
        public bool TryStomp(out float stompJumpHeight)
        {
            stompJumpHeight = _bounceHeight;
            return _sensor.HandleStomp();
        }
//------ Land-Eater BEGIN (original lines 66-67) ------
    }
}
//------ Land-Eater END ------
