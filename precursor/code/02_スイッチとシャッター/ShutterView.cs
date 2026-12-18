// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: Initialize・ChangeViewで開閉位置とTweenを更新。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 20 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Switch/ShutterView.cs
// 帰属行: 29 / 49（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;
using DG.Tweening;
using QFrameworks.SE;

public class ShutterView : MonoBehaviour
{
    [SerializeField] private GameObject _movingObj;

    [SerializeField] SpriteRenderer _renderer;
    [SerializeField] Sprite _openSprite;
    [SerializeField] Sprite _closeSprite;
    
    [Header("open時の移動量")] [SerializeField] private float _moveLength;

    [Header("移動方向, 0,1,-1でお願いします")] [SerializeField] private Vector2 _moveVector;

    Tween _moveTween;
    
    private float _moveSpeed;

    Transform _objectTransform;
    Vector2 _onPos;
    Vector2 _offPos;
    
    public void Initialize(ISwitch _switch, float moveSpeed)
    {
        //先に位置を指定する
        _objectTransform = _movingObj.transform;
        _offPos = _objectTransform.position;
        _onPos = _offPos + _moveVector * _moveLength;
        
        _switch.IsOn
            .Register(ChangeView)
            .UnRegisterWhenGameObjectDestroyed(gameObject);
        
        _moveSpeed = moveSpeed;
    }

    private void ChangeView(bool isOn)
    {
        var targetPos = isOn ? _onPos : _offPos;
        _moveTween?.Kill();
        _moveTween = _objectTransform?.DOMove(targetPos, _moveSpeed);
        _renderer.sprite = isOn ? _openSprite : _closeSprite;
        
        GameArchitecture.Interface.SendCommand(new PlaySoundCommand("shutter"));
    }
}
