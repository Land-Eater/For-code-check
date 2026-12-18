// ============================================================
// 機能: ゴールへの接触とクリア後のカカオ移動
// このファイルの役割: Model・View・Controllerの初期化。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Goal/LoadSceneRoot.cs
// 帰属行: 20 / 20（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;
using Game;

public class LoadSceneRoot : MonoBehaviour
{
    private LoadSceneModel _model;
    [SerializeField] private SceneName _sceneName;
    [SerializeField] private Collider2D _hitBox;
    
    private void Awake()
    {
        _model = new LoadSceneModel(false);
        LoadSceneController controller = GetComponent<LoadSceneController>();
        LoadSceneView view = GetComponent<LoadSceneView>();
        
        
        controller.Initilized(_model, view, _hitBox,_sceneName);
        view.Initialized(_model);
    }
}
