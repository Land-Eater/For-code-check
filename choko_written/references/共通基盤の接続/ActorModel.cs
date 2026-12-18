// ============================================================
// 機能: 既存のActor基盤への接続
// このファイルの役割: Transform参照の受け渡し。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Core/ActorModel.cs
// 帰属行: 2 / 77（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

// アクターが保持する情報

using UnityEngine;

namespace Actor
{
    public class ActorModel : IReadOnlyModel
    {
        // 初期化
        public void Initialize(IModelContext context)
        {
            _rootTransform = context.RootTransform;
            Profile = context.Profile;
            Rb = context.Rb;
            Hp = context.Profile.MaxHp;
            Facing = context.Profile.InitialFacing;
            Lifetime = 0;
            SpawnOrigin = context.SpawnOrigin;
            CurrentStompPhaseIndex = 0;
            IsStunned = false;
            IsGrounded = false;
            IsTouchingWall = false;
            IsTouchingCeiling = false;
            HasGroundAhead = false;
            SleepingByCoated = false;
            SleepingByDistance = false;
        }
        private Transform _rootTransform;

        public Vector3 RootPos => _rootTransform.position;
        public ActorProfile Profile { get; private set; } // Profile情報
        public Rigidbody2D Rb { get; private set; }
        
        public ActorState CurrentState { get; private set; } // 現在のステート(StateMachineを使っているなら)
        public ActorFacing Facing { get; set; } // 向いている方向
        public float Angle { get; set; } //向いてる角度(ｘ軸を０として -90<Angle<90 をとる)
        public float Lifetime { get; private set; } // 生きた時間
        public float StateElapsedTime { get; private set; } // そのステートにいる時間
        public int Hp { get; set; } // HP
        public Vector3 SpawnOrigin { get; private set; } // スポーンした場所
        
        public int CurrentStompPhaseIndex { get; set; } // 踏んだときの phase インデックス
        public bool IsStunned { get; set; } // スタンしているか否か
        
        public bool IsGrounded { get; set; } // 接地しているか否か
        public bool IsTouchingWall { get; set; }    // 壁に接触しているか否か
        public bool IsTouchingCeiling { get; set; } // 天井に接触しているか否か
        public bool HasGroundAhead  { get; set; }   // 進む先に地面があるか否か

        public bool SleepingByCoated { get; set; } // coating 保持による休眠中かどうか
        public bool SleepingByDistance { get; set; } // 距離よる休眠中かどうか

//------ Land-Eater BEGIN (original lines 53-54) ------
        public Animator Animator {get; set; }

//------ Land-Eater END ------
        // 毎 tick 呼ばれて生きた時間とステートにいた時間を更新する
        public void Tick()
        {
            Lifetime += Time.fixedDeltaTime;
            StateElapsedTime += Time.fixedDeltaTime;
        }

        // 新しい状態に移行した際に呼ばれる。
        public void EnterState(ActorState nextState)
        {
            CurrentState = nextState;
            StateElapsedTime = 0f;
        }
        
        // 現在の stomp phase を返す。
        public ActorStompPhaseDefinition CurrentPhase()
        {
            if (Profile == null || Profile.StompPhases == null || Profile.StompPhases.Count == 0) return null;
            int index = Mathf.Clamp(CurrentStompPhaseIndex, 0, Profile.StompPhases.Count - 1);
            return Profile.StompPhases[index];
        }
    }
}