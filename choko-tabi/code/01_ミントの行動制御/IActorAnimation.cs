// ============================================================
// 機能: ミントの行動と攻撃アニメーション
// このファイルの役割: 行動側からアニメーションを扱う窓口。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Actor/Types/Interfaces/IActorAnimation.cs
// 帰属行: 11 / 11（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

namespace Actor
{
    public interface IActorAnimation
    {
        void Play(string stateName, int layerIndex = 0);

        bool IsPlaying(string stateName, int layerIndex = 0);

        float GetNormalizedTime(int layerIndex = 0);
    }
}