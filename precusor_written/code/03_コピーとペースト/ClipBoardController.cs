// ============================================================
// 機能: 物体のコピー・ペーストとスロット解放
// このファイルの役割: 最初に読む。Copy・Pasteで物体取得からPrefab生成までを追う。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 114 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/ClipBoardController.cs
// 帰属行: 52 / 166（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
//------ 私の担当範囲 BEGIN ------
using System.Collections.Generic;
using UnityEngine;
using QFramework;

//------ 私の担当範囲 END ------
public class ClipBoardController: IController, System.IDisposable
//------ 私の担当範囲 BEGIN ------
{
    private ClipBoardModel Model =>
        GameArchitecture.Interface.GetModel<ClipBoardModel>();
    
//------ 私の担当範囲 END ------
    private readonly Dictionary<int, List<GameObject>> _instances =
        new Dictionary<int, List<GameObject>>();
    private readonly IUnRegister _slotReplacementRegistration;
    private readonly IUnRegister _slotCountRegistration;
    private bool _disposed;

    public ClipBoardController()
    {
        _slotReplacementRegistration = this.RegisterEvent<ClipBoardSlotReplacedEvent>(OnSlotReplaced);
        _slotCountRegistration = Model.SlotCount.Register(OnSlotCountChanged);
    }
//------ 私の担当範囲 BEGIN ------

    public void Copy(Vector2 pos)
    {
        if (_disposed || Model.SlotCount.Value == 0) return;
//------ 私の担当範囲 END ------
        Collider2D col2D = Physics2D.OverlapPoint(pos);
//------ 私の担当範囲 BEGIN ------
        if (col2D == null) return;
        
        ICopyable copyObj = col2D.GetComponent<ICopyable>();
        if (copyObj == null) return;
        
        
        if (copyObj.IsPasted.Value)
        {
//------ 私の担当範囲 END ------
            DestroyInstance(col2D.gameObject);
//------ 私の担当範囲 BEGIN ------
            return;
        }

        CopyableObjectData data = copyObj.GetData();
        if (data == null || data.Prefab == null) return;

        this.SendCommand(new WriteClipBoardCommand(copyObj));
        GameArchitecture.Interface.SendEvent(new ClipBoardCopiedEvent());
        
    }

    public void Paste(Vector2 pos)
    {
        if (_disposed || Model.SlotCount.Value == 0) return;
//------ 私の担当範囲 END ------
        int slotIndex = Model.SelectedSlotIndex.Value;
        ClipBoardSlot slot = Model.SelectedSlot;
        if (!slot.CanPaste || slot.Data.Prefab == null) return;
        CopyableObjectData data = slot.Data;
//------ 私の担当範囲 BEGIN ------
        
//------ 私の担当範囲 END ------
        Collider2D col2D = Physics2D.OverlapPoint(pos);
//------ 私の担当範囲 BEGIN ------
        if (col2D != null) return;

        GameObject instance = Object.Instantiate(data.Prefab, pos, Quaternion.identity);
//------ 私の担当範囲 END ------
        if (instance == null) return;

        if (instance.GetComponent<ICopyableState>() is ICopyableState stateful)
        {
            stateful.RestoreCopyState(slot.CopyState);
        }
//------ 私の担当範囲 BEGIN ------
        
        ICopyable copyable = instance.GetComponent<ICopyable>();

        if (copyable != null)
        {
            copyable.IsPasted.Value = true;
        }
//------ 私の担当範囲 END ------

        // Prefabの初期化中にスロットが書き換わった場合は、古いコピーから生成しない。
        if (_disposed || slotIndex >= Model.Slots.Count ||
            !ReferenceEquals(Model.Slots[slotIndex], slot))
        {
            DestroyInstance(instance);
            return;
        }

        // Scene遷移や弾の消失で破棄された参照を除き、生成元スロットの上限を適用する。
        if (!_instances.TryGetValue(slotIndex, out List<GameObject> instances))
        {
            instances = new List<GameObject>();
            _instances.Add(slotIndex, instances);
        }
        instances.RemoveAll(item => item == null);
        while (instances.Count >= Model.GetSlotInstanceLimit(slotIndex))
        {
            GameObject oldest = instances[0];
            instances.RemoveAt(0);
            DestroyInstance(oldest);
        }
        // 削除した物体のOnDisableがコピー内容を変えた場合も生成を中断する。
        if (_disposed || slotIndex >= Model.Slots.Count ||
            !ReferenceEquals(Model.Slots[slotIndex], slot) ||
            !_instances.TryGetValue(slotIndex, out List<GameObject> currentInstances) ||
            !ReferenceEquals(currentInstances, instances))
        {
            DestroyInstance(instance);
            return;
        }
        instances.Add(instance);
        this.SendCommand(new ConsumeClipBoardPasteCommand(slotIndex, slot));
//------ 私の担当範囲 BEGIN ------
        GameArchitecture.Interface.SendEvent(new ClipBoardPastedEvent());
    }

//------ 私の担当範囲 END ------
    private void OnSlotReplaced(ClipBoardSlotReplacedEvent replacedEvent)
    {
        ClearSlotInstances(replacedEvent.SlotIndex);
    }

    private void OnSlotCountChanged(int count)
    {
        var removedSlots = new List<int>();
        foreach (int slotIndex in _instances.Keys)
        {
            if (slotIndex >= count)
            {
                removedSlots.Add(slotIndex);
            }
        }
        foreach (int slotIndex in removedSlots)
        {
            ClearSlotInstances(slotIndex);
        }
    }

    private void ClearSlotInstances(int slotIndex)
    {
        if (!_instances.TryGetValue(slotIndex, out List<GameObject> instances)) return;
        _instances.Remove(slotIndex);
        foreach (GameObject instance in instances)
        {
            DestroyInstance(instance);
        }
    }

    private static void DestroyInstance(GameObject instance)
    {
        if (instance == null) return;
        // Destroyの完了を待たずにColliderやギミックの動作を停止する。
        instance.SetActive(false);
        Object.Destroy(instance);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _slotReplacementRegistration.UnRegister();
        _slotCountRegistration.UnRegister();
        foreach (List<GameObject> instances in _instances.Values)
        {
            foreach (GameObject instance in instances)
            {
                DestroyInstance(instance);
            }
        }
        _instances.Clear();
    }

//------ 私の担当範囲 BEGIN ------
    public IArchitecture GetArchitecture()
    {
        return GameArchitecture.Interface;
    }
//------ 私の担当範囲 END ------
}
