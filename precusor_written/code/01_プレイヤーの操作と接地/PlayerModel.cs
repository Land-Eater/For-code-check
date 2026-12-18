// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: OnInit・setIsGrounded等で状態値を保持する。HP系機能とも共有。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 27 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerModel.cs
// 帰属行: 61 / 88（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

namespace player
{
    public class PlayerModel : AbstractModel
    {
        //playerの物理的状態
        private BindableProperty<bool> _isMoving = new BindableProperty<bool>(false);
        public IBindableProperty<bool> IsMoving => _isMoving;
        
        private BindableProperty<bool> _isGrounded = new BindableProperty<bool>(false);
        
        public IBindableProperty<bool> IsGrounded => _isGrounded;
        
        private BindableProperty<Facing> _direction = new BindableProperty<Facing>(Facing.Right);
        public IBindableProperty<Facing> Direction => _direction;
        
        //playerの数値的状態
        private BindableProperty<int> _maxHP = new BindableProperty<int>(3);
        public IBindableProperty<int> MaxHP => _maxHP;
        
        private BindableProperty<int> _currentHP = new BindableProperty<int>(3);
        public IBindableProperty<int> CurrentHP => _currentHP;

        //playerのシステム的状態
        private BindableProperty<bool> _isLoading = new BindableProperty<bool>(false);
        public IBindableProperty<bool> IsLoading => _isLoading;
        
        private readonly BindableProperty<PlayerSpawnRecord?> _lastSpawn =
            new BindableProperty<PlayerSpawnRecord?>(null);
        public IBindableProperty<PlayerSpawnRecord?> LastSpawn => _lastSpawn;

        private readonly BindableProperty<bool> _isRespawning = new BindableProperty<bool>(false);
        public IBindableProperty<bool> IsRespawning => _isRespawning;
        
        private BindableProperty<bool> _isDamageInvisible = new BindableProperty<bool>(false);
        public IBindableProperty<bool> IsDamageInvincible  => _isDamageInvisible; 

        public void SetLastSpawn(PlayerSpawnRecord record) => _lastSpawn.Value = record;
        public void SetRespawning(bool value) => _isRespawning.Value = value;
        
        protected override void OnInit()
        {
        }

        public void setIsMoving(bool isMoving)
        {
            _isMoving.Value = isMoving;
        }

        public void setIsGrounded(bool isGrounded)
        {
            _isGrounded.Value = isGrounded;
        }

        public void setDirection(Facing direction)
        {
            _direction.Value = direction;
        }
        
        public void setMaxHP(int maxHP)
        {
            if (maxHP < 0) maxHP = 0;
            _maxHP.Value = maxHP;

            if (_currentHP.Value > _maxHP.Value)
            {
                _currentHP.Value = _maxHP.Value;
            }
        }

        public void setCurrentHP(int currentHP)
        {
            _currentHP.Value = Mathf.Clamp(currentHP, 0, _maxHP.Value);
        }

        public void setIsloading(bool isLoading)
        {
            _isLoading.Value = isLoading;
        }
        
        public void SetDamageInvincible(bool value)
        {
            _isDamageInvisible.Value = value;
        }
    }
}
