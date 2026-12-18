// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: Start・BoolCheckでAND／ORを集約。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 4 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Shutter/MultiSwitchShutterInitializer.cs
// 帰属行: 53 / 57（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が51/57（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using System.Collections.Generic;
using QFramework;
using QFrameworks.Gimmick.Wire;


public class MultiSwitchShutterInitializer : MonoBehaviour, IConnectableWire
{
    [SerializeField] private SwitchReference[] _switchSources;

    [SerializeField] private float _moveSpeed = 0.5f;
    
    [Header("Switchが複数ある時のAndかorか")] [SerializeField] private bool And;
    
    [SerializeField] private MultiSwitchShutterView _view;
    
    private List<ISwitch> _switches = new List<ISwitch>();
    
    private BindableProperty<bool>  _isOn = new BindableProperty<bool>();

    void Start()
    {
        foreach (var source in _switchSources)
        {
            ISwitch target = source.Value;
            _switches.Add(target);
            target.IsOn
                .Register(_ => UpdateIsOn())
                .UnRegisterWhenGameObjectDestroyed(this);
        }
        
        UpdateIsOn();
        
        _view.Initialize(_isOn, _moveSpeed);
    }
    
    private void UpdateIsOn()
    {
        _isOn.Value = BoolCheck(And);
    }
    
    private bool BoolCheck(bool isAnd)
    {
        foreach (var source in _switches)
        {
            if (isAnd && !source.IsOn.Value)
                return false;

            if (!isAnd && source.IsOn.Value)
                return true;
        }

        return isAnd;
    }

    public IReadonlyBindableProperty<bool> IsOn => _isOn;
}
