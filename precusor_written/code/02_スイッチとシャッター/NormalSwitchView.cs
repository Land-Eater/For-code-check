// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: Initialize・ChangeViewで状態に対応する表示へ変更。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 10 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Switch/NormalSwitchView.cs
// 帰属行: 22 / 32（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;
using QFrameworks.SE;

public class NormalSwitchView : MonoBehaviour
{
    [SerializeField] SpriteRenderer _spriteRenderer;
    
    [SerializeField] Sprite _onSprite;
    [SerializeField] Sprite _offSprite;
    
    NormalSwitchModel _model;

    public void Initialize(NormalSwitchModel model)
    {
        _model = model;
        _model.IsSwitchOn
            .Register(value =>
            {
                Debug.Log(value);
                ChangeView(value);
            })
            .UnRegisterWhenGameObjectDestroyed(gameObject);
    }

    private void ChangeView(bool isOn)
    {
        _spriteRenderer.sprite = isOn ? _onSprite : _offSprite;
        
        GameArchitecture.Interface.SendCommand(new PlaySoundCommand("switch"));
    }
}
