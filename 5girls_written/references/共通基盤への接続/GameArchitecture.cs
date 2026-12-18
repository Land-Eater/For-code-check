// ============================================================
// 機能: 既存基盤への接続と日付の保存
// このファイルの役割: Model等の登録・接続に関する追加。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/GameArchitecture.cs
// 帰属行: 7 / 43（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using QFramework;

public class GameArchitecture : Architecture<GameArchitecture>
{
    protected override void Init()
    {
        // ===== Models =====
        //ヒロインの定義辞書（Resources下のHeroineProfileを自動発見）
        this.RegisterModel<ICharacterRegistryModel>(new CharacterRegistryModel());
        //ヒロインの数値（好感/信頼/ヤンデレ）
        this.RegisterModel<IStatsModel>(new StatsModel());
        //Playerの数値（HP/MaxHP/眠気/ストレス/及びそれらに影響を与えるメソッド）
        this.RegisterModel<IPlayerStatusModel>(new PlayerStatusModel());
        //Memoに保存された単語を格納
        this.RegisterModel<IMemoModel>(new MemoModel());
        
        this.RegisterModel<IEventGraphModel>(new EventGraphModel());
        this.RegisterSystem<IConversationSystem>(new ConversationSystem());
        this.RegisterSystem<INodeSequenceSystem>(new NodeSequenceSystem());
        this.RegisterModel<IRineChatModel>(new RineChatModel());
        
        //再生が完了したNodeを格納
        this.RegisterModel<INodeHistoryModel>(new NodeHistoryModel());

        // その他のシステム、コマンドの登録など
        
//------ 私の担当範囲 BEGIN ------
        //カレンダー関連のモデル
//------ 私の担当範囲 END ------
        this.RegisterModel<ICalendarModel>(new CalendarModel());
//------ 私の担当範囲 BEGIN ------
        
        //時間管理システム関連
        this.RegisterModel<IGameTimeModel>(new GameTimeModel());
//------ 私の担当範囲 END ------
        
        //ConversationLog
        this.RegisterSystem<ConversationLogSystem>(new ConversationLogSystem());
        this.RegisterModel<ConversationLogModel>(new ConversationLogModel());
//------ 私の担当範囲 BEGIN ------
        
        //Event Nodeを管理するモデル
        this.RegisterModel<IEventNodeRegistryModel>(new EventNodeRegistryModel());
//------ 私の担当範囲 END ------
    }

}
