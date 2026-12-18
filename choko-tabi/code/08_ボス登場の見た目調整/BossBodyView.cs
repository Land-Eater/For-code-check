// ============================================================
// 機能: ボス登場時のマテリアル調整
// このファイルの役割: 王冠の参照とマテリアル反映が担当範囲。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Boss/Views/BossBodyView.cs
// 帰属行: 7 / 151（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Boss
{
    public class BossBodyView : MonoBehaviour
    {
        [SerializeField] private Animator _bodyAnimator;

        [Header("アニメーション用")]
        [SerializeField] private string _idleAnimationName;
        [SerializeField] private string _summonAnimationName;
        [SerializeField] private string _punchAnimationName;
        [SerializeField] private string _crapAnimationName;
        [SerializeField] private string _showAnimationName;
        [SerializeField] private string _rageAnimationName;
        [SerializeField] private string _koAnimationName;

        private int _idleAnimationHash;
        private int _summonAnimationHash;
        private int _punchAnimationHash;
        private int _crapAnimationHash;
        private int _showAnimationHash;
        private int _rageAnimationHash;
        private int _koAnimationHash;

        [Header("体の色変え用")]
        [SerializeField] private Renderer[] _heads;
        [SerializeField] private Renderer[] _bodyes;
        [SerializeField] private Renderer[] _hands;
//------ Land-Eater BEGIN (original lines 32-32) ------
        [SerializeField] private Renderer _crown;
//------ Land-Eater END ------
        
        [Header("色変える用のMaterial")]
        [SerializeField] private Material _normalBodyMaterial;
        [SerializeField] private Material _normalFaceMaterial;
        [SerializeField] private Material _normalHandMaterial;
        [SerializeField] private Material _rageBodyMaterial;
        [SerializeField] private Material _rageFaceMaterial;
        [SerializeField] private Material _rageHandMaterial;
//------ Land-Eater BEGIN (original lines 41-43) ------
        [SerializeField] private Material _crownMaterial;
        [SerializeField] private Material _transpectorMaterial;
        
//------ Land-Eater END ------
        

        private void Awake()
        {
            _idleAnimationHash =  Animator.StringToHash(_idleAnimationName);
            _summonAnimationHash = Animator.StringToHash(_summonAnimationName);
            _punchAnimationHash = Animator.StringToHash(_punchAnimationName);
            _crapAnimationHash = Animator.StringToHash(_crapAnimationName);
            _showAnimationHash = Animator.StringToHash(_showAnimationName);
            _rageAnimationHash = Animator.StringToHash(_rageAnimationName);
            _koAnimationHash = Animator.StringToHash(_koAnimationName);
        }

        public void Idle()
        {
            float transitionTime = 0.1f;
            _bodyAnimator.CrossFadeInFixedTime(_idleAnimationHash, transitionTime);
        }

        public async UniTask PlayEnemySpawnAttack(EnemySpawnAttackConfig config, CancellationToken ct)
        {
            float transitionTime = 0.1f;
            _bodyAnimator.CrossFadeInFixedTime(_summonAnimationHash, transitionTime);
        }

        public async UniTask PlayPunchAttack(PunchAttackConfig config, CancellationToken ct)
        {
            float transitionTime = 0.1f;
            _bodyAnimator.CrossFadeInFixedTime(_punchAnimationHash, transitionTime);
        }

        public async UniTask PlayCrapAttack(CrapAttackConfig config, CancellationToken ct)
        {
            float transitionTime = 0.1f;
            _bodyAnimator.CrossFadeInFixedTime(_crapAnimationHash, transitionTime);
        }

        public async UniTask PlayShowAnimation(CancellationToken ct)
        {
            float transitionTime = 0.1f;
            _bodyAnimator.CrossFadeInFixedTime(_showAnimationHash, transitionTime);
        }

        // Damage
        public void PlayDamage()
        {
            float transitionTime = 0.05f;
            _bodyAnimator.CrossFadeInFixedTime(_idleAnimationHash, transitionTime);
        }

        // Rage
        public async UniTask PlayRage(CancellationToken ct)
        {
            float transitionTime = 0.2f;
            _bodyAnimator.CrossFadeInFixedTime(_rageAnimationHash, transitionTime);
            await UniTask.WaitForSeconds(7.458f, cancellationToken: ct); // アニメーションの時間
        }
        
        // KO
        public async UniTask PlayKO(CancellationToken ct)
        {
            float transitionTime = 0.2f;
            _bodyAnimator.CrossFadeInFixedTime(_koAnimationHash, transitionTime);
            await UniTask.WaitForSeconds(10.958f, cancellationToken: ct);
        }

        public void ChangeMaterialToRage()
        {
            foreach (Renderer item in _heads)
            {
                item.material = _rageFaceMaterial;
            }

            foreach (Renderer item in _bodyes)
            {
                item.material = _rageBodyMaterial;
            }

            foreach (Renderer item in _hands)
            {
                item.material = _rageHandMaterial;
            }
//------ Land-Eater BEGIN (original lines 126-126) ------
            _crown.material = _crownMaterial;
//------ Land-Eater END ------
        }
        
        public void ChangeMaterialToNormal()
        {
            foreach (Renderer item in _heads)
            {
                item.material = _normalFaceMaterial;
            }

            foreach (Renderer item in _bodyes)
            {
                item.material = _normalBodyMaterial;
            }

            foreach (Renderer item in _hands)
            {
                item.material = _normalHandMaterial;
            }
//------ Land-Eater BEGIN (original lines 145-146) ------
            
            _crown.material = _crownMaterial;
//------ Land-Eater END ------
        }
        
        
    }
}