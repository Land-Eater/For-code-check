// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: IPointerClickHandler.OnPointerClickで左クリックを受け取る。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 4 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Switch/NormalSwitchController.cs
// 帰属行: 32 / 36（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が28/36（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;
using QFrameworks.Gimmick.Wire;
using UnityEngine;
using UnityEngine.EventSystems;

public class NormalSwitchController : MonoBehaviour, IController, IPointerClickHandler, IConnectableWire
{
    private NormalSwitchModel _model;
    

    public void Initialize(NormalSwitchModel model)
    {
        _model = model;
    }

    //本当はよくないけど、今回はCOntrollerで入力受け取り
    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("クリックされた！");
        switch (eventData.button)
        {
            case PointerEventData.InputButton.Left:
                this.SendCommand(new ChangeSwitchStatusCommand(_model));
                break;
            default:
                break;
        }
    }
    
    public IArchitecture GetArchitecture()
    {
        return GameArchitecture.Interface;
    }

    public IReadonlyBindableProperty<bool> IsOn => _model.IsSwitchOn;
}
