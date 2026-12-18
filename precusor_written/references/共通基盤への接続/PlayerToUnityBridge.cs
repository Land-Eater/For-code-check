// ============================================================
// 機能: 既存の構成・進行への接続
// このファイルの役割: Awake・OnEnable・OnDisableで操作とUnityを接続。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/Command/PlayerToUnityBridge.cs
// 帰属行: 60 / 60（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が57/60（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;

namespace player
{
    [DisallowMultipleComponent]
    public class PlayerToUnityBridge : MonoBehaviour
    {
        [SerializeField] private PlayerPhysics _playerPhysics;
        [SerializeField] private PlayerView _playerView;
        
        [Header("Sensor関連")]
        [SerializeField] private PlayerFootSensor _playerFootSensor;
        [SerializeField] private PlayerTopSensor _playerTopSensor;
        [SerializeField] private PlayerInputReceiver _playerInputReceiver;
        
        [SerializeField]
        private PlayerDamageReceiver _playerDamageReceiver;
        
        private PlayerController _playerController;

        public void Awake()
        {
            _playerController = new PlayerController();
            _playerPhysics.Initialize();
            _playerFootSensor.Ininitialize();
            _playerController.Initialize(_playerPhysics, _playerFootSensor, Application.isFocused);
            _playerController.SetInputEnabled(isActiveAndEnabled);
            _playerView.Initialize();
            
            if (_playerTopSensor != null) _playerTopSensor.Initialize(_playerController);
            
            // Existing Player/GameSetup prefabs gain respawn support without prefab migration.
            if (!TryGetComponent<PlayerRespawnController>(out _))
                gameObject.AddComponent<PlayerRespawnController>();
            
            if (_playerDamageReceiver != null) _playerDamageReceiver.Initialize(_playerController);
            _playerInputReceiver.Initialize(_playerController);
        }

        private void OnEnable()
        {
            _playerController?.SetInputEnabled(true);
        }

        private void OnDisable()
        {
            _playerController?.SetInputEnabled(false);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            _playerController?.SetApplicationFocus(hasFocus);
        }

        private void OnDestroy()
        {
            _playerController?.Dispose();
        }
    }
}
