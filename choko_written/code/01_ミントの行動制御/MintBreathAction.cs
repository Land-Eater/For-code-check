// ============================================================
// 機能: ミントの行動と攻撃アニメーション
// このファイルの役割: 最初に読む。検知・向き変更・攻撃間隔をまとめた行動処理。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Actor/Behaviours/Actions/MintBreathAction.cs
// 帰属行: 164 / 164（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System;
using UniRx;
using UniRx.Triggers;
using UnityEngine;

namespace Actor
{
    [Serializable]
    public class MintBreathAction : ActionBase
    {
        //固定値の初期化
        private const string PLAYER_TAG = "Player";
        private const string ATTACK_STATE_NAME = "Mint_Attack";
        private const string IDLE_STATE = "Mint_Idle";
        private const int ANIMATION_LAYER = 0;

        //プレイヤー
        private GameObject _player;

        private ActorSensorZone SearchPlayerCol => SensorZones[2];
        private bool _isFindingPlayer;
        private bool _isAnimationPlayed;

        private float PlayerX => _player.transform.position.x;

        private readonly CompositeDisposable _disposables = new();

        private int flag = 0;

        private bool isNextTickPlayAnimation;
        
        [SerializeField, Min(0f)]
        private float _attackInterval = 1.5f;

        private float _restTimer;

        public override void Enter()
        {
            Debug.Log("[MintBreathAction] Enter");
            _player = GameObject.FindWithTag(PLAYER_TAG);

            _isFindingPlayer = false;
            _isAnimationPlayed = false;

            if (_player == null) return;
            
            SearchPlayerCol.enabled = true;
            
            
            
            

            Collider2D searchCollider =
                SearchPlayerCol.GetComponent<Collider2D>();

            if (searchCollider != null)
            {
                _isFindingPlayer =
                    searchCollider.OverlapPoint(_player.transform.position);
            }

            _disposables.Clear();
            
            

            SearchPlayerCol.OnTriggerEnter2DAsObservable()
                .Where(col => col.CompareTag(PLAYER_TAG))
                .Subscribe(_ => _isFindingPlayer = true)
                .AddTo(_disposables);

            SearchPlayerCol.OnTriggerExit2DAsObservable()
                .Where(col => col.CompareTag(PLAYER_TAG))
                .Subscribe(_ => _isFindingPlayer = false)
                .AddTo(_disposables);
            
            
            
            Animation?.Play(IDLE_STATE, 0);
            
            
            
            _isAnimationPlayed = false;
            _restTimer = 0f;

            isNextTickPlayAnimation = false;
        }

        public override void Tick()
        {
            if (_player == null) return;
            if (Animation == null) return;
            if (Model.IsStunned) return;

            // プレイヤーが範囲外なら静止状態へ戻す
            if (!_isFindingPlayer)
            {
                if (_isAnimationPlayed)
                {
                    Animation.Play(IDLE_STATE, ANIMATION_LAYER);
                }

                _isAnimationPlayed = false;
                _restTimer = 0f;
                return;
            }

            Vector2 currentPos = Model.Rb.position;

            ActorFacing facing =
                PlayerX > currentPos.x
                    ? ActorFacing.Right
                    : ActorFacing.Left;

            Intents.RequestSetFacing(facing);

            // 攻撃アニメーション再生中
            if (_isAnimationPlayed)
            {
                if (!Animation.IsPlaying(
                        ATTACK_STATE_NAME,
                        ANIMATION_LAYER))
                {
                    return;
                }

                float normalizedTime =
                    Animation.GetNormalizedTime(ANIMATION_LAYER);

                if (normalizedTime >= 1f)
                {
                    Animation.Play(IDLE_STATE, ANIMATION_LAYER);

                    _isAnimationPlayed = false;
                    _restTimer = _attackInterval;
                }

                return;
            }

            // 休止中
            if (_restTimer > 0f)
            {
                _restTimer -= Time.fixedDeltaTime;
                return;
            }

            // 休止が終わったら再び攻撃
            Animation.Play(ATTACK_STATE_NAME, ANIMATION_LAYER);
            _isAnimationPlayed = true;
        }
        
        public override void Exit()
        {
            _disposables.Clear();

            _isFindingPlayer = false;
            _isAnimationPlayed = false;
            _restTimer = 0f;
            _player = null;

            Animation?.Play(IDLE_STATE, ANIMATION_LAYER);
        }
    }
}