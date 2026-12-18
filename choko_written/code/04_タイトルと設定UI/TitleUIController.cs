// ============================================================
// 機能: タイトル・設定UIと設定値管理
// このファイルの役割: 最初に読む。入力イベントと設定更新の接続。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/TitleScripts/Controller/TitleUIController.cs
// 帰属行: 75 / 197（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using DG.Tweening;
using Manager;
//------ Land-Eater BEGIN (original lines 3-13) ------
using UnityEngine;
using UniRx;

public class TitleUIController : MonoBehaviour
{
    
    [SerializeField]private TitleUIView _titleUIView; //Unity上で、TitleUIをアタッチ
    private TitleUIModel _titleUIModel;
    
    [SerializeField] private UserDataModel _userDataModel;//Assets/Resources/SO にある "UserData" をアタッチ

//------ Land-Eater END ------
    [SerializeField, Tooltip("メインパネルのセレクションをアタッチ")] private UISelectionRoot _mainMenuSelection;
    [SerializeField, Tooltip("設定パネルのセレクションをアタッチ")] private UISelectionRoot _settingsSelection;
    [SerializeField, Tooltip("クレジットパネルのセレクションをアタッチ")] private UISelectionRoot _creditSelection;

    [SerializeField] private TitleAnimationController _animationController;

    private bool _isStarting;
    private bool _hasStartedTransition;

//------ Land-Eater BEGIN (original lines 23-26) ------
    private void Awake()
    {
        _titleUIModel = new TitleUIModel();//Modelの作成
        
//------ Land-Eater END ------
        //各Buttonの設定
//------ Land-Eater BEGIN (original lines 28-31) ------
        _titleUIView.BindStart(OnClickStartButton);
        _titleUIView.BindQuit(OnClickQuitButton);
        _titleUIView.BindSettings(OnClickSettingsButton);
        _titleUIView.BindQuitPanel(OnClickQuitPanelButton);
//------ Land-Eater END ------

        _titleUIView.BindCredit(OnClickCreditButton);
        _titleUIView.BindCreditQuitPanel(OnClickCreditQuitButton);
//------ Land-Eater BEGIN (original lines 35-36) ------
        
        //各Sliderの設定
//------ Land-Eater END ------
        _titleUIView.BindMasterVolumeSlider(OnMasterVolumeChanged);
//------ Land-Eater BEGIN (original lines 38-41) ------
        _titleUIView.BindBGMSlider(OnBGMChanged);
        _titleUIView.BindSESlider(OnSEChanged);
        
        //各値のSubscribe設定
//------ Land-Eater END ------
        if (_animationController != null)
        {
            _animationController.WakeUpCompleted += OnWakeUpCompleted;
        }
        _userDataModel.MasterVolume.Subscribe(value =>
//------ Land-Eater BEGIN (original lines 47-47) ------
            {
//------ Land-Eater END ------
                _titleUIView.SetMasterVolumeSlider(value);
//------ Land-Eater BEGIN (original lines 49-61) ------
            }).AddTo(this);

        _userDataModel.BgmVolume.Subscribe(value =>
            {
                _titleUIView.SetBGMSlider(value);
            }).AddTo(this);

        _userDataModel.SeVolume.Subscribe(value =>
            {
                _titleUIView.SetSeSlider(value);
            }).AddTo(this);
        
        //初期化
//------ Land-Eater END ------
        _titleUIView.SetMasterVolumeSlider(_userDataModel.MasterVolume.Value);
//------ Land-Eater BEGIN (original lines 63-64) ------
        _titleUIView.SetBGMSlider(_userDataModel.BgmVolume.Value);
        _titleUIView.SetSeSlider(_userDataModel.SeVolume.Value);
//------ Land-Eater END ------

        // 選択を初期化
        _mainMenuSelection.SelectDefault();

        // Sleepをアニメーションさせる。
        _animationController?.SetSleep();
    }

    private void OnDestroy()
    {
        if (_animationController != null)
        {
            _animationController.WakeUpCompleted -= OnWakeUpCompleted;
        }
//------ Land-Eater BEGIN (original lines 79-82) ------
    }

    private void OnClickStartButton()
    {
//------ Land-Eater END ------
        if (_hasStartedTransition) return;

        if (_isStarting)
        {
            if (_animationController != null)
            {
                _animationController.ForceCompleteWakeUp();
            }
            else
            {
                OnWakeUpCompleted();
            }
            return;
        }

        _isStarting = true;
        _titleUIView.SetMainMenuInteractable(start: true, settings: false, quit: false);
        _titleUIView.SelectStartButton();

        if (_animationController == null || !_animationController.SetWakeUp())
        {
            OnWakeUpCompleted();
        }
    }

    private void OnWakeUpCompleted()
    {
        if (_hasStartedTransition) return;

        _hasStartedTransition = true;
        AudioManager.I?.PlaySe(SeId.CacaoBreak);
        GameFlowManager.I.StartNewGameFromTitle();
//------ Land-Eater BEGIN (original lines 115-119) ------
    }

    private void OnClickQuitButton()
    {
        //ここにゲーム終了処理
//------ Land-Eater END ------
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; //ゲームプレイ終了
        #else
            Application.Quit(); //ゲームプレイ終了
        #endif
//------ Land-Eater BEGIN (original lines 125-129) ------
    }

    private void OnClickSettingsButton()
    {
        _titleUIModel.OpenSettingPanel();
//------ Land-Eater END ------
        Tween tween = _titleUIView.Show();
        if (tween != null)
        {
            tween.OnComplete(_settingsSelection.SelectDefault);
        }
        else
        {
            _settingsSelection.SelectDefault();
        }
//------ Land-Eater BEGIN (original lines 139-143) ------
    }

    private void OnClickQuitPanelButton()
    {
        _titleUIModel.CloseSettingPanel();
//------ Land-Eater END ------
        Tween tween = _titleUIView.Hide();
        if (tween != null)
        {
            tween.OnComplete(_mainMenuSelection.SelectDefault);
        }
        else
        {
            _mainMenuSelection.SelectDefault();
        }
//------ Land-Eater BEGIN (original lines 153-154) ------
    }

//------ Land-Eater END ------
    private void OnClickCreditButton()
    {
        _titleUIModel.OpenCreditPanel();
        Tween tween = _titleUIView.ShowCredit();
        if (tween != null)
        {
            tween.OnComplete(_creditSelection.SelectDefault);
        }
        else
        {
            _creditSelection.SelectDefault();
        }
    }

    private void OnClickCreditQuitButton()
    {
        _titleUIModel.CloseCreditPanel();
        Tween tween = _titleUIView.HideCredit();
        if (tween != null)
        {
            tween.OnComplete(_mainMenuSelection.SelectDefault);
        }
        else
        {
            _mainMenuSelection.SelectDefault();
        }
    }

    private void OnMasterVolumeChanged(float value)
//------ Land-Eater BEGIN (original lines 184-184) ------
    {
//------ Land-Eater END ------
        _userDataModel.SetMasterVolume((int)value);
//------ Land-Eater BEGIN (original lines 186-197) ------
    }

    private void OnBGMChanged(float volume)
    {
        _userDataModel.SetBGMVolume((int)volume);
    }

    private void OnSEChanged(float volume)
    {
        _userDataModel.SetSEVolume((int)volume);
    }
}
//------ Land-Eater END ------
