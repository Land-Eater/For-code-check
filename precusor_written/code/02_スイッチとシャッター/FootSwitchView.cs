// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: initialize・ChangeViewで状態を表示へ反映。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 6 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Switch/FootSwitch/FootSwitchView.cs
// 帰属行: 23 / 29（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;
using QFrameworks.SE;
using UnityEngine;

public class FootSwitchView : MonoBehaviour
{
    FootSwitchModel _model;
    
    [SerializeField] SpriteRenderer _spriteRenderer;
    
    [SerializeField] Sprite _onSprite;
    [SerializeField] Sprite _offSprite;

    public void initialize(FootSwitchModel model)
    {
        _model = model;
        _model.IsOn
            .Register(value => { ChangeView(value); })
            .UnRegisterWhenGameObjectDestroyed(this);

    }

    private void ChangeView(bool isOn)
    {
        _spriteRenderer.sprite = isOn ? _onSprite : _offSprite;
        
        GameArchitecture.Interface.SendCommand(new PlaySoundCommand("switch"));
    }
}
