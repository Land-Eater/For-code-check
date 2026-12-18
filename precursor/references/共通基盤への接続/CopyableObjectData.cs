// ============================================================
// 機能: 既存の構成・進行への接続
// このファイルの役割: Prefab参照の初期構成。追加の回数・状態項目は他作者。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 15 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/CopyableObjectData.cs
// 帰属行: 8 / 23（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
//------ 私の担当範囲 BEGIN ------
using UnityEngine;

[CreateAssetMenu(fileName = "CopyableObjectData", menuName = "Qframeworks/CopyableObjectData")]
public class CopyableObjectData : ScriptableObject
{
    public GameObject Prefab;
//------ 私の担当範囲 END ------
    [SerializeField, Tooltip("CopyBoxに表示する画像。未設定の場合はPrefabのSpriteRendererを使用する。")]
    private Sprite _icon;
    public Sprite Icon => _icon;
    [SerializeField, Tooltip("有効にすると、1回のコピーから無制限にペーストできる。")]
    private bool _unlimitedPaste;
    [SerializeField, Range(1, 10), Tooltip("1回のコピーからペーストできる回数。Unlimited Paste有効時は使用しない。")]
    private int _pasteCount = 1;

    public bool UnlimitedPaste => _unlimitedPaste;
    public int PasteCount => Mathf.Clamp(_pasteCount, 1, 10);

    private void OnValidate()
    {
        _pasteCount = Mathf.Clamp(_pasteCount, 1, 10);
    }
//------ 私の担当範囲 BEGIN ------
}

//------ 私の担当範囲 END ------
