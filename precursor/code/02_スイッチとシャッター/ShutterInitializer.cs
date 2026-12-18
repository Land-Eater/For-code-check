// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: Startで単一スイッチとシャッターを接続。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Switch/ShutterInitializer.cs
// 帰属行: 25 / 25（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;

public class ShutterInitializer : MonoBehaviour
{
    [SerializeField] private SwitchReference _switchSource;
    
    [SerializeField] private float _moveSpeed = 0.5f; 
    
    private ISwitch _switch;
    
    [SerializeField] private ShutterView _shutterView;
    
    public void Start()
    {
        _switch = _switchSource.Value;
        if (_switch == null)
        {
            Debug.LogError($"{_switchSource} は ISwitch を実装していません", this);
            Debug.LogError($"実際の型: {_switchSource.GetType().FullName}");
            return;
        }
        
        _shutterView.Initialize(_switch, _moveSpeed);
    }
}
