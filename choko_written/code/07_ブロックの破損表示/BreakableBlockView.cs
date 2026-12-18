// ============================================================
// 機能: HPに応じたブロックの表示変更
// このファイルの役割: HP条件による表示変更。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Actor/Presentation/BreakableBlockView.cs
// 帰属行: 27 / 27（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;
using System;

namespace Actor
{
    [Serializable]
    public class BreakableBlockView : ViewBase
    {
        [SerializeField] GameObject _firstBreakBlock;
        [SerializeField] ParticleSystem _breakParticle;
        [SerializeField] private int _changeHp;
        public override void Apply()
        {
            if (Model.Hp == _changeHp)
            {
                //ここに、あれをあれする
                if (_firstBreakBlock.activeInHierarchy)
                {
                    _firstBreakBlock.SetActive(false);
                    //Instantiate(_breakParticle, transform.position, Quaternion.identity);
                }
            }
        }
    }
}


