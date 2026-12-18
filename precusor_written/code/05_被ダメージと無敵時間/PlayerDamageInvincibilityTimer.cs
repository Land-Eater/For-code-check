// ============================================================
// 機能: 被ダメージ・無敵時間と死亡時の要求
// このファイルの役割: OnPlayerDamaged・InvincibilityCoroutineで無敵終了まで待つ。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerDamageInvincibilityTimer.cs
// 帰属行: 48 / 48（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が37/48（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections;
using QFramework;
using UnityEngine;

namespace player
{
    public sealed class PlayerDamageInvincibilityTimer
        : MonoBehaviour, IController
    {
        [SerializeField]
        private float duration = 1.0f;

        private Coroutine _currentCoroutine;

        private void Awake()
        {
            this.RegisterEvent<PlayerDamagedEvent>(
                OnPlayerDamaged
            ).UnRegisterWhenGameObjectDestroyed(gameObject);
        }

        private void OnPlayerDamaged(PlayerDamagedEvent e)
        {
            if (_currentCoroutine != null)
            {
                StopCoroutine(_currentCoroutine);
            }

            _currentCoroutine =
                StartCoroutine(InvincibilityCoroutine());
        }

        private IEnumerator InvincibilityCoroutine()
        {
            yield return new WaitForSeconds(duration);

            this.GetSystem<IPlayerDamageSystem>()
                .EndInvincibility();

            _currentCoroutine = null;
        }

        public IArchitecture GetArchitecture()
        {
            return GameArchitecture.Interface;
        }
    }
}