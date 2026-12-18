// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: OnRightPressed・OnLeftReleasedで左右入力の優先と解除を処理。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerInputReceiver.cs
// 帰属行: 121 / 121（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が119/121（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using UnityEngine.InputSystem;

namespace player
{
    public class PlayerInputReceiver : MonoBehaviour
    {
        [SerializeField] private InputActionReference _moveRight;
        [SerializeField] private InputActionReference _moveLeft;
        [SerializeField] private InputActionReference _jump;
    
        private PlayerController _playerController;
        
        private (int current, int prev) _direction =  (0, 0);
        private const int _leftValue = -1;
        private const int _rightValue = 1;
        private const int _stopValue = 0;

        public void Initialize(PlayerController playerController)
        {
            _playerController = playerController;
        }

        public void OnEnable()
        {
            _moveRight.action.performed += OnRightPressed;
            _moveLeft.action.performed += OnLeftPressed;
            _jump.action.performed += OnJumpPressed;
            
            _moveRight.action.canceled += OnRightReleased;
            _moveLeft.action.canceled += OnLeftReleased;
            _jump.action.canceled += OnJumpReleased;
            
            _moveRight.action.Enable();
            _moveLeft.action.Enable();
            _jump.action.Enable();
        }

        public void OnDisable()
        {
            _moveRight.action.performed -= OnRightPressed;
            _moveLeft.action.performed -= OnLeftPressed;
            _jump.action.performed -= OnJumpPressed;
            
            _moveRight.action.canceled -= OnRightReleased;
            _moveLeft.action.canceled -= OnLeftReleased;
            _jump.action.canceled -= OnJumpReleased;
            
            _direction = (_stopValue, _stopValue);
            _playerController?.SetDirection(_stopValue);
            
            _moveRight.action.Disable();
            _moveLeft.action.Disable();
            _jump.action.Disable();
        }
        
        private void OnRightPressed(InputAction.CallbackContext ctx)
        {
            _direction.prev = _direction.current;
            _direction.current = _rightValue;
            _playerController.SetDirection(_direction.current);
        }

        private void OnRightReleased(InputAction.CallbackContext ctx)
        {
            if (_direction.current != _rightValue)
            {
                _direction.prev = _stopValue;
            }
            else if(_direction.prev == _leftValue)
            {
                _direction.current = _direction.prev;
            }
            else
            {
                _direction.current = _stopValue;
                _direction.prev = _stopValue;
            }
            
            _playerController.SetDirection(_direction.current);
        }

        private void OnLeftPressed(InputAction.CallbackContext ctx)
        {
            _direction.prev = _direction.current;
            _direction.current = _leftValue;
            
            _playerController.SetDirection(_direction.current);
        }

        private void OnLeftReleased(InputAction.CallbackContext ctx)
        {
            if (_direction.current != _leftValue)
            {
                _direction.prev = _stopValue;
            }
            else if(_direction.prev == _rightValue)
            {
                _direction.current = _direction.prev;
            }
            else
            {
                _direction.current = _stopValue;
                _direction.prev = _stopValue;
            }
            
            _playerController.SetDirection(_direction.current);
        }

        private void OnJumpPressed(InputAction.CallbackContext ctx)
        {
            _playerController.OnJumpHeld();
        }

        private void OnJumpReleased(InputAction.CallbackContext ctx)
        {
            _playerController.OnJumpReleased();
        }
    }
}

