// ============================================================
// 機能: 既存の構成・進行への接続
// このファイルの役割: Start・Runでスイッチ変更から既存の演出を開く。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Other/TutorialRunner.cs
// 帰属行: 33 / 33（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using QFramework;

public class TutorialRunner : MonoBehaviour
{
    
    [SerializeField] private SwitchReference _switchSource;
    private ISwitch _switch;

    [SerializeField] private IrisController _irisController;
    
    [SerializeField] private GameObject _cursor;
    
    [SerializeField] private GameObject _stopCollider;

    public void Start()
    {
        _switch = _switchSource.Value;
        
        _switch.IsOn
            .Register(_ => Run())
            .UnRegisterWhenGameObjectDestroyed(gameObject);
        
        _cursor.SetActive(false);
    }

    private void Run()
    {
        _irisController.IrisIn();
        _cursor.SetActive(true);
        _stopCollider.SetActive(false);
    }
}
