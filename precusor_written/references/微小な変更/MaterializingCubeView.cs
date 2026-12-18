// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: 空行1行のみ。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 43 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/MaterializingCube/MaterializingCubeView.cs
// 帰属行: 1 / 44（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;

public class MaterializingCubeView : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Collider2D platformCollider;

    [SerializeField] Sprite _onSprite;
    [SerializeField] Sprite _offSprite;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Transform platform = transform.Find("PlatformCollider");

        if (platform != null)
        {
            platformCollider = platform.GetComponent<Collider2D>();
        }
    }

    public void UpdateAppearance(bool isMaterialized)
    {
       
        if (isMaterialized)
        {
            // 実体
            spriteRenderer.sprite = _onSprite;

            // 当たる
            platformCollider.enabled = true;
        }
        else
        {
            // 非実体
            spriteRenderer.sprite = _offSprite;

            // 当たらない
            platformCollider.enabled = false;
        }
    }
//------ 私の担当範囲 BEGIN ------
    
//------ 私の担当範囲 END ------
}