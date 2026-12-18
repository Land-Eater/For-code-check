// ============================================================
// 機能: 形態と動作に応じた文字演出
// このファイルの役割: Actorの消滅を要求する処理。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Behaviours/Steps/DestroyAction.cs
// 帰属行: 14 / 17（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System;
using UnityEngine;

namespace Actor
{
    [Serializable] 
    public class DestroyAction : StepBase
    {
        public override bool Tick()
        {
            Intents.RequestDie();
            return true;
        }
    }
}


