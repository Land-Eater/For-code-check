// ============================================================
// 機能: 動作確認用コードと未完成のCommand
// このファイルの役割: changeViewでペースト状態に応じた透明度変更。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 2 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/Box/TestBoxView.cs
// 帰属行: 25 / 27（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;
using UnityEngine;

public class TestBoxView : MonoBehaviour
{
    private TestBox _testBox;
    [SerializeField] SpriteRenderer _spriteRenderer;
    
    public void Initialize(TestBox testBox)
    {
        _testBox = testBox;
        _testBox.IsPasted
            .Register(value => { changeView(value);})
            .UnRegisterWhenGameObjectDestroyed(this);
    }

    private void changeView(bool isPasted)
    {
        Color color = _spriteRenderer.color;
        Color gaugeColor = _spriteRenderer.color;

        color.a = isPasted ? 0.5f : 1f;
        gaugeColor.a = isPasted ? 0.5f : 1f;

        _spriteRenderer.color = color;
    }
}
