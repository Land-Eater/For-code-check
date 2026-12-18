// ============================================================
// 機能: ミントの行動と攻撃アニメーション
// このファイルの役割: 再生、再生中判定、正規化時間の取得。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Actor/Behaviours/ActorAnimator.cs
// 帰属行: 78 / 78（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;

namespace Actor
{
    [RequireComponent(typeof(Animator))]
    public sealed class ActorAnimator : MonoBehaviour, IActorAnimation
    {
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void Play(string stateName, int layerIndex = 0)
        {
            if (_animator == null)
            {
                Debug.LogError("[ActorAnimator] Animatorがnullです。", this);
                return;
            }

            int stateHash = Animator.StringToHash(stateName);

            Debug.Log(
                $"[ActorAnimator.Play] " +
                $"State={stateName}, " +
                $"Layer={layerIndex}, " +
                $"HasState={_animator.HasState(layerIndex, stateHash)}, " +
                $"Controller={_animator.runtimeAnimatorController?.name}",
                this
            );

            if (!_animator.HasState(layerIndex, stateHash))
            {
                Debug.LogError(
                    $"[ActorAnimator] Stateが見つかりません。State={stateName}",
                    this
                );
                return;
            }

            _animator.Play(stateHash, layerIndex, 0f);
        }

        private static string GetHierarchyPath(Transform target)
        {
            string path = target.name;

            while (target.parent != null)
            {
                target = target.parent;
                path = $"{target.name}/{path}";
            }

            return path;
        }

        public bool IsPlaying(string stateName, int layerIndex = 0)
        {
            if (_animator == null) return false;

            AnimatorStateInfo state =
                _animator.GetCurrentAnimatorStateInfo(layerIndex);

            return state.IsName(stateName);
        }

        public float GetNormalizedTime(int layerIndex = 0)
        {
            if (_animator == null) return 0f;

            return _animator
                .GetCurrentAnimatorStateInfo(layerIndex)
                .normalizedTime;
        }
    }
}