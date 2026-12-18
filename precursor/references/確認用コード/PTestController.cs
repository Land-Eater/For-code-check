// ============================================================
// 機能: 動作確認用コードと未完成のCommand
// このファイルの役割: 最初に読む。Updateで状態ログとHP変更キーを確認。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PTestController.cs
// 帰属行: 40 / 40（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;
using UnityEngine.InputSystem;

namespace player
{


    public class PTestController : MonoBehaviour
    {
        PlayerModel _model;
        
        void Start()
        {
            _model = GameArchitecture.Interface.GetModel<PlayerModel>();
        }

        // Update is called once per frame
        void Update()
        {
            if (Keyboard.current.pKey.wasPressedThisFrame)
            {
                
                Debug.Log($"isMoving: {_model.IsMoving}, isGrounded: {_model.IsGrounded}, Drirection: {_model.Direction}");
                Debug.Log($"HP: {_model.CurrentHP}, MaxHP: {_model.MaxHP}");
            }

            if (Keyboard.current.hKey.wasPressedThisFrame)
            {
                GameArchitecture.Interface.SendCommand(new SetMaxHPCommand(_model.MaxHP.Value + 1));
                GameArchitecture.Interface.SendCommand(new SetCurrentHPCommand(_model.CurrentHP.Value + 1));
            }
            else if (Keyboard.current.gKey.wasPressedThisFrame)
            {
                GameArchitecture.Interface.SendCommand(new SetMaxHPCommand(_model.MaxHP.Value -1));
                GameArchitecture.Interface.SendCommand(new SetCurrentHPCommand(_model.CurrentHP.Value -1));
            }
        }
    }
}
