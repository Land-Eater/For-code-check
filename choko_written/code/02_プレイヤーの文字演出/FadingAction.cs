// ============================================================
// 機能: 形態と動作に応じた文字演出
// このファイルの役割: 透明度を時間経過で下げる処理。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/Actor/Behaviours/Steps/FadingAction.cs
// 帰属行: 22 / 30（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System;
using UnityEngine;

namespace Actor
{
    [Serializable] 
    public class FadingAction : StepBase
    {
        [SerializeField] private float _timeOfShading;
        private float elapsedTime = 0f;

        public override void Enter()
        {
            Intents.RequestSetColorAlpha(1f);
            elapsedTime = _timeOfShading;
        }

        public override bool Tick()
        {
            elapsedTime -= Time.fixedDeltaTime;
            if (elapsedTime < 0)
            {
                return true;
            }

            Intents.RequestSetColorAlpha(elapsedTime / _timeOfShading);
            return false;
        }
    }
}
