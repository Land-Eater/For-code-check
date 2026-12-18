// ============================================================
// 機能: 過去：直接入力を読む初期プレイヤー制御
// このファイルの役割: 最初に読む。Updateで直接キー入力と左右優先を処理。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerController.cs
// 帰属行: 68 / 68（空行・コメント含む）
// 対象版: 過去の実装 8fff99c442c2848deec812ffa2ff4fa3a4c51f2a
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;
using UnityEngine.InputSystem;


namespace player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerPhysics playerPhysics;
        [SerializeField] private PlayerFootSensor playerFootSensor;
        [SerializeField] private PlayerView playerView;

        
        private int _direction;

        public void Awake()
        {
            var playerModel = PlayerArchitecture.Interface.GetModel<PlayerModel>();
            playerPhysics.Initialize();
            playerFootSensor.Ininitialize();
            playerView.Initialize();
            
        }


        private void Update()
        {
            var keyboard = Keyboard.current;

            if (keyboard.aKey.wasPressedThisFrame)
            {
                _direction = -1;
            }

            if (keyboard.dKey.wasPressedThisFrame)
            {
                _direction = 1;
            }

            if (_direction == 1 && keyboard.dKey.wasReleasedThisFrame)
            {
                _direction = keyboard.aKey.isPressed ? -1 : 0;
            }
            else if (_direction == -1 && keyboard.aKey.wasReleasedThisFrame)
            {
                _direction = keyboard.dKey.isPressed ? 1 : 0;
            }
            
            if (_direction != 0)
            {
                playerPhysics.Move(_direction);
            }
            else
            {
                playerPhysics.StopHorizontal();
            }



            // ジャンプ
            if (Keyboard.current.spaceKey.isPressed)
            {
                playerPhysics.Jump();
            }
        }
    }
}