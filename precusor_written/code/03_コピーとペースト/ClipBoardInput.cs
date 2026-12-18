// ============================================================
// 機能: 物体のコピー・ペーストとスロット解放
// このファイルの役割: OnCopy・OnPaste・TryGetMouseWorldPositionで入力と座標を渡す。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 77 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/ClipBoardInput.cs
// 帰属行: 42 / 119（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が39/119（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;
//------ 私の担当範囲 BEGIN ------
using UnityEngine;
using UnityEngine.InputSystem;

public class ClipBoardInput : MonoBehaviour
{
    [SerializeField] private InputActionReference _copyAction;
    [SerializeField] private InputActionReference _pasteAction;
    [SerializeField, Min(0), Tooltip("ゲーム開始時のスロット数。0なら取得までCopy/Pasteできない。Scene遷移や再有効化では内容を初期化しない。")]
    private int _initialSlotCount = 0;
//------ 私の担当範囲 END ------
    [SerializeField, Tooltip("ゲーム開始時に適用する、各スロットから同時に存在できる生成物の数。Element 0がスロット1。未設定は1個、超過時はそのスロットの最古の生成物を削除する。")]
//------ 私の担当範囲 BEGIN ------
    private int[] _slotInstanceLimits = System.Array.Empty<int>();

    private ClipBoardController _clipBoardController;
//------ 私の担当範囲 END ------
    private bool _actionsSubscribed;
//------ 私の担当範囲 BEGIN ------

    public void Awake()
    {
        _clipBoardController = new ClipBoardController();
    }

    public void OnEnable()
    {
//------ 私の担当範囲 END ------
        if (_actionsSubscribed) return;
        _actionsSubscribed = true;
        GameArchitecture.Interface.SendCommand(
            new SetClipBoardSlotCountCommand(_initialSlotCount, true, _slotInstanceLimits));
        if (_copyAction != null && _copyAction.action != null)
        {
            _copyAction.action.performed += OnCopy;
            _copyAction.action.Enable();
        }
        if (_pasteAction != null && _pasteAction.action != null)
        {
            _pasteAction.action.performed += OnPaste;
            _pasteAction.action.Enable();
        }
//------ 私の担当範囲 BEGIN ------
    }
    
    private void OnDisable()
    {
//------ 私の担当範囲 END ------
        if (!_actionsSubscribed) return;
        _actionsSubscribed = false;
        if (_copyAction != null && _copyAction.action != null)
        {
            _copyAction.action.performed -= OnCopy;
            _copyAction.action.Disable();
        }
        if (_pasteAction != null && _pasteAction.action != null)
        {
            _pasteAction.action.performed -= OnPaste;
            _pasteAction.action.Disable();
        }
    }
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
    private void OnDestroy()
    {
        _clipBoardController?.Dispose();
    }

    private void OnValidate()
    {
//------ 私の担当範囲 BEGIN ------
        _initialSlotCount = Mathf.Max(0, _initialSlotCount);
//------ 私の担当範囲 END ------
        int previousLength = _slotInstanceLimits == null ? 0 : _slotInstanceLimits.Length;
        System.Array.Resize(ref _slotInstanceLimits, _initialSlotCount);
        for (int i = 0; i < _slotInstanceLimits.Length; i++)
        {
            _slotInstanceLimits[i] = i < previousLength ? Mathf.Max(1, _slotInstanceLimits[i]) : 1;
        }
    }

    private void Update()
    {
        if (!CanOperate() || Mouse.current == null) return;
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) < 0.01f) return;
        GameArchitecture.Interface.SendCommand(new StepClipBoardSlotCommand(scroll > 0f ? -1 : 1));
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------

    private static bool CanOperate() => PauseManager.CanPlayerInput;
//------ 私の担当範囲 BEGIN ------
    
    private void OnCopy(InputAction.CallbackContext context)
    {
//------ 私の担当範囲 END ------
        if (!CanOperate())
        {
            return;
        }

        if (TryGetMouseWorldPosition(out Vector2 mousePosition))
        {
            _clipBoardController.Copy(mousePosition);
        }
//------ 私の担当範囲 BEGIN ------
    }

    private void OnPaste(InputAction.CallbackContext context)
    {
//------ 私の担当範囲 END ------
        if (!CanOperate())
        {
            return;
        }

        if (TryGetMouseWorldPosition(out Vector2 mousePosition))
        {
            _clipBoardController.Paste(mousePosition);
        }
//------ 私の担当範囲 BEGIN ------
    }

//------ 私の担当範囲 END ------
    private static bool TryGetMouseWorldPosition(out Vector2 position)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        position = default;
        if (Mouse.current == null || Camera.main == null) return false;
//------ 私の担当範囲 BEGIN ------
        Vector2 screenPos = Mouse.current.position.ReadValue();

        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

//------ 私の担当範囲 END ------
        position = new Vector2(worldPos.x, worldPos.y);
        return true;
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------
}
