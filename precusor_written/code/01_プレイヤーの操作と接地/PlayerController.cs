// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: 最初に読む。Initialize・ApplyMovementで入力許可と移動をつなぐ。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 5 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerController.cs
// 帰属行: 136 / 141（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が135/141（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace player
{
    public class PlayerController : IUnRegisterList
    {
        private IPlayerPhysics _playerPhysics;
        private IPlayerFootSensor _playerfootSensor;
        private PlayerModel _playerModel;
        private PauseModel _pauseModel;
        private bool _isFocused;
        private bool _isDisposed;
        private bool _isInputEnabled = true;
        public List<IUnRegister> UnregisterList { get; } = new List<IUnRegister>();
        

        private int _receivedDirection = 0;
        
        

        public void Initialize(IPlayerPhysics playerPhysics,IPlayerFootSensor playerFootSensor, bool isFocused)
        {
            _playerPhysics = playerPhysics;
            _playerfootSensor = playerFootSensor;
            _playerModel = GameArchitecture.Interface.GetModel<PlayerModel>();
            _pauseModel = GameArchitecture.Interface.GetModel<PauseModel>();
            _isFocused = isFocused;
            
            _pauseModel.IsPaused
                .Register(_ => ApplyMovement())
                .AddToUnregisterList(this);
            
            _pauseModel.IsPlayerInputPaused
                .Register(_ => ApplyMovement())
                .AddToUnregisterList(this);
            
            _playerModel.IsLoading
                .Register(_ => ApplyMovement())
                .AddToUnregisterList(this);
            GameArchitecture.Interface
                .RegisterEvent<CollisionGroundEvent>(e => UpdateIsGrounded(e.SendValue))
                .AddToUnregisterList(this);
            
            _playerfootSensor.MainSupportColliderVelocity
                .Register(_ => ApplyExternalVelocity())
                .AddToUnregisterList(this);
            
            ApplyMovement();
        }

        public void SetApplicationFocus(bool isFocused)
        {
            _isFocused = isFocused;
            ApplyMovement();
        }

        public void SetInputEnabled(bool isEnabled)
        {
            _isInputEnabled = isEnabled;
            ApplyMovement();
        }

        private void ApplyExternalVelocity()
        {
            if (_isDisposed) return;
            _playerPhysics.SetExternalVelocity(
                _isInputEnabled ? _playerfootSensor.MainSupportColliderVelocity.Value : Vector2.zero);
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            this.UnRegisterAll();
        }

        public void OnDamageReceived(DamageInfo damageInfo)
        {
            GameArchitecture.Interface.SendCommand(
                new TakePlayerDamageCommand(damageInfo)
            );
        }

        public void OnCeilingHit()
        {
            if (_playerPhysics.IsRising) _playerPhysics.StopRising();
        }

        public void OnMoveInputed(int direction)
        {
            // 操作禁止中も入力の変化を記憶し、再開時に現在の希望方向を使う。
            _receivedDirection = direction;
            ApplyMovement();
        }

        private bool CanAcceptPlayerInput => !_isDisposed && _isInputEnabled && _pauseModel.CanPlayerInput &&
            _isFocused && !_playerModel.IsLoading.Value;

        private void ApplyMovement()
        {
            if (_isDisposed) return;
            ApplyExternalVelocity();

            if (CanAcceptPlayerInput && _receivedDirection != 0)
            {
                _playerPhysics.Move(_receivedDirection);
            }
            else
            {
                _playerPhysics.StopHorizontal();
            }
        }

        public void OnJumpHeld()
        {
            if (!CanAcceptPlayerInput) return;

            _playerPhysics.Jump();
        }

        public void OnJumpReleased()
        {
            if (!CanAcceptPlayerInput) return;

            _playerPhysics.VerticalDecelerate();
        }

        private void UpdateIsGrounded(bool value)
        {
            GameArchitecture.Interface.SendCommand(new ChangePlayerIsGroundCommand(value));
        }

        public void SetDirection(int direction)
        {
            OnMoveInputed(direction);
        }

    }
}
