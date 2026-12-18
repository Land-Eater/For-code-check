// ============================================================
// 機能: スポナーの生成内容切り替え・削除
// このファイルの役割: 削除要求の状態を扱う補助API。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Runtime/ActorLifecycle.cs
// 帰属行: 15 / 84（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

// Actor の終了処理をまとめて扱うクラス。
// Die, Coated, coating hold の開始と解放をここで管理する。

using UnityEngine;

namespace Actor
{
    public class ActorLifecycle : MonoBehaviour
    {
        private ActorRoot Root { get; set; } // 自分自身の ActorRoot
        private ActorSpawner Spawner { get; set; } // 終了通知を返す相手の spawner
        private bool _ended; // すでに終了済みかどうか
        private bool _heldByCoating; // player の coating として保持中かどうか
        
//------ Land-Eater BEGIN (original lines 15-16) ------
        private bool _isDespawnRequested; //外部からデスポーン要求をされているか
        
//------ Land-Eater END ------
        public bool HasEnded => _ended;
        public bool IsHeldByCoating => _heldByCoating;
//------ Land-Eater BEGIN (original lines 19-19) ------
        public bool IsDespawnRequested => _isDespawnRequested;
//------ Land-Eater END ------
        
        // lifecycle が操作する対象の root を設定する。
        public void Initialize(ActorRoot root,  ActorSpawner spawner)
        {
            Root = root;
            Spawner = spawner;
        }

        // 通常の撃破として actor を終了させる。
        public void Die()
        {
            if (_ended) return;

            End(ActorEndReason.Died);
        }

        // デスポーンとして actor を終了させる。
        public void Despawn()
        {
            if (_ended) return;

            End(ActorEndReason.Despawn);
        }

        // player の coating として保持されている間の休眠状態に入る。
        public void EnterCoatedHold()
        {
            if (_ended || _heldByCoating) return;

            _heldByCoating = true;
            Root.SetSleepByCoating(true);
        }

        // coating 保持が解除されたので、休眠状態を終えて消滅へ進む。
        public void ReleaseCoatedHold()
        {
            if (_ended || !_heldByCoating) return;

            _heldByCoating = false;
            End(ActorEndReason.Coated);
        }

        // 終了理由を spawner に通知して、自分自身を消滅させる処理。
        private void End(ActorEndReason reason)
        {
            _ended = true;
            
            if (Spawner != null) Spawner.NotifyDespawned(Root, reason);

            Destroy(Root.gameObject);
        }
//------ Land-Eater BEGIN (original lines 71-82) ------

        public void RequestDespawn()
        {
            _isDespawnRequested = true;
        }

        public bool isDespawnRequested()
        {
            if (!_isDespawnRequested) return false;
            _isDespawnRequested = false;
            return true;
        }
//------ Land-Eater END ------
    }
}
