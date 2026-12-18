// ============================================================
// 機能: 形態と動作に応じた文字演出
// このファイルの役割: 最初に読む。形態によるPrefab選択と、動作による生成判断。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/PlayerV2/Presentation/PlayerV2TextView.cs
// 帰属行: 62 / 73（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System;
using Actor;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;


namespace PlayerV2
{
    [Serializable]
    public class PlayerV2TextSubView : PlayerV2ViewBase
    {
        [SerializeField] private ActorSpawner _playerActorSpawner;

        [SerializeField, Tooltip("Solid状態で移動するときに出るText")] private ActorRoot _walkingUI;
        [SerializeField, Tooltip("Mousse状態で移動するときに出るText")] private ActorRoot _flyingUI;
        [SerializeField, Tooltip("Liquid状態で移動するときに出るText")] private ActorRoot _meltingUI;

        private Form? _beforeForm;

        public override void Apply()
        {
            if (_beforeForm != Model.CurrentForm) //直前の形態と違った場合出現するUIを更新
            {
                switch (Model.CurrentForm)
                {
                    case Form.Liquid: //液体の場合
                        _playerActorSpawner.SetSpawnPrefab(_meltingUI);
                        break;
                    case Form.Mousse: //ムースの場合
                        _playerActorSpawner.SetSpawnPrefab(_flyingUI);
                        break;
                    default: //その他
                        _playerActorSpawner.SetSpawnPrefab(_walkingUI);
                        break;
                }
                
                _beforeForm = Model.CurrentForm;
            }
            
            //以下Textを出すかどうかの部分 switch 文の中に switch 文が入っている大変見にくい
            //条件分岐はここに追記しましょう
            //playerの 形態→動きの順で絞り込み
            switch (Model.CurrentForm)
            {
                case Form.Mousse://ムース形態の場合の場合分け
                    switch (Model.CurrentMotion)
                    {
                        case Motion.Fall://ムースかつ落ちてる状態なら
                            _playerActorSpawner.RequestSpawn();
                            break;
                        default:
                            break;
                    }
                    break;
                
                default://その他の場合分け
                    switch (Model.CurrentMotion)
                    {
                        case Motion.Move://地面を歩いていたら
                            _playerActorSpawner.RequestSpawn();
                            break;
                        default:
                            break;
                    }
                    break;
                    
            }
        }
    }
}


