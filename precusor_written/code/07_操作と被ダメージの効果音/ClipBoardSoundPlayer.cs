// ============================================================
// 機能: 状態が確定した後の効果音通知
// このファイルの役割: OnCopied・OnPastedで成功した操作だけをSEへ通知。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/ClipBoard/ClipBoardSoundPlayer.cs
// 帰属行: 66 / 66（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 補足: コピー検出(-M -C -C)では帰属行が60/66（担当中心）へ変化します。基本集計は-Mです。独自性は断定しません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using QFramework;
using QFrameworks.SE;
using UnityEngine;

public readonly struct ClipBoardCopiedEvent
{
}

public readonly struct ClipBoardPastedEvent
{
}

/// <summary>
/// Plays feedback sounds only after clipboard operations have succeeded.
/// The listener is created automatically, so scenes and prefabs need no component changes.
/// </summary>
public sealed class ClipBoardSoundPlayer : MonoBehaviour, IController
{
    private const string CopySoundId = "Copy";
    private const string PasteSoundId = "Paste";

    private IUnRegister _copyRegistration;
    private IUnRegister _pasteRegistration;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void CreateRuntimeInstance()
    {
        if (FindAnyObjectByType<ClipBoardSoundPlayer>() != null)
        {
            return;
        }

        var instance = new GameObject(nameof(ClipBoardSoundPlayer));
        DontDestroyOnLoad(instance);
        instance.AddComponent<ClipBoardSoundPlayer>();
    }

    private void Awake()
    {
        _copyRegistration = this.RegisterEvent<ClipBoardCopiedEvent>(OnCopied);
        _pasteRegistration = this.RegisterEvent<ClipBoardPastedEvent>(OnPasted);
    }

    private void OnDestroy()
    {
        _copyRegistration?.UnRegister();
        _copyRegistration = null;
        _pasteRegistration?.UnRegister();
        _pasteRegistration = null;
    }

    private void OnCopied(ClipBoardCopiedEvent copiedEvent)
    {
        this.SendCommand(new PlaySoundCommand(CopySoundId));
    }

    private void OnPasted(ClipBoardPastedEvent pastedEvent)
    {
        this.SendCommand(new PlaySoundCommand(PasteSoundId));
    }

    public IArchitecture GetArchitecture()
    {
        return GameArchitecture.Interface;
    }
}
