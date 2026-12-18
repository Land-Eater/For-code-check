// ============================================================
// 機能: タイトル・設定UIと設定値管理
// このファイルの役割: 音量・ミュート状態・アラザン数の共通データ。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/UserData/UserDataModel.cs
// 帰属行: 42 / 62（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;
using UniRx;

[CreateAssetMenu(fileName = "UserData", menuName = "UserData/UserData")]
public class UserDataModel : ScriptableObject
{
    private readonly ReactiveProperty<int> _masterVolume = new ReactiveProperty<int>(50);
    private readonly ReactiveProperty<int> _bgmVolume = new ReactiveProperty<int>(50);
    private readonly ReactiveProperty<int> _seVolume = new ReactiveProperty<int>(50);
    private readonly ReactiveProperty<bool> _isMute = new ReactiveProperty<bool>(false);
    private readonly ReactiveProperty<int> _numOfSliverDragees = new ReactiveProperty<int>(0);
    private readonly ReactiveProperty<bool> _showMillisecondTimer = new(false);
    
    public IReadOnlyReactiveProperty<int> MasterVolume => _masterVolume;
    public IReadOnlyReactiveProperty<int> BgmVolume => _bgmVolume;
    public IReadOnlyReactiveProperty<int> SeVolume => _seVolume;
    public IReadOnlyReactiveProperty<bool> IsMute => _isMute;
    public IReadOnlyReactiveProperty<int> NumOfSliverDragees => _numOfSliverDragees;
    public IReadOnlyReactiveProperty<bool> ShowMillisecondTimer => _showMillisecondTimer;

    private const int _maxValue = 100;
    private const int _minValue = 0;
    
    public int ClampMasterVolume()
        => Mathf.Clamp(_masterVolume.Value, _minValue, _maxValue);
    
    public int ClampBGMVolume()
        => Mathf.Clamp(_bgmVolume.Value, _minValue, _maxValue);
    
    public int ClampSEVolume() 
        => Mathf.Clamp(_seVolume.Value, _minValue, _maxValue);

    public void SetMasterVolume(int newValue)
    {
        _masterVolume.Value = Mathf.Clamp(newValue, _minValue, _maxValue);
    }

    public void SetBGMVolume(int newValue)
    {
        _bgmVolume.Value = Mathf.Clamp(newValue, _minValue, _maxValue);
    }

    public void SetSEVolume(int newValue)
    {
        _seVolume.Value = Mathf.Clamp(newValue, _minValue, _maxValue);
    }

    public void SetIsMute(bool newValue)
    {
        _isMute.Value = newValue;
    }

    public void SetNumOfSliverDragees(int newvalue)
    {
        _numOfSliverDragees.Value = newvalue;
    }

    public void SetShowMillisecondTImer(bool newValue)
    {
        _showMillisecondTimer.Value = newValue;
    }
}
