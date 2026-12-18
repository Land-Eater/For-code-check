// ============================================================
// 機能: ボスの手との接触・ノックバック
// このファイルの役割: 最初に読む。奥行きによるコライダーの切り替え。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Boss/BossHand/BossHandSensor.cs
// 帰属行: 39 / 54（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using UniRx;
using VContainer;

namespace Boss
{
    public class BossHandSensor : MonoBehaviour
    {
        private IBossHandContactReceiver  _receiver;
        private List<Collider2D> _colliders;

        [SerializeField, Min(0f)]
        private float _zTolerance = 0.01f;
        
        [SerializeField]
        private float _activeZ = 0f;

        [Inject]
        public void InitializeBossHandSensor(IBossHandContactReceiver receiver, List<Collider2D> colliders)
        {
            _receiver = receiver;
            _colliders = colliders;
            
            UpdateColliderState(transform.position.z);
            
            transform
                .ObserveEveryValueChanged(target => target.position.z)
                .Subscribe(UpdateColliderState)
                .AddTo(this);
        }

        public void OnTriggerEntered(BossHandTriggerType triggerType, Collider2D other)
        {
            _receiver.HandleContact(triggerType, other);
        }

        public bool HandleStomp()
        {
            return _receiver.HandleStomp();
        }
        
        private void UpdateColliderState(float currentZ)
        {
            bool shouldEnable =
                Mathf.Abs(currentZ - _activeZ) <= _zTolerance;

            foreach (Collider2D col in _colliders)
            {
                col.enabled = shouldEnable;
            }
        }
    }
}