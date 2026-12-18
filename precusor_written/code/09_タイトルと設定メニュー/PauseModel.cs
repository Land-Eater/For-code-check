// ============================================================
// 機能: タイトルボタン・設定画面とポーズの接続
// このファイルの役割: SetIsPausedとIsPausedで基本の公開口を確認。集約処理の多くは他作者。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 78 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/SettingMenu/PauseModel.cs
// 帰属行: 14 / 92（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections.Generic;
//------ 私の担当範囲 BEGIN ------
using QFramework;

public class PauseModel : AbstractModel
{
//------ 私の担当範囲 END ------
    private readonly BindableProperty<bool> _isPaused = new BindableProperty<bool>(false);
    private readonly BindableProperty<bool> _isPlayerInputPaused = new BindableProperty<bool>(false);
    private readonly HashSet<PauseReason> _fullPauseReasons = new HashSet<PauseReason>();
    private readonly HashSet<PauseReason> _playerInputPauseReasons = new HashSet<PauseReason>();

//------ 私の担当範囲 BEGIN ------
    public IBindableProperty<bool> IsPaused => _isPaused;
//------ 私の担当範囲 END ------
    public IBindableProperty<bool> IsPlayerInputPaused => _isPlayerInputPaused;
    public bool CanPlayerInput => !_isPaused.Value && !_isPlayerInputPaused.Value;

    public PauseMode CurrentMode
    {
        get
        {
            if (_isPaused.Value)
            {
                return PauseMode.FullPause;
            }

            return _isPlayerInputPaused.Value
                ? PauseMode.PlayerInputOnly
                : PauseMode.None;
        }
    }
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
    // Compatibility for the camera branch's existing callers.
    public bool CanAcceptPlayerInput => CanPlayerInput;

//------ 私の担当範囲 BEGIN ------
    protected override void OnInit()
    {
    }

//------ 私の担当範囲 END ------
    // 既存のSettingsMenu用API。従来どおり完全Pauseを切り替える。
//------ 私の担当範囲 BEGIN ------
    public void SetIsPaused(bool value)
    {
//------ 私の担当範囲 END ------
        if (value)
        {
            RequestFullPause(PauseReason.SettingsMenu);
        }
        else
        {
            ReleaseFullPause(PauseReason.SettingsMenu);
        }
    }

    public void RequestFullPause(PauseReason reason)
    {
        if (_fullPauseReasons.Add(reason))
        {
            UpdateState();
        }
    }

    public void ReleaseFullPause(PauseReason reason)
    {
        if (_fullPauseReasons.Remove(reason))
        {
            UpdateState();
        }
    }

    public void RequestPlayerInputPause(PauseReason reason)
    {
        if (_playerInputPauseReasons.Add(reason))
        {
            UpdateState();
        }
    }

    public void ReleasePlayerInputPause(PauseReason reason)
    {
        if (_playerInputPauseReasons.Remove(reason))
        {
            UpdateState();
        }
    }

    private void UpdateState()
    {
        _isPaused.Value = _fullPauseReasons.Count > 0;
        _isPlayerInputPaused.Value = _playerInputPauseReasons.Count > 0;
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------

    public void SetPlayerInputPaused(bool value)
    {
        _isPlayerInputPaused.Value = value;
    }
//------ 私の担当範囲 BEGIN ------
}
//------ 私の担当範囲 END ------
