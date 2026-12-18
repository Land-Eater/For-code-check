// ============================================================
// 機能: 機能の確認用コードとデータ
// このファイルの役割: 時刻とイベント発火の確認。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/ForDebug/FireTimeTest.cs
// 帰属行: 44 / 48（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

public class FireTimeTest : MonoBehaviour, IController//ゲーム全体を管理するマネージャーのプロトタイプ
{
    private GameObject _testController;// in GameTimeController
    public GameTimeController _GameTimeController;// 上に同じく(コンポーネント)
    public IEventNodeRegistryModel _testNodeRegistryModel;// in NodeRegistryModel
    public ICalendarModel _testCalendarModel;// in CalendarModel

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
    }

    // Update is called once per frame
    void Update()//テストのためにアップデートのInput.KeyCodeで実行
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            _GameTimeController.ForwardTime(1);//時間を1分進める
            //Jsonからも時間進め
        }

        if (Input.GetKeyDown(KeyCode.D))//日付を進める処理を擬似再現
        {
            _GameTimeController.InitializedTime(0,0);//日付を変える際の時間
            _testCalendarModel.AdvanceDays();//カレンダーのCurrentDay(ゲーム内の現在の日数)を進める
            _testNodeRegistryModel.InitializeList(_testCalendarModel.CurrentDay.Value);//日付の変える際のその日のイベントリストの初期化
        }
    }
}
