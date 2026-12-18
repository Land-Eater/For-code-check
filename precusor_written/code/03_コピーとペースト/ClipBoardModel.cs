// ============================================================
// 機能: 物体のコピー・ペーストとスロット解放
// このファイルの役割: SetSlotCount・SetCurrentDataで現在の保存先と0スロット処理を確認。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 103 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/ClipBoardModel.cs
// 帰属行: 21 / 124（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System;
using System.Collections.Generic;
//------ 私の担当範囲 BEGIN ------
using QFramework;

public class ClipBoardModel : AbstractModel
{
//------ 私の担当範囲 END ------
    private readonly List<ClipBoardSlot> _slots = new List<ClipBoardSlot>();
    private readonly List<int> _slotInstanceLimits = new List<int>();
//------ 私の担当範囲 BEGIN ------
    private readonly BindableProperty<int> _slotCount = new BindableProperty<int>(0);
//------ 私の担当範囲 END ------
    private readonly BindableProperty<int> _selectedSlotIndex = new BindableProperty<int>(0);
    private readonly BindableProperty<int> _revision = new BindableProperty<int>(0);
    private readonly BindableProperty<CopyableObjectData> _currentData =
        new BindableProperty<CopyableObjectData>(null);
    private IReadOnlyList<ClipBoardSlot> _readOnlySlots;
    private bool _slotCountInitialized;
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
    public IReadOnlyList<ClipBoardSlot> Slots => _readOnlySlots;
    public IBindableProperty<int> SlotCount => _slotCount;
    public IBindableProperty<int> SelectedSlotIndex => _selectedSlotIndex;
    public IBindableProperty<int> Revision => _revision;
    // 既存APIは、選択中スロットのデータを参照する形で維持する。
    public IBindableProperty<CopyableObjectData> CurrentData => _currentData;
//------ 私の担当範囲 BEGIN ------
    // 0スロット中も既存APIから安全に空データを取得できる。
    public ClipBoardSlot SelectedSlot => _slots.Count == 0 ?
        ClipBoardSlot.Empty : _slots[_selectedSlotIndex.Value];

    protected override void OnInit()
    {
//------ 私の担当範囲 END ------
        _readOnlySlots = _slots.AsReadOnly();
        for (int i = 0; i < _slotCount.Value; i++)
        {
            _slots.Add(ClipBoardSlot.Empty);
            _slotInstanceLimits.Add(1);
        }
    }

    public bool SetSlotCount(int count, bool initializeOnly = false)
    {
        if (initializeOnly && _slotCountInitialized) return false;
//------ 私の担当範囲 BEGIN ------
        count = Math.Max(0, count);
//------ 私の担当範囲 END ------
        // コピー済みスロットを削除する縮小操作は受け付けない。
        for (int i = count; i < _slots.Count; i++)
        {
            if (!_slots[i].IsEmpty) return false;
        }
        _slotCountInitialized = true;
        if (count == _slots.Count) return true;
        while (_slots.Count < count)
        {
            _slots.Add(ClipBoardSlot.Empty);
            _slotInstanceLimits.Add(1);
        }
        if (_slots.Count > count)
        {
            _slots.RemoveRange(count, _slots.Count - count);
            _slotInstanceLimits.RemoveRange(count, _slotInstanceLimits.Count - count);
        }
//------ 私の担当範囲 BEGIN ------
        _selectedSlotIndex.Value = count == 0 ? 0 : Math.Min(_selectedSlotIndex.Value, count - 1);
//------ 私の担当範囲 END ------
        _slotCount.Value = count;
        NotifyChanged();
        return true;
    }

    public int GetSlotInstanceLimit(int slotIndex)
    {
        return slotIndex >= 0 && slotIndex < _slotInstanceLimits.Count ?
            _slotInstanceLimits[slotIndex] : 1;
    }

    public void SetSlotInstanceLimits(IReadOnlyList<int> limits)
    {
        bool changed = false;
        for (int i = 0; i < _slotInstanceLimits.Count; i++)
        {
            int limit = limits != null && i < limits.Count ? Math.Max(1, limits[i]) : 1;
            if (_slotInstanceLimits[i] == limit) continue;
            _slotInstanceLimits[i] = limit;
            changed = true;
        }
        if (changed) NotifyChanged();
    }

    public void StepSelection(int step)
    {
        int count = _slots.Count;
//------ 私の担当範囲 BEGIN ------
        if (count == 0) return;
//------ 私の担当範囲 END ------
        int index = (_selectedSlotIndex.Value + step % count + count) % count;
        if (index == _selectedSlotIndex.Value) return;
        _selectedSlotIndex.Value = index;
        NotifyChanged();
//------ 私の担当範囲 BEGIN ------
    }

    public void SetCurrentData(CopyableObjectData data)
//------ 私の担当範囲 END ------
    {
        SetCurrentData(data, null);
    }

    public void SetCurrentData(CopyableObjectData data, object copyState)
//------ 私の担当範囲 BEGIN ------
    {
        if (_slots.Count == 0) return;
//------ 私の担当範囲 END ------
        int slotIndex = _selectedSlotIndex.Value;
        _slots[slotIndex] = data == null ? ClipBoardSlot.Empty :
            new ClipBoardSlot(data, data.PasteCount, data.UnlimitedPaste, copyState);
        // ペースト回数の消費と区別し、コピーによる上書きだけを通知する。
        this.SendEvent(new ClipBoardSlotReplacedEvent(slotIndex));
        NotifyChanged();
    }

    public void ConsumePaste(int slotIndex, ClipBoardSlot expectedSlot)
    {
        if (slotIndex < 0 || slotIndex >= _slots.Count ||
            !ReferenceEquals(_slots[slotIndex], expectedSlot) || !expectedSlot.CanPaste ||
            expectedSlot.IsUnlimited) return;
        _slots[slotIndex] = expectedSlot.RemainingPastes <= 1 ? ClipBoardSlot.Empty :
            new ClipBoardSlot(expectedSlot.Data, expectedSlot.RemainingPastes - 1, false, expectedSlot.CopyState);
        NotifyChanged();
    }

    private void NotifyChanged()
    {
        _currentData.Value = SelectedSlot.Data;
        _revision.Value++;
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------
}
