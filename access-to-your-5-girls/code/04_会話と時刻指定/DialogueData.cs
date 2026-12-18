// ============================================================
// 機能: 会話JSONからの時刻指定
// このファイルの役割: 最初に読む。setTimeと時間進行用のデータ項目。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/ForConversation/DialogueData.cs
// 帰属行: 7 / 127（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine.Serialization;
using UnityEngine.UIElements.Experimental;

[Serializable] public class DialogueData
{
    public DialogueSection[] sections;
    public string nextNodeIdOnEnd; 
}

[Serializable] public class ConditionDef
{
    // 評価タイプ:
    // "Memo.Contains", "AffinityAtLeast", "HPAtLeast", "NodeCompleted"
    public string type;

    // オプション: 対象ID（例：ヒロインID"A"）
    public string id;

    // 文字/数値: 片方だけ使う。typeに応じて参照
    public string value;
    public float fvalue = 0;
}

[Serializable] public class DialogueSection
{
    public string tag;
    public bool isSave;
    public string backGroundId;
    public string uiStyle;           // rineかどうかの判別
    public string heroineId;         // セクションのデフォルト対象ヒロイン
    public string startAt;           // セクション開始時刻
    public DialogueLine[] lines;
    public DialogueChoice[] choices;
    public bool disableRandom;
//------ 私の担当範囲 BEGIN ------
    public int forwardTimes = 0;// LandEater　追加しました
    public string setTime = null;//LandEater 追加しました 11/5
//------ 私の担当範囲 END ------
    public float  choiceTimerSec = 0f; // 0以下/未記載はタイマー無し
    public string timeoutTag;          // 時間切れ遷移先 ("END" 可)
    public string choiceTimerFor;      // タイマー対象のヒロインID
}

[Serializable] public class DialogueLine
{
    public string appear;
    public string disappear;
    public string speaker;
    public string text;
    public CharacterImage[]  characterImages;
    public DialogueSe se;
    public UpDataMemo upDataMemo;
    public CalendarEventData calendarEventData;
    public bool isAdvanceDay = false;
    public bool load;
    public bool clear;
    public bool title;
    public bool allRineCardVisible;
    
    public string at;    
    public string kind;

    public BGMData bgmData = null;
    
    public string nextTag;
    // 進行ガード用
    public bool gate = false;
    public List<ConditionDef> requirements;
    public string blockMessage; 
}

[Serializable] public class BGMData
{
    public string id;
    
    public string volume;
    public bool pause;
    public bool unpause;
}

[Serializable] public class CharacterImage
{
    public string character;
    public int imageId;
}


[Serializable] public class CalendarEventData
{
    public int day;
    public string time;
    public string eventName;
    public int type; //0-4:heroin, 5:バイト
}
[Serializable] public class UpDataMemo
{
    public string key;
    public string word;    
}

[Serializable] public class DialogueSe
{
    public int seId;
    public float volume;
}

[Serializable] public class DialogueChoice
{
    public string text;
    public DialogueEffect[] effects;
    public bool isLie;
    public string next;                    // "END" or 次のtag
    public string nextNodeIdOnEnd;
}

[Serializable] public class DialogueEffect
{
    public int type;  // 例: 0:好感度, 1:信頼度, 2:ヤンデレ度 
    public string id;
    public int delta;
}

//------ 私の担当範囲 BEGIN ------
[Serializable] public class DialogueForwardTime // LandEater 追加しました
{
    public int forwardTime; // 進める時間
}

//------ 私の担当範囲 END ------
