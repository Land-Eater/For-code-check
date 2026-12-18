// ============================================================
// 機能: タイトルボタン・設定画面とポーズの接続
// このファイルの役割: 最初に読む。Start・OnStartButtonClicked・OnOptionButtonClickedで操作先を確認。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 33 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Title/TitleController.cs
// 帰属行: 36 / 69（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using QFrameworks.scene_transition;

public class TitleController : MonoBehaviour
{
    [Header("最初のScene名")]
    [SerializeField] private string firstSceneName;
    
    [SerializeField] private Button startButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button optionButton;
    [SerializeField] private Button exitButton;

    private SettingsMenu _settingsMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _settingsMenu = FindFirstObjectByType<SettingsMenu>(FindObjectsInactive.Include);
        startButton.onClick.AddListener(OnStartButtonClicked);
        continueButton.onClick.AddListener(OnContinueButtonClicked);
        optionButton.onClick.AddListener(OnOptionButtonClicked);
        exitButton.onClick.AddListener(OnExitButtonClicked);
    }

    private void OnDestroy()
    {
        startButton?.onClick.RemoveListener(OnStartButtonClicked);
        continueButton?.onClick.RemoveListener(OnContinueButtonClicked);
        optionButton?.onClick.RemoveListener(OnOptionButtonClicked);
        exitButton?.onClick.RemoveListener(OnExitButtonClicked);
    }

    // Update is called once per frame
    private void OnStartButtonClicked()
    {
        //Debug.Log("ゲームを始める");
        GameArchitecture.Interface.SendCommand(new LoadSceneCommand(firstSceneName));
    }
    private void OnContinueButtonClicked()
    {
        Debug.Log("続きからゲームを始める");
    }
    private void OnOptionButtonClicked()
    {
        if (_settingsMenu == null)
        {
            _settingsMenu = FindFirstObjectByType<SettingsMenu>(FindObjectsInactive.Include);
        }

        if (_settingsMenu == null)
        {
            Debug.LogError("SettingsMenuが見つからないため、オプションを開けません。", this);
            return;
        }

        _settingsMenu.TogglePanel();
    }
    private void OnExitButtonClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
