// ============================================================
// 機能: 被ダメージ・無敵時間と死亡時の要求
// このファイルの役割: OnHpChangedでHPを戻し既存の復帰処理へ要求。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/PlayerDeathController.cs
// 帰属行: 36 / 36（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が25/36（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;
using player;

public class PlayerDeathController : MonoBehaviour, IController
{
    private PlayerModel _playerModel;

    public IArchitecture GetArchitecture()
    {
        return GameArchitecture.Interface;
    }

    private void Awake()
    {
        _playerModel = this.GetModel<PlayerModel>();

        _playerModel.CurrentHP.Register(OnHpChanged)
            .UnRegisterWhenGameObjectDestroyed(this);
    }
    

    private void OnHpChanged(int hp)
    {
        if (hp > 0)
        {
            return;
        }

        // HPを1に戻す
        _playerModel.setCurrentHP(1);

        // 既存のRespawnシステムへ要求
        this.SendCommand(new RequestPlayerRespawnCommand());
    }
}
