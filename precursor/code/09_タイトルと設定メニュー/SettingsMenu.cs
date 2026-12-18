// ============================================================
// 機能: タイトルボタン・設定画面とポーズの接続
// このファイルの役割: TogglePanel・OpenPanel・ClosePanel・ReturnToTitleで開閉と遷移を確認。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 90 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/SettingMenu/SettingsMenu.cs
// 帰属行: 59 / 149（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が57/149（部分担当）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
//------ 私の担当範囲 BEGIN ------
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using QFramework;
//------ 私の担当範囲 END ------
using QFrameworks.BGM;
using QFrameworks.SE;
//------ 私の担当範囲 BEGIN ------
using QFrameworks.scene_transition;
//------ 私の担当範囲 END ------
using player;
using QFrameworks.Dialogue;
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
public class SettingsMenu : MonoBehaviour, IController
//------ 私の担当範囲 BEGIN ------
{
    [Header("UI参照")]
    [SerializeField] private GameObject _settingsPanel;   // 開閉するパネル
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _seSlider;

    [Header("開閉キー参照")]
    [SerializeField] private InputActionReference _togglePanelAction;

//------ 私の担当範囲 END ------
    private BGMModel _bgmModel;
    private SEModel _seModel;
    private IUnRegister _bgmRegistration;
    private IUnRegister _seRegistration;
    private bool _preferencesLoaded;
    private bool _ownsSettingsPause;

    public IArchitecture GetArchitecture() => GameArchitecture.Interface;

//------ 私の担当範囲 BEGIN ------
    void OnEnable()
    {
//------ 私の担当範囲 END ------
        _bgmModel = this.GetModel<BGMModel>();
        _seModel = this.GetModel<SEModel>();
        ConfigureSlider(_bgmSlider);
        ConfigureSlider(_seSlider);
        if (_bgmSlider != null) _bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        if (_seSlider != null) _seSlider.onValueChanged.AddListener(OnSEChanged);
        _bgmRegistration = _bgmModel.Volume.RegisterWithInitValue(UpdateBGMUI);
        _seRegistration = _seModel.Volume.RegisterWithInitValue(UpdateSEUI);
        if (_togglePanelAction != null && _togglePanelAction.action != null)
        {
            _togglePanelAction.action.performed += TogglePanel;
            _togglePanelAction.action.Enable();
        }
//------ 私の担当範囲 BEGIN ------
    }

    void OnDisable()
    {
//------ 私の担当範囲 END ------
        if (_togglePanelAction != null && _togglePanelAction.action != null)
        {
            _togglePanelAction.action.performed -= TogglePanel;
            _togglePanelAction.action.Disable();
        }
        if (_bgmSlider != null) _bgmSlider.onValueChanged.RemoveListener(OnBGMChanged);
        if (_seSlider != null) _seSlider.onValueChanged.RemoveListener(OnSEChanged);
        _bgmRegistration?.UnRegister();
        _seRegistration?.UnRegister();
        _bgmRegistration = null;
        _seRegistration = null;
        if (_ownsSettingsPause) ClosePanel();
        if (_preferencesLoaded) PlayerPrefs.Save();
//------ 私の担当範囲 BEGIN ------
    }

    void Start()
    {
//------ 私の担当範囲 END ------
        ClosePanel();
        // Read both saved values before enabling persistence in the Model callbacks.
        float bgm = PlayerPrefs.GetFloat("BGMVolume", _bgmModel.Volume.Value);
        float se = PlayerPrefs.GetFloat("SEVolume", _seModel.Volume.Value);
        _preferencesLoaded = true;
        this.SendCommand(new SetBGMVolumeCommand(bgm));
        this.SendCommand(new SetSEVolumeCommand(se));
//------ 私の担当範囲 BEGIN ------
    }
    

    public void TogglePanel(InputAction.CallbackContext ctx)
    {
        TogglePanel();
    }

    // UI Buttonから開閉する。
    public void TogglePanel()
    {
//------ 私の担当範囲 END ------
        if (_settingsPanel == null) return;
        if (!_settingsPanel.activeSelf && DialogueSkipInput.TrySkipCurrentDialogue()) return;
        SetPanelOpen(!_settingsPanel.activeSelf);
//------ 私の担当範囲 BEGIN ------
    }

    // タイトル画面などのUI Buttonから開く。
    public void OpenPanel()
    {
        SetPanelOpen(true);
    }

    // 戻るボタンから呼ぶ
    public void ClosePanel()
    {
//------ 私の担当範囲 END ------
        SetPanelOpen(false);
    }

    private static void ConfigureSlider(Slider slider)
    {
        if (slider == null) return;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
    }

    private void OnBGMChanged(float value) => this.SendCommand(new SetBGMVolumeCommand(value));
    private void OnSEChanged(float value) => this.SendCommand(new SetSEVolumeCommand(value));

    private void UpdateBGMUI(float value)
    {
        if (_bgmSlider != null) _bgmSlider.SetValueWithoutNotify(value);
        if (_preferencesLoaded) PlayerPrefs.SetFloat("BGMVolume", value);
//------ 私の担当範囲 BEGIN ------
    }

//------ 私の担当範囲 END ------
    private void UpdateSEUI(float value)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        if (_seSlider != null) _seSlider.SetValueWithoutNotify(value);
        if (_preferencesLoaded) PlayerPrefs.SetFloat("SEVolume", value);
    }

    private void SetPanelOpen(bool open)
    {
        if (_settingsPanel != null) _settingsPanel.SetActive(open);
        _ownsSettingsPause = open;
        this.SendCommand(new ChangePauseStatusCommand(open));
        if (!open && _preferencesLoaded) PlayerPrefs.Save();
    }
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
    public void ResetPlayer()
    {
        // The respawn Controller rejects full pause. Release only the menu's pause first.
        ClosePanel();
        this.SendCommand(new RequestPlayerRespawnCommand());
    }

//------ 私の担当範囲 BEGIN ------
    public void ReturnToTitle()
    {
        ClosePanel();
        GameArchitecture.Interface.SendCommand(new LoadSceneCommand("TitleScene"));
    }

//------ 私の担当範囲 END ------
    private void OnApplicationPause(bool paused)
    {
        if (paused && _preferencesLoaded) PlayerPrefs.Save();
//------ 私の担当範囲 BEGIN ------
    }
}
//------ 私の担当範囲 END ------
