// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: using・括弧・空行の4行のみ。表示処理を本人の実装とは数えない。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 61 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/ClipBoardView.cs
// 帰属行: 4 / 65（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections.Generic;
//------ 私の担当範囲 BEGIN ------
using UnityEngine;
//------ 私の担当範囲 END ------
using QFramework;
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
public class ClipBoardView : MonoBehaviour, IController
//------ 私の担当範囲 BEGIN ------
{
//------ 私の担当範囲 END ------
    [SerializeField] private RectTransform _content;
    [SerializeField] private ClipBoardSlotView _slotPrefab;
    private readonly List<ClipBoardSlotView> _views = new List<ClipBoardSlotView>();
    private IUnRegister _registration;
    private ClipBoardModel _model;

    public IArchitecture GetArchitecture() => GameArchitecture.Interface;

    private void OnEnable()
    {
        _registration?.UnRegister();
        if (_content == null || _slotPrefab == null)
        {
            Debug.LogWarning("ClipBoardView: ContentとSlot Prefabを指定してください。", this);
            return;
        }
        _model = this.GetModel<ClipBoardModel>();
        if (_views.Count == 0)
        {
            foreach (var view in _content.GetComponentsInChildren<ClipBoardSlotView>(true))
            {
                if (view.transform.parent == _content)
                {
                    _views.Add(view);
                }
            }
        }
        _registration = _model.Revision.RegisterWithInitValue(_ => Refresh());
    }

    private void OnDisable()
    {
        _registration?.UnRegister();
        _registration = null;
    }

    private void Refresh()
    {
        _views.RemoveAll(view => view == null);
        int count = _model.SlotCount.Value;
        while (_views.Count > count)
        {
            var view = _views[_views.Count - 1];
            _views.RemoveAt(_views.Count - 1);
            view.gameObject.SetActive(false);
            Destroy(view.gameObject);
        }
        while (_views.Count < count)
        {
            var view = Instantiate(_slotPrefab, _content, false);
            view.gameObject.name = $"CopyBox ({_views.Count + 1})";
            _views.Add(view);
        }
        for (int i = 0; i < count; i++)
        {
            _views[i].Render(_model.Slots[i], i == _model.SelectedSlotIndex.Value);
        }
    }
//------ 私の担当範囲 BEGIN ------
}
//------ 私の担当範囲 END ------
