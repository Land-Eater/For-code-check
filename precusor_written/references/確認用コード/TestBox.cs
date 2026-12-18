// ============================================================
// 機能: 動作確認用コードと未完成のCommand
// このファイルの役割: Awake・GetDataでコピー対象の確認用物体を用意。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/Box/TestBox.cs
// 帰属行: 27 / 27（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.ComponentModel;
using QFramework;
using UnityEngine;

public class TestBox: MonoBehaviour,ICopyable
{

    private readonly BindableProperty<bool> _isPasted
        = new BindableProperty<bool>(false);
    public IBindableProperty<bool> IsPasted => _isPasted;
    
    [SerializeField] public CopyableObjectData _copyableObjectData;
    
    private TestBoxView _view;

    public void Awake()
    {
        _view = GetComponentInChildren<TestBoxView>();
        _view.Initialize(this);
        
    }

    public CopyableObjectData GetData()
    {
        return _copyableObjectData;
    }
}
