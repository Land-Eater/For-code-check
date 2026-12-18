// ============================================================
// 機能: ゴールへの接触とクリア後のカカオ移動
// このファイルの役割: 表示側へのModelの受け渡し。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Goal/LoadSceneView.cs
// 帰属行: 11 / 11（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;

public class LoadSceneView : MonoBehaviour
{
    public LoadSceneModel LoadSceneModel { get; private set; }

    public void Initialized(LoadSceneModel Model)
    {
        LoadSceneModel = Model;
    }
}
