// ============================================================
// 機能: 微小な変更の記録
// このファイルの役割: Custom10のenum値追加。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Types/Enums/ActorState.cs
// 帰属行: 1 / 28（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

// アクターのステートマシンで使う各ステートの名称です。

namespace Actor
{
    public enum ActorState
    {
        Idle,      // することがない
        Wait,      // 待っている
        MoveLeft,  // 左に動いている
        MoveRight, // 右に動いている
        Jump,      // ジャンプしている
        JumpLeft,  // 左にジャンプしている
        JumpRight, // 右にジャンプしている
        Stun,      // ヘロヘロ状態
        Stomped,   // 踏まれた
        Custom0,   // 以降自由に使ってください。
        Custom1,
        Custom2,
        Custom3,
        Custom4,
        Custom5,
        Custom6,
        Custom7,
        Custom8,
        Custom9,
//------ Land-Eater BEGIN (original lines 26-26) ------
        Custom10,   //Mintのブレスに使用
//------ Land-Eater END ------
    }
}