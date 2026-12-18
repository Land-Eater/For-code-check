// ============================================================
// 機能: 既存の構成・進行への接続
// このファイルの役割: Start・Disableでスイッチの通知から進行障害物を無効化。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Other/StartSceneBlocker.cs
// 帰属行: 26 / 26（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が24/26（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;
using Unity.VisualScripting;
using UnityEngine;

public class StartSceneBlocker : MonoBehaviour
{
    [SerializeField] private SwitchReference _switchSource;
    
    private ISwitch _switch;
    
    GameObject This;

    public void Start()
    {
        _switch = _switchSource.Value;
        This = this.gameObject;

        _switch.IsOn.Register(_ => Disable())
            .UnRegisterWhenGameObjectDestroyed(this);
    }

    public void Disable()
    {
        This.SetActive(false);
    }
}
