// ============================================================
// 機能: 会話JSONからの時刻指定
// このファイルの役割: SetTimeを解析してModelのInitializeTimeへ渡す。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/ForConversation/Systems/ConversationSystem.cs
// 帰属行: 21 / 114（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using QFramework;
using UnityEngine;

public interface IConversationSystem : ISystem
{
    void StartConversation(TextAsset json, string entryTag, string heroineId);
    void StopConversation();
}

/*
この一見いらないようなコメントアウトされたDebug.Logこれは2025/10/10にて、発生したバグをかばやきという勇者が見事排除し、
その勇士を残すため後世に語り継がれる冪ものとして残された、実に名誉あるべき歴史の産物である。皆もたたえなさい。
蒲焼きさん太郎はうまいと,,,,まあ自分は好きではないけど、、、、   蒲焼さん太郎
*/
//------ 私の担当範囲 BEGIN ------

//------ 私の担当範囲 END ------
public class ConversationSystem : AbstractSystem, IConversationSystem
{
    protected override void OnInit() {}
    
    ConversationRunner _runner;

    public void StartConversation(TextAsset json, string entryTag, string heroineId)
    {
        var data = JsonUtility.FromJson<DialogueData>(json.text);
        var nodeId = json ? json.name : null;
        if (data?.sections == null || data.sections.Length == 0)
        {
            ConversationBus.End(heroineId);
            return;
        }

        var uiImpl = DialogueUIManager.Instance;
        if (!uiImpl) { ConversationBus.End(heroineId); return; }
        IDialogueUI ui = new DialogueUIFacade(uiImpl);
        
        var ports = new ConversationPorts
        {
            ForwardTime = minutes =>
            {
                if (minutes == 0) return;
                var obj = GameObject.Find("GameTimeController");
                var ctrl = obj ? obj.GetComponent<GameTimeController>() : null;
                if (ctrl) ctrl.ForwardTime(minutes);
            },
            AdvanceDayAndRefreshCalendar = () =>
            {
                var gtc = GameObject.Find("GameTimeController")?.GetComponent<GameTimeController>();
                var cal = GameArchitecture.Interface.GetModel<ICalendarModel>();
                var evs = GameArchitecture.Interface.GetModel<IEventNodeRegistryModel>();
                if (gtc != null && cal != null && evs != null)
                {
                    CalendarController.Instance.AdvanceDays();
//------ 私の担当範囲 BEGIN ------
                    gtc.InitializedTime(0,0);
//------ 私の担当範囲 END ------
                    evs.InitializeList(cal.CurrentDay.Value);
                }
            },
            SetCalendarEvent = (dayIndexZero, time, name, type) =>
            {
                CalendarController.Instance.SetEvent(dayIndexZero, time, name, type);
            },
            UpdateMemo = (key, word) =>
            {
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(word))
                    MemoManager.Instance.UpdateMemo(key, word);
            },
            MarkNodeCompleted = node =>
            {
                GameArchitecture.Interface.GetModel<INodeHistoryModel>()?.MarkCompleted(node);
            },
            AddAffinity = (id, delta) =>
            {
                GameArchitecture.Interface.GetModel<IStatsModel>()?.AddAffinity(id, delta);
            },
            AddTrust = (id, delta) =>
            {
                GameArchitecture.Interface.GetModel<IStatsModel>()?.AddTrust(id, delta);
            },
            AddYandere = (id, delta) =>
            {
                GameArchitecture.Interface.GetModel<IStatsModel>()?.AddYandere(id, delta);
//------ 私の担当範囲 BEGIN ------
            },
            //LandEater追加
            SetTime = setTime =>
            {
                if (int.TryParse(setTime.Substring(0, 2), out int hour))
                {
                    if (int.TryParse(setTime.Substring(3, 2), out int minute))
                    {
                        GameArchitecture.Interface.GetModel<IGameTimeModel>()?.InitializeTime(hour,minute);
                    }
                    else
                    {
                        Debug.Log("Minute Parse Error");
                    }
                }
                else
                {
                    Debug.Log("Hour Parse Error");
                }
//------ 私の担当範囲 END ------
            }
        };

        _runner = new ConversationRunner(ui, ports);
        ui.Clear(heroineId);
        _runner.Start(data, entryTag, heroineId, nodeId);
    }
    
    
    public void StopConversation()
    {
        _runner.Stop();
    }

}