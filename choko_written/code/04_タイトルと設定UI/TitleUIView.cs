// ============================================================
// 機能: タイトル・設定UIと設定値管理
// このファイルの役割: ボタンとスライダーの参照・表示更新。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/TitleScripts/View/TitleUIView.cs
// 帰属行: 45 / 161（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

//------ Land-Eater BEGIN (original lines 1-1) ------
using System;
//------ Land-Eater END ------
using DG.Tweening;
//------ Land-Eater BEGIN (original lines 3-6) ------
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

//------ Land-Eater END ------
public class TitleUIView : SlidePanelBase
//------ Land-Eater BEGIN (original lines 8-14) ------
{
    [SerializeField] private Button _startButton; //スタートボタン、UnityのInspectorでアタッチ
    [SerializeField] private Button _quitButton; //Quitボタン、Unityの(ry
    [SerializeField] private Button _settingsButton;//Settingボタン、Unityの(ry
    [SerializeField] private GameObject _settingsPanel;//Settingボタン、Unityの(ry
    [SerializeField] private Button _quitPanelButton;//(ry
    [SerializeField] private GameObject _textToggleButton;//Setting内のtoggleButton、Unityの(ry
//------ Land-Eater END ------
    [SerializeField] private GameObject _millisecondTimerToggleButton;
//------ Land-Eater BEGIN (original lines 16-16) ------

//------ Land-Eater END ------
    [SerializeField] private Slider _masterVolumeSlider;//setting内のvolumeSlider、Unityの(ry
//------ Land-Eater BEGIN (original lines 18-19) ------
    [SerializeField] private Slider _bgmSlider;//(ry
    [SerializeField] private Slider _seSlider;//(ry
//------ Land-Eater END ------

    [Header("Credit関係")]
    [SerializeField] private Button _creditButton;
    [SerializeField] private GameObject _creditPanel;
    [SerializeField] private Button _creditQuitPanelButton;
    private RectTransform _creditPanelRect;
    private Vector2 _creditDefaultPosition;
    private Tween _creditCurrentTween;
//------ Land-Eater BEGIN (original lines 28-37) ------
    
    //各ボタンが押された時の呼び出し関数設定
    public void BindStart(Action action)
        => _startButton.onClick.AddListener(() => action());
    public void BindQuit(Action action)
        => _quitButton.onClick.AddListener(() => action());
    public void BindSettings(Action action)
        => _settingsButton.onClick.AddListener(() => action());
    public void BindQuitPanel(Action action)
        => _quitPanelButton.onClick.AddListener(() => action());
//------ Land-Eater END ------

    public void BindCredit(Action action)
        => _creditButton.onClick.AddListener(() => action());
    public void BindCreditQuitPanel(Action action)
        => _creditQuitPanelButton.onClick.AddListener(() => action());
//------ Land-Eater BEGIN (original lines 43-43) ------
    
//------ Land-Eater END ------
    public void BindMasterVolumeSlider(Action<float> action)
        => _masterVolumeSlider.onValueChanged.AddListener(value => action(value));
//------ Land-Eater BEGIN (original lines 46-56) ------
    
    public void BindBGMSlider(Action<float> action)
        => _bgmSlider.onValueChanged.AddListener(value => action(value));

    public void BindSESlider(Action<float> action)
        => _seSlider.onValueChanged.AddListener(value => action(value));


    public void SetSettingPanelVisible(bool visible)
        => _settingsPanel.SetActive(visible);
    
//------ Land-Eater END ------
    public void SetMasterVolumeSlider(float volume)
        => _masterVolumeSlider.SetValueWithoutNotify(volume);
//------ Land-Eater BEGIN (original lines 59-65) ------

    public void SetBGMSlider(float volume)
        => _bgmSlider.SetValueWithoutNotify(volume);
    
    public void SetSeSlider(float volume)
        => _seSlider.SetValueWithoutNotify(volume);

//------ Land-Eater END ------
    public void SetMainMenuInteractable(bool start, bool settings, bool quit)
    {
        _startButton.interactable = start;
        _settingsButton.interactable = settings;
        _quitButton.interactable = quit;
    }

    public void SelectStartButton()
    {
        if (EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(_startButton.gameObject);
    }

    protected override void Awake()
    {
        base.Awake();

        if (_creditPanel != null)
        {
            _creditPanelRect = _creditPanel.GetComponent<RectTransform>();
            if (_creditPanelRect != null)
            {
                _creditDefaultPosition = _creditPanelRect.anchoredPosition;
            }
        }
        HideCreditImmediate();
    }

    public Tween ShowCredit()
    {
        if (_creditCurrentTween != null) _creditCurrentTween.Kill();

        if (_creditPanel != null && _creditPanelRect != null)
        {
            if (_sound)
            {
                AudioManager.I.PlaySe(_isOverride ? _overridedOpenSe : SeId.PanelOpen);
            }
            
            _creditPanel.SetActive(true);
            
            // 上に移動
            _creditPanelRect.anchoredPosition = _creditDefaultPosition + new Vector2(0, _hiddenOffsetY);

            // default positionに移動
            _creditCurrentTween = _creditPanelRect.DOAnchorPos(_creditDefaultPosition, _slideDuration)
                .SetEase(Ease.OutQuart);
            
            return _creditCurrentTween;
        }

        return null;
    }

    public Tween HideCredit()
    {
        if (_creditCurrentTween != null) _creditCurrentTween.Kill();

        if (_creditPanel != null && _creditPanelRect != null)
        {
            if (_sound)
            {
                AudioManager.I.PlaySe(_isOverride ? _overridedCloseSe : SeId.PanelClose);
            }

            Vector2 targetPos = _creditDefaultPosition + new Vector2(0, _hiddenOffsetY);
            
            _creditCurrentTween = _creditPanelRect.DOAnchorPos(targetPos, _slideDuration)
                .SetEase(Ease.InQuart)
                .OnComplete(() => _creditPanel.SetActive(false));

            return _currentTween;
        }
        else if (_creditPanel != null)
        {
            _creditPanel.SetActive(false);
        }

        return null;
    }

    public void HideCreditImmediate()
    {
        if (_creditCurrentTween != null) _creditCurrentTween.Kill();

        if (_creditPanel != null && _creditPanelRect != null)
        {
            _creditPanelRect.anchoredPosition = _creditDefaultPosition + new Vector2(0, _hiddenOffsetY);
            _creditPanel.SetActive(false);
        }
        else if (_creditPanel != null)
        {
            _creditPanel.SetActive(false);
        }
    }
//------ Land-Eater BEGIN (original lines 161-161) ------
}
//------ Land-Eater END ------
