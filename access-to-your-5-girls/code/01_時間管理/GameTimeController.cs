// ============================================================
// 機能: ゲーム内の時間管理
// このファイルの役割: 時間操作をModelへ渡す公開メソッド。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Controllers/GameTimeController.cs
// 帰属行: 64 / 66（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

public class GameTimeController : MonoBehaviour, IController
{
    private IGameTimeModel _gameTimeModel;
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;
    // Start is called before the first frame update
    void Awake()
    {
        _gameTimeModel = this.GetModel<IGameTimeModel>();
        
        //_gameTimeModel.SetMinute(2);
    }

    // Update is called once per frame
    void Update()
    {
        /*
        if (Input.GetKeyDown(KeyCode.A))
        {
            _gameTimeModel.ForwardTime();
        }

        if (Input.GetKeyDown(KeyCode.D))
        {
            _gameTimeModel.RollBackTime(1);
        }
        */
    }

    public void SetMinute(int minute)//分セット関数
    {
        _gameTimeModel.SetMinute(minute);
    }

    public void SetHour(int hour)
    {
        _gameTimeModel.SetHour(hour);
    }

    public void ToStringFormat()
    {
        _gameTimeModel.ToStringFormat();
        Debug.Log(_gameTimeModel.ToString());
    }

    public void ForwardTime()
    {
        _gameTimeModel.ForwardTime();
    }

    public void ForwardTime(int minutes)
    {
        _gameTimeModel.ForwardTime(minutes);
        Debug.Log("Forward time");
    }
    

    public void InitializedTime(int hour, int minute)
    {
        _gameTimeModel.InitializeTime(hour, minute);
    }
}
