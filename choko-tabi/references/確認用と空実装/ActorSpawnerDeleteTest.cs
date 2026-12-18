// ============================================================
// 機能: 確認用コード・空実装
// このファイルの役割: キー入力による生成と削除の確認用。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Debug/ActorSpawnerDeleteTest.cs
// 帰属行: 27 / 27（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using Actor;
using UnityEngine;

public class ActorSpawnerDeleteTest : MonoBehaviour
{
    [SerializeField]  private ActorSpawner m_spawn; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {
            m_spawn.RequestSpawn();
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            m_spawn.TryDelete();
            Debug.Log("RequestDie!");
        }
    }
}
