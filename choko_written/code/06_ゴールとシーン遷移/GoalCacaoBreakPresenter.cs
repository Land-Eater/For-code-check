// ============================================================
// 機能: ゴールへの接触とクリア後のカカオ移動
// このファイルの役割: 末尾のMoveGoalCacaoが担当した移動処理。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Goal/GoalCacaoBreakPresenter.cs
// 帰属行: 10 / 107（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;
//------ Land-Eater BEGIN (original lines 2-2) ------
using DG.Tweening;
//------ Land-Eater END ------

namespace Goal
{
    public sealed class GoalCacaoBreakPresenter : MonoBehaviour
    {
        [Header("カカオTopの設定")]
        [SerializeField, Tooltip("GoalCacaoのTop")] private Transform _top;
        [SerializeField, Tooltip("GoalCacaoのTop")] private Rigidbody2D _topRb;
        [SerializeField, Tooltip("発射スピードX")] private float _launchSpeedX = 1f;
        [SerializeField, Tooltip("発射スピードY")] private float _launchSpeedY = 10f;
        [SerializeField, Tooltip("回転速度")] private float _angularVelocity = 90f;
        [SerializeField] private bool _detachTopOnBreak = true;

        [Header("Reward Burst")]
        [SerializeField] private Transform _rewardBurstOrigin;
        [SerializeField] private GoalRewardCacao[] _rewardPrefabs;
        [SerializeField] private int _rewardCount = 24;
        [SerializeField] private float _spawnRadius = 0.2f;
        [SerializeField] private Vector2 _rewardSpeedXRange = new Vector2(-3.5f, 3.5f);
        [SerializeField] private Vector2 _rewardSpeedYRange = new Vector2(4.5f, 8.5f);
        [SerializeField] private Vector2 _rewardAngularVelocityRange = new Vector2(-720f, 720f);
//------ Land-Eater BEGIN (original lines 24-27) ------
        
        [Header("CacaoMove Paramaters")]
        [SerializeField] private Vector3 _endPotiion = Vector3.zero;
        [SerializeField] private float _moveInterval = 3f;
//------ Land-Eater END ------

        private bool _broken;

        private void Awake()
        {
            if (_topRb == null) return;

            _topRb.simulated = false;
            _topRb.linearVelocity = Vector2.zero;
            _topRb.angularVelocity = 0f;
        }

        public void Break(Transform playerTransform)
        {
            if (_broken) return;
            _broken = true;

            BreakTop(playerTransform);
            BurstRewards(playerTransform);
        }

        private void BreakTop(Transform playerTransform)
        {
            if (_top == null || _topRb == null) return;

            if (_detachTopOnBreak)
            {
                _top.SetParent(null, true);
            }

            float direction = 1f;
            if (playerTransform != null)
            {
                direction = playerTransform.position.x <= _top.position.x ? 1f : -1f;
            }

            _topRb.simulated = true;
            _topRb.linearVelocity = new Vector2(direction * _launchSpeedX, _launchSpeedY);
            _topRb.angularVelocity = -direction * _angularVelocity;
        }

        private void BurstRewards(Transform playerTransform)
        {
            if (_rewardBurstOrigin == null) return;
            if (_rewardPrefabs == null || _rewardPrefabs.Length == 0) return;
            if (_rewardCount <= 0) return;

            // プレイヤーの方向による飛ぶ方向の調節
            float horizontalBias = 0f;
            if (playerTransform != null)
            {
                horizontalBias = playerTransform.position.x <= _rewardBurstOrigin.position.x ? 0.75f : -0.75f;
            }

            // リワードプレハブを生成し、速度・角度を決め放出
            for (int i = 0; i < _rewardCount; i++)
            {
                GoalRewardCacao prefab = _rewardPrefabs[Random.Range(0, _rewardPrefabs.Length)];
                if (prefab == null) continue;

                Vector2 offset = Random.insideUnitCircle * _spawnRadius;
                Vector3 spawnPosition = _rewardBurstOrigin.position + new Vector3(offset.x, offset.y, 0f);
                Quaternion rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 360f));

                GoalRewardCacao instance = Instantiate(prefab, spawnPosition, rotation);

                float velocityX = Random.Range(_rewardSpeedXRange.x, _rewardSpeedXRange.y) + horizontalBias;
                float velocityY = Random.Range(_rewardSpeedYRange.x, _rewardSpeedYRange.y);
                float angularVelocity = Random.Range(_rewardAngularVelocityRange.x, _rewardAngularVelocityRange.y);

                instance.Launch(new Vector2(velocityX, velocityY), angularVelocity);
            }
        }
//------ Land-Eater BEGIN (original lines 101-105) ------

        public void MoveGoalCacao()
        {
            transform.DOMove(_endPotiion, _moveInterval).SetEase(Ease.OutQuad);
        }
//------ Land-Eater END ------
    }
}