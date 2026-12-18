// ============================================================
// 機能: 機能の確認用コードとデータ
// このファイルの役割: 日付・時刻に関する確認。
// 担当区分: 担当中心 / Land-Eater
// Git上の帰属に基づく区分です。設計・原著の単独制作を保証するものではありません。
// 元ファイル: Assets/Scripts/ForDebug/NotFireEventDebugger.cs
// 帰属行: 51 / 51（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

public class NotFireEventDebugger : MonoBehaviour, IController
{
    private GameObject _testController;// in GameTimeController
    public GameTimeController _GameTimeController;// 上に同じく(コンポーネント)
    public IEventNodeRegistryModel _testNodeRegistryModel;// in NodeRegistryModel
    public ICalendarModel _testCalendarModel;// in CalendarModel
    public IGameTimeModel _gameTimeModel;
    
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;
    
    // Start is called before the first frame update
    void Start()
    {
        _testController = GameObject.Find("GameTimeController");//シーン上から取得
        if (_testController != null)
        {
            _GameTimeController = _testController.GetComponent<GameTimeController>();
        }

        _testNodeRegistryModel = this.GetModel<IEventNodeRegistryModel>();//アーキテクチャから取得
        if (_testNodeRegistryModel == null)
        {
            Debug.Log("The registryModel is null!!!!!");
        }

        _testCalendarModel = this.GetModel<ICalendarModel>();//同じくアーキテクチャから取得
        
        _gameTimeModel = this.GetModel<IGameTimeModel>();

        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            //Debug.Log(_gameTimeModel.GameTimeCurrentDay.Value);
        }

        if (Input.GetKeyDown(KeyCode.O))
        {
            Debug.Log(_testCalendarModel.CurrentDay.Value);
        }
    }
}
