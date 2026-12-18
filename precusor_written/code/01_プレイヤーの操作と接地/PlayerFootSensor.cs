// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: TryGetSupportPoint・UpdateMainSupportCollider・UpdateSupportVelocityで足場を判定。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 7 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerFootSensor.cs
// 帰属行: 184 / 191（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace player
{
    public class PlayerFootSensor : MonoBehaviour, IPlayerFootSensor
    {
        private BindableProperty<int> _groundCount =  new BindableProperty<int>(0);

        private readonly Dictionary<Collider2D, Vector2> _grounds = new Dictionary<Collider2D, Vector2>();

        private Collider2D _mainSupportCollider;
        private Vector2 _previousSupportPosition;
        private float _previousSupportSampleTime;
        private bool _hasSupportSample;

        private BindableProperty<Vector2> _mainSupportColliderVelocity = new BindableProperty<Vector2>(Vector2.zero);
        public IBindableProperty<Vector2> MainSupportColliderVelocity => _mainSupportColliderVelocity;

        [SerializeField, Range(0f, 1f)]
        private float _minimumGroundNormalY = 0.5f;

        public void Ininitialize()
        {
            _grounds.Clear();
            _groundCount.Value = 0;
            _mainSupportCollider = null;
            ResetSupportVelocity();
        }

        private void OnDisable()
        {
            Ininitialize();
        }

        private void ResetSupportVelocity()
        {
            _hasSupportSample = false;
            _mainSupportColliderVelocity.Value = Vector2.zero;
        }

        private void UpdateSupportVelocity()
        {
            if (_mainSupportCollider == null || !_mainSupportCollider.isActiveAndEnabled)
            {
                ResetSupportVelocity();
                return;
            }

            Vector2 position = _mainSupportCollider.transform.position;
            float sampleTime = Time.fixedTime;

            if (_hasSupportSample)
            {
                float elapsedTime = sampleTime - _previousSupportSampleTime;
                if (elapsedTime <= 0f) return;
                
                _mainSupportColliderVelocity.Value =
                    (position - _previousSupportPosition) / elapsedTime;
            }

            _previousSupportPosition = position;
            _previousSupportSampleTime = sampleTime;
            _hasSupportSample = true;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!isActiveAndEnabled) return;
            UpdateGroundContact(collision);
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            RemoveGroundContact(collision);

        }

        private void RefreshGroundState(bool wasGrounded)
        {
            SyncGroundCount();
            UpdateMainSupportCollider();

            bool isGrounded = _grounds.Count > 0;
            if (wasGrounded != isGrounded)
            {
                GameArchitecture.Interface.SendEvent(new CollisionGroundEvent(isGrounded));
            }
        }

        private void UpdateMainSupportCollider()
        {
            float min = float.MaxValue;
            Collider2D newMainSupportCollider = null;

            if (_mainSupportCollider != null &&
                _grounds.TryGetValue(_mainSupportCollider, out Vector2 currentPoint))
            {
                min = Mathf.Abs(currentPoint.x - transform.position.x);
                newMainSupportCollider = _mainSupportCollider;
            }

            foreach (var ground in _grounds)
            {
                float distanceX = Mathf.Abs(ground.Value.x - transform.position.x);
                if (distanceX < min)
                {
                    min = distanceX;
                    newMainSupportCollider = ground.Key;
                }
            }
            if (_mainSupportCollider != newMainSupportCollider)
            {
                _mainSupportCollider = newMainSupportCollider;
                // 乗り換え先との位置の差を、足場の移動速度として扱わない。
                ResetSupportVelocity();
                // 新しい足場の最初の位置と時刻だけを記録する。
                UpdateSupportVelocity();
            }
        }

        // A teleport may leave the sensor touching the same floor, so Enter need not fire again.
        private void OnCollisionStay2D(Collision2D collision)
        {
            if (!isActiveAndEnabled) return;
            UpdateGroundContact(collision);

            if (collision.collider == _mainSupportCollider)
            {
                UpdateSupportVelocity();
            }

            if (_grounds.ContainsKey(collision.collider))
                GameArchitecture.Interface.SendCommand(new ChangePlayerIsGroundCommand(true));
        }

        private bool TryGetSupportPoint(Collision2D collision, out Vector2 supportPoint)
        {
            supportPoint = default;
            bool found = false;
            float minDistanceX = float.MaxValue;

            for (int i = 0; i < collision.contactCount; i++)
            {
                ContactPoint2D contact = collision.GetContact(i);

                if (contact.normal.y < _minimumGroundNormalY) continue;

                float distanceX = Mathf.Abs(contact.point.x - transform.position.x);
                if (distanceX < minDistanceX)
                {
                    minDistanceX = distanceX;
                    supportPoint = contact.point;
                    found = true;
                }
            }
            return found;
        }


        private void UpdateGroundContact(Collision2D collision)
        {
            bool wasGrounded = _grounds.Count > 0;

            if (collision.gameObject.CompareTag("Ground") &&
                TryGetSupportPoint(collision, out Vector2 supportPoint))
            {
                _grounds[collision.collider] = supportPoint;
            }
            else
            {
                _grounds.Remove(collision.collider);
            }
            RefreshGroundState(wasGrounded);
        }

        private void RemoveGroundContact(Collision2D collision)
        {
            bool wasGrounded = _grounds.Count > 0;
            _grounds.Remove(collision.collider);
            RefreshGroundState(wasGrounded);
        }


        private void SyncGroundCount()
        {
            _groundCount.Value = _grounds.Count;
        }
    }
}
