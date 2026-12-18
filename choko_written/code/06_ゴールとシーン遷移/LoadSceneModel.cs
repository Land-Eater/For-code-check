// ============================================================
// 機能: ゴールへの接触とクリア後のカカオ移動
// このファイルの役割: 読み込み状態の管理。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Goal/LoadSceneModel.cs
// 帰属行: 18 / 18（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;
using UnityEngine.SceneManagement;
using UniRx;
public class LoadSceneModel
{
    private readonly ReactiveProperty<bool> _isLoading = new ReactiveProperty<bool>();
    public IReadOnlyReactiveProperty<bool> IsLoading => _isLoading;

    public LoadSceneModel(bool value)
    {
        _isLoading.Value = value;
    }

    public void SetIsLoading(bool value)
    {
        _isLoading.Value = value;
    }
}
