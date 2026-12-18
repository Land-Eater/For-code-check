// ============================================================
// 機能: プレイヤーの操作・接地と移動速度
// このファイルの役割: OnExecuteで読込中の状態をModelへ反映。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/Command/ChangePlayerIsloadingCommand.cs
// 帰属行: 22 / 22（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

namespace player
{
    public class ChangePlayerIsloadingCommand : AbstractCommand
    {
        private PlayerModel _playerModel;
        private bool _isloading;

        public ChangePlayerIsloadingCommand(bool isloading)
        {
            _isloading = isloading;
        }
        
        protected override void OnExecute()
        {
            _playerModel = this.GetModel<PlayerModel>();
            _playerModel.setIsloading(_isloading);
        }
    }
}