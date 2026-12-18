// ============================================================
// 機能: 隣接キューブの実体化・解除
// このファイルの役割: 最初に読む。ChangeConnectedCubes・FindNeighborsで探索と反転を確認。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 22 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/MaterializingCube/MaterializingCubeController.cs
// 帰属行: 78 / 100（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using System.Collections.Generic;

public class MaterializingCubeController : MonoBehaviour
{
    MaterializingCubeModel model;
    MaterializingCubeView view;

    [SerializeField] private bool _isFirstMaterialized;
    
    [SerializeField] private LayerMask _chainSearchLayer;

    [SerializeField] private bool _isChain;
    

    void Awake()
    {
        model = new MaterializingCubeModel(_isFirstMaterialized);
        view = GetComponent<MaterializingCubeView>();
    }

    void Start()
    {
        // 初期状態
        view.UpdateAppearance(model.IsMaterialized);
    }

    private void OnMouseDown()
    {
        if (_isChain)
        {
            HashSet<MaterializingCubeController> visited = new();

            ChangeConnectedCubes(visited);
        }
        else
        {
            ChangeToggleState();
        }
    }

    public void ChangeToggleState()
    {
        // 自分の状態を変更
        model.ChangeState();
        view.UpdateAppearance(model.IsMaterialized);
    }
    
    private void ChangeConnectedCubes(
        HashSet<MaterializingCubeController> visited)
    {
        // すでに処理したCubeなら終了
        if (!visited.Add(this))
        {
            return;
        }

        // 自分自身を切り替える
        ChangeToggleState();

        // 隣接しているCubeを取得
        MaterializingCubeController[] neighbors = FindNeighbors();

        foreach (var neighbor in neighbors)
        {
            neighbor.ChangeConnectedCubes(visited);
        }
    }
    
    private MaterializingCubeController[] FindNeighbors()
    {
        Vector2[] searchPositions =
        {
            (Vector2)transform.position + Vector2.right,
            (Vector2)transform.position + Vector2.up,
            (Vector2)transform.position + Vector2.down,
            (Vector2)transform.position + Vector2.left,
        };


        List<MaterializingCubeController> result = new List<MaterializingCubeController>();

        foreach (Vector2 position in searchPositions)
        {
            Collider2D hit = Physics2D.OverlapBox(
                position,
                new Vector2(0.5f, 0.5f),
                0f,
                _chainSearchLayer
            );

            if (hit == null) continue;
            
            result.Add(hit.GetComponent<MaterializingCubeController>());
        }
        

        return result.ToArray();
    }
}