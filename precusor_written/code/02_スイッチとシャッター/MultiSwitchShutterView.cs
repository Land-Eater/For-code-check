// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: Initialize・ChangeViewで集約状態に応じて移動。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 5 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Shutter/MultiSwitchShutterView.cs
// 帰属行: 42 / 47（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;
using System.Collections.Generic;
using DG.Tweening;
using QFrameworks.SE;

public class MultiSwitchShutterView : MonoBehaviour
{
   [SerializeField] GameObject _movingObj;
 
   [SerializeField] SpriteRenderer _renderer;
   [SerializeField] Sprite _openSprite;
   [SerializeField] Sprite _closeSprite;
   
   [Header("open時の移動量")] [SerializeField] private float _moveLength;

   [Header("移動方向, 0,1,-1でお願いします")] [SerializeField] private Vector2 _moveVector;

   private float _moveSpeed;
   
   Tween _moveTween;
   
   public void Initialize(BindableProperty<bool> IsOn, float MoveSpeed)
   {
      IsOn
         .Register(value => ChangeView(value))
         .UnRegisterWhenGameObjectDestroyed(this);
      
      _moveSpeed = MoveSpeed;
   }
   
   

   private void ChangeView(bool isOn)
   {
      Transform ObjectTransform = _movingObj.transform;
      
      _moveTween?.Kill(true);
      _moveTween = ObjectTransform.DOMove(
         new Vector3(ObjectTransform.position.x + (isOn ? 1 : -1)*_moveLength*_moveVector.x, ObjectTransform.position.y + (isOn ? 1 : -1)*_moveLength*_moveVector.y, 0), 
         _moveSpeed
      );
      _renderer.sprite = isOn ? _openSprite : _closeSprite;
      
      GameArchitecture.Interface.SendCommand(new PlaySoundCommand("shutter"));
   }
}
