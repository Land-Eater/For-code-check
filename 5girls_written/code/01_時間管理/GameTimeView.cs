// ============================================================
// 機能: ゲーム内の時間管理
// このファイルの役割: OnEnable、OnTimeChangedで時刻の購読・表示を確認。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Views/GameTimeView.cs
// 帰属行: 39 / 50（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using TMPro;

public class GameTimeView : MonoBehaviour, IController
{
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;

    private IGameTimeModel _gameTimeModel;
    private ICalendarModel _calendarModel;
    private IUnRegister _timeUnregister;

    [SerializeField] private TextMeshProUGUI timeText;

    private int _timeTextDate;

    void OnEnable()
    {
        _gameTimeModel = this.GetModel<IGameTimeModel>();
        _calendarModel = this.GetModel<ICalendarModel>();
        _timeUnregister = _gameTimeModel.Time.Register(OnTimeChanged);
        AddToTimeText(_gameTimeModel.Time.Value);
        
        /*
        timeText.text = "### TEST ###";
        timeText.color = Color.red;
        */
    }

    void OnDisable()
    {
        _timeUnregister?.UnRegister();
        _timeUnregister = null;
    }

    private void OnTimeChanged(string newTime)
    {
        Debug.Log(newTime);
        AddToTimeText(newTime);
        this.SendCommand(new CompareTimeCmd(timeText.text));
    }

    private void AddToTimeText(string time)
    {
        timeText.text = time + " 8/" + _calendarModel.CurrentDay;
    }
}
