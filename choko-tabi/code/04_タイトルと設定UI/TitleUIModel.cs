// ============================================================
// 機能: タイトル・設定UIと設定値管理
// このファイルの役割: 設定パネルの表示状態。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/TitleScripts/Model/TitleUIModel.cs
// 帰属行: 19 / 31（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;
using UniRx;

public class TitleUIModel
{
    private readonly ReactiveProperty<bool> _visibleSettingPanel = new ReactiveProperty<bool>(false);
    public IReadOnlyReactiveProperty<bool> VisibleSettingPanel => _visibleSettingPanel;

    private readonly ReactiveProperty<bool> _visibleCreditPanel = new(false);
    public IReadOnlyReactiveProperty<bool> VisibleCreditPanel => _visibleCreditPanel;

    public void OpenSettingPanel()
    {
        _visibleSettingPanel.Value = true;
    }

    public void CloseSettingPanel()
    {
        _visibleSettingPanel.Value = false;
    }

    public void OpenCreditPanel()
    {
        _visibleCreditPanel.Value = true;
    }

    public void CloseCreditPanel()
    {
        _visibleCreditPanel.Value = false;
    }
}
