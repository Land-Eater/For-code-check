// ============================================================
// 機能: タイトルボタン・設定画面とポーズの接続
// このファイルの役割: OnEnable・UpdatePauseで状態購読と時間への反映を確認。本人の残存行は少ない。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 42 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/SettingMenu/PauseManager.cs
// 帰属行: 19 / 61（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
//------ 私の担当範囲 BEGIN ------
using QFramework;
//------ 私の担当範囲 END ------
using UnityEngine;
//------ 私の担当範囲 BEGIN ------

public class PauseManager : MonoBehaviour
{
//------ 私の担当範囲 END ------
    // 停止状態を保持するモデルと、状態変更の購読。
//------ 私の担当範囲 BEGIN ------
    private PauseModel _model;
//------ 私の担当範囲 END ------
    private IUnRegister _pauseRegistration;

    // プレイヤー操作を受け付けられるか。
    public static bool CanPlayerInput =>
        GameArchitecture.Interface.GetModel<PauseModel>().CanPlayerInput;

    // 現在の状態（通常・入力のみ停止・完全停止）。
    public static PauseMode CurrentMode =>
        GameArchitecture.Interface.GetModel<PauseModel>().CurrentMode;

    // 指定した理由でゲーム全体を停止する。
    public static void RequestFullPause(PauseReason reason)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        GameArchitecture.Interface.GetModel<PauseModel>().RequestFullPause(reason);
    }
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
    // 指定した理由の完全停止だけを解除する。
    public static void ReleaseFullPause(PauseReason reason)
    {
        GameArchitecture.Interface.GetModel<PauseModel>().ReleaseFullPause(reason);
    }

    // 時間を止めず、プレイヤー操作だけを停止する（会話用など）。
    public static void RequestPlayerInputPause(PauseReason reason)
    {
        GameArchitecture.Interface.GetModel<PauseModel>().RequestPlayerInputPause(reason);
    }
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
    // 指定した理由の入力停止だけを解除し、他の停止理由は維持する。
    public static void ReleasePlayerInputPause(PauseReason reason)
    {
        GameArchitecture.Interface.GetModel<PauseModel>().ReleasePlayerInputPause(reason);
//------ 私の担当範囲 BEGIN ------
    }

//------ 私の担当範囲 END ------
    // 完全停止状態の監視を開始し、現在の状態も反映する。
    private void OnEnable()
//------ 私の担当範囲 BEGIN ------
    {
        _model = GameArchitecture.Interface.GetModel<PauseModel>();
//------ 私の担当範囲 END ------
        _pauseRegistration = _model.IsPaused.RegisterWithInitValue(UpdatePause);
//------ 私の担当範囲 BEGIN ------
    }

//------ 私の担当範囲 END ------
    // 無効化時に状態変更の監視を解除する。
    private void OnDisable()
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        _pauseRegistration?.UnRegister();
        _pauseRegistration = null;
//------ 私の担当範囲 BEGIN ------
    }
//------ 私の担当範囲 END ------

    // 完全停止時は時間を止め、解除時は通常速度へ戻す。
    private static void UpdatePause(bool isPaused)
//------ 私の担当範囲 BEGIN ------
    {
//------ 私の担当範囲 END ------
        Time.timeScale = isPaused ? 0f : 1f;
//------ 私の担当範囲 BEGIN ------
    }
}
//------ 私の担当範囲 END ------
