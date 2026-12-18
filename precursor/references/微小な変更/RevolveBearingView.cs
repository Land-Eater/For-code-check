// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: 0b092432でEditor用usingを削除。現在の帰属行は0。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 42 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Enemy/Bearing/RevolveBearingView.cs
// 帰属行: 0 / 42（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 帰属行0: 根拠差分のusing削除のみ。現在の本文を本人の実装とは扱いません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections.Generic;
using System.Linq;
using R3;
using Unity.VisualScripting;
using UnityEngine;

namespace Qframeworks.Enemy.Bearing
{
    //前面、ボール、背面の主に３つのススプライトでやる（ボールは公転のみをする）
    public class RevolveBearingView: MonoBehaviour
    {
        
        [SerializeField] SpriteRenderer _outer;
        [SerializeField] Transform _ballsParent;

        BearingModel _model;
        List<SpriteRenderer> _balls = new ();

        public void Construct(BearingModel model)
        {
            _model = model;
        }
        
        void Start()
        {
            _balls = _ballsParent.GetComponentsInChildren<SpriteRenderer>().ToList();

            _model.Angle.Subscribe(UpdateView).AddTo(this);
        }
        
        void UpdateView(float angle)
        {
            _outer.transform.localEulerAngles = new Vector3(0f, 0f, angle);
            _ballsParent.transform.localEulerAngles = new Vector3(0f, 0f, angle);
            
            foreach (var ball in _balls)
            {
                ball.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            }
        }
    }
}