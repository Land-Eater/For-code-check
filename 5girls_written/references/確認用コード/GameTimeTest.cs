// ============================================================
// 機能: 機能の確認用コードとデータ
// このファイルの役割: 時間操作の確認。
// 担当区分: 担当中心 / Land-Eater
// Git上の帰属に基づく区分です。設計・原著の単独制作を保証するものではありません。
// 元ファイル: Assets/Scripts/ForDebug/GameTimeTest.cs
// 帰属行: 24 / 24（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

public class GameTimeTest : MonoBehaviour, IController
{
    public IArchitecture GetArchitecture() => GameArchitecture.Interface;

    public IGameTimeModel _gameTimeModel;
    // Start is called before the first frame update
    void Start()
    {
        _gameTimeModel = this.GetModel<IGameTimeModel>();
        
        _gameTimeModel.InitializeTime(0,0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
