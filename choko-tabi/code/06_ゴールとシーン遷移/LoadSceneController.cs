// ============================================================
// 機能: ゴールへの接触とクリア後のカカオ移動
// このファイルの役割: 最初に読む。プレイヤー接触とシーン読み込み。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Goal/LoadSceneController.cs
// 帰属行: 37 / 37（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;
using Game;
using UnityEngine.SceneManagement;

public class LoadSceneController : MonoBehaviour
{
    public LoadSceneModel LoadSceneModel { get; private set; }
    public LoadSceneView LoadSceneView { get; private set; }
    public Collider2D Collider { get; private set; }
    
    public SceneName SceneName { get; private set; }

    private bool _debugFlag = false;

    public void Initilized(LoadSceneModel Model, LoadSceneView View, Collider2D col, SceneName name)
    {
        LoadSceneModel = Model;
        LoadSceneView = View;
        Collider = col;
        SceneName = name;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (LoadSceneModel.IsLoading.Value) return;

        if (_debugFlag)
        {
            Debug.Log(other.gameObject.name + " entered");
        }
        if (other.CompareTag("Player"))
        {
            LoadSceneModel.SetIsLoading(true);
            SceneManager.LoadScene(SceneName.ToString());
        }
    }
}
