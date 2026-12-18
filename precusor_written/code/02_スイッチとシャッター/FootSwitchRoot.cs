// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: AwakeでModel・Controller・Viewを組み立てる。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Switch/FootSwitch/FootSwitchRoot.cs
// 帰属行: 19 / 19（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

public class FootSwitchRoot : MonoBehaviour, ISwitch
{
    [SerializeField] private FootSwitchController _controller;
    [SerializeField] private FootSwitchView _view;
    
    private FootSwitchModel _model;

    public IBindableProperty<bool> IsOn => _model.IsOn;

    public void Awake()
    {
        _model = new FootSwitchModel(false);
        _controller.Initialize(_model);
        _view.initialize(_model);
    }
}
