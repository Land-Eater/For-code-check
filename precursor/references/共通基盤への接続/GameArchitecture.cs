// ============================================================
// 機能: 既存の構成・進行への接続
// このファイルの役割: 最初に読む。InitのModel・System登録を確認。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 16 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/GameArchitecture.cs
// 帰属行: 11 / 27（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;
using QFrameworks.BGM;
using QFrameworks.Dialogue;
using QFrameworks.scene_transition;
using QFrameworks.SE;
//------ 私の担当範囲 BEGIN ------
using player;
//------ 私の担当範囲 END ------

//------ 私の担当範囲 BEGIN ------
public class GameArchitecture
    : Architecture<GameArchitecture>
//------ 私の担当範囲 END ------
{
    protected override void Init()
    {
        RegisterModel(new InputModel());
//------ 私の担当範囲 BEGIN ------
        RegisterModel(new ClipBoardModel());
        RegisterModel(new PlayerModel());
//------ 私の担当範囲 END ------
        RegisterModel(new AreaStateModel());
        RegisterModel(new SEModel());
        RegisterModel(new BGMModel());
//------ 私の担当範囲 BEGIN ------
        RegisterModel(new PauseModel());
//------ 私の担当範囲 END ------
        RegisterModel(new CameraModel());
        RegisterModel(new DialogueModel());
//------ 私の担当範囲 BEGIN ------

        RegisterSystem<IPlayerDamageSystem>(
            new PlayerDamageSystem()
        );
//------ 私の担当範囲 END ------
    }
//------ 私の担当範囲 BEGIN ------
}
//------ 私の担当範囲 END ------
