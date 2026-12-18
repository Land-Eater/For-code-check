// ============================================================
// 機能: 会話JSONからの時刻指定
// このファイルの役割: 会話セクションからSetTimeを通知する3行。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/ForConversation/Systems/ConversationRunner.cs
// 帰属行: 3 / 440（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using QFramework;
using UnityEngine;
using System.Linq;
using System.Collections;
using ForConversation.Views;
using UnityEngine.SceneManagement;

public interface IConversationRunner
{
    void Start(DialogueData data, string entryTag, string defaultHeroineId, string nodeId);
}

/// <summary>
/// 会話進行の本体。UIは IDialogueUI のみ参照
/// </summary>
public sealed class ConversationRunner : IConversationRunner
{
    private readonly IDialogueUI ui;
    private readonly ConversationPorts ports;

    //Load時に安全に終了するために
    Coroutine _runCoroutine;

    public ConversationRunner(IDialogueUI ui, ConversationPorts ports)
    {
        this.ui = ui;
        this.ports = ports;
    }

    public void Start(DialogueData data, string entryTag, string defaultHeroineId, string nodeId)
    {
        _runCoroutine = ui.RunCoroutine(Run(data, entryTag, defaultHeroineId, nodeId));
    }

    private IEnumerator Run(DialogueData data, string entryTag, string defaultHeroineId, string nodeId)
    {
        var sec = data.sections.FirstOrDefault(s => s.tag == entryTag) ?? data.sections[0];

        GameArchitecture.Interface.SendEvent(
            new SetCurrentDialogueDataEvent(string.IsNullOrEmpty(sec.heroineId) ? defaultHeroineId : sec.heroineId, data));
        //SkipButtonの割り当て
        GameArchitecture.Interface.SendEvent(
            new AllocateTargetSkipButtonEvent(
                string.IsNullOrEmpty(sec.heroineId) ? defaultHeroineId : sec.heroineId,
                string.Equals(sec.uiStyle, "rine", System.StringComparison.OrdinalIgnoreCase) ));
        
        string pendingNextNodeId = null;
        bool ShouldKeepWindowOpen() => !string.IsNullOrWhiteSpace(pendingNextNodeId);

        bool normalWindowOpened = false;
        

        // END処理を集約
        IEnumerator DoEnd(string heroineId, string nextNodeIdOpt, bool isRine)
        {
            if (isRine)
            {
                ui.EnableUnreadMark(heroineId, false);
                GameArchitecture.Interface.GetModel<IRineChatModel>()?.Append(heroineId, RineSender.Separator, null);
            }
            
            //Skip機能の終了
            GameArchitecture.Interface.SendEvent(new EndSkipEvent());
            
            ui.Clear(heroineId);
            ports.MarkNodeCompleted?.Invoke(nodeId);
            
            if (normalWindowOpened && !ShouldKeepWindowOpen())
                ui.CloseHeroineWindow(heroineId);

            ui.AllDisappear(heroineId);
            
            ui.EnableMode(0);
            
            yield return new WaitForSeconds(1.5f);

            Debug.Log("Next ID:"  + nextNodeIdOpt);
            if (!string.IsNullOrWhiteSpace(nextNodeIdOpt))
                ConversationBus.End(heroineId, nextNodeIdOpt);
            else
                ConversationBus.End(heroineId);
        }

        while (sec != null)
        {
            NEXT_SEC:

            bool   isRine        = string.Equals(sec.uiStyle, "rine", System.StringComparison.OrdinalIgnoreCase);
            string targetHeroine = string.IsNullOrEmpty(sec.heroineId) ? defaultHeroineId : sec.heroineId;

            GameArchitecture.Interface.SendEvent(new SetCurrentDialogueSectionEvent(targetHeroine, sec));

            if(sec.isSave)
                SaveButtonController.Instance.Save();
            
            if (sec.backGroundId != null)
                ui.ShowBackGround(targetHeroine, sec.backGroundId);

//------ 私の担当範囲 BEGIN ------
            if (sec.setTime != null)
                ports.SetTime?.Invoke(sec.setTime);

//------ 私の担当範囲 END ------
            if (sec.forwardTimes != 0)
                ports.ForwardTime?.Invoke(sec.forwardTimes);
            
            if(isRine)
                ui.EnableUnreadMark(sec.heroineId, true);

            if (sec.lines != null)
            {
                foreach (var l in sec.lines)
                {
                    if (l.gate)
                    {
                        yield return WaitUntilRequirementsMet(l.requirements, l.blockMessage, targetHeroine);
                        continue;
                    } 
                    
                    if (l.clear)
                    {
                        SceneManager.LoadScene("GameClearScene");
                        yield break; // 以降の会話進行を止める
                    }
                    
                    if (l.load)
                    {
                        var loader = Object.FindObjectOfType<LoadButtonController>();
                        if (loader != null)
                        {
                            loader.Load();
                        }
                        else
                        {
                            Debug.LogError("[ConversationRunner] LoadButtonController not found");
                        }

                        // ロード後安全に終了
                        yield break;
                    }
                    
                    //RineCard全可視化
                    if (l.allRineCardVisible)
                    {
                        var rineCards = Object.FindObjectsOfType<RineName>(true);

                        foreach (var card in rineCards)
                        {
                            card.gameObject.SetActive(true);
                        }
                        continue;
                    }


                    //BGM
                    if(l.bgmData != null)
                    {
                        ui.ChangeBGM(l.bgmData.id, l.bgmData.volume);
                        
                        if(l.bgmData.pause && l.bgmData.unpause)
                            Debug.Log("[Runner/BGM] pauseとunpauseを同時に指定しないでください\n対象テキスト:"+l.text);
                        if(l.bgmData.unpause) ui.UnpauseBGM();
                        if(l.bgmData.pause) ui.PauseBGM();
                    }

                    if (l.isAdvanceDay)
                        ports.AdvanceDayAndRefreshCalendar?.Invoke();

                    if (!string.IsNullOrEmpty(l.appear))
                        ui.AppearCharacter(targetHeroine, l.appear);
                    if (!string.IsNullOrEmpty(l.disappear))
                        ui.DisappearCharacter(targetHeroine, l.disappear);

                    if (!isRine)
                    {
                        if (l.characterImages != null)
                        {
                            Debug.Log("Character images:"+l.text);
                            foreach (CharacterImage cimg in l.characterImages)
                                ui.ShowImage(targetHeroine, cimg.character, cimg.imageId);
                        }
                        ui.HighlightSpeaker(targetHeroine, l.speaker);
                    }

                    if (l.se != null && l.se.volume != 0)
                        ui.PlaySe(targetHeroine, l.se.seId, l.se.volume);

                    if (l.upDataMemo != null)
                        ports.UpdateMemo?.Invoke(l.upDataMemo.key, l.upDataMemo.word);

                    if (l.calendarEventData != null &&
                        !string.IsNullOrEmpty(l.calendarEventData.time) &&
                        !string.IsNullOrEmpty(l.calendarEventData.eventName))
                    {
                        ports.SetCalendarEvent?.Invoke(
                            l.calendarEventData.day - 1,
                            l.calendarEventData.time,
                            l.calendarEventData.eventName,
                            l.calendarEventData.type);
                    }

                    if (l.speaker == "addrine")
                        ui.AddRineFriend(l.text);
                    
                    if(isRine)
                        ui.EnableUnreadMark(sec.heroineId, true);

                    if (isRine)
                    {
                        var s = (l.speaker ?? "").Trim().ToLowerInvariant();
                        var sender =
                            s == "player"    ? RineSender.Player :
                            s == "system"    ? RineSender.System :
                            s == "monologue" ? RineSender.Monologue :
                            s == "addrine"   ? RineSender.AddRine :
                                               RineSender.Heroine;

                        long? when = TryParseHHmm(l.at);

                        if (sender == RineSender.System)
                        {
                            ui.ShowSystemMessage(l.text);
                        }
                        else if (sender == RineSender.AddRine)
                        {
                            ui.AddRineFriend(l.text);
                        }
                        else
                        {
                            GameArchitecture.Interface.GetModel<IRineChatModel>()?.Append(targetHeroine, sender, l.text, when);
                        }

                        var rv = RineChatView.Instance;
                        if (rv != null) yield return rv.WaitUntilIdle(targetHeroine);
                    }
                    else
                    {
                        if (!normalWindowOpened)
                        {
                            ui.OpenHeroineWindow(targetHeroine);
                            normalWindowOpened = true;
                        }

                        ui.Clear(targetHeroine);
                        if (!string.IsNullOrEmpty(l.text))
                        {
                            ui.AppendLine(targetHeroine, l.speaker, l.text);
                            GameArchitecture.Interface.SendEvent(new SetCurrentDialogueLineEvent(targetHeroine, l));
                            yield return ui.WaitForClick(targetHeroine);
                        }
                    }

                    if (!string.IsNullOrEmpty(l.nextTag))
                    {
                        var jump = data.sections.FirstOrDefault(s => s.tag == l.nextTag);
                        if (jump == null)
                        {
                            Debug.LogError($"[Conversation] nextTag '{l.nextTag}' not found.");
                        }
                        else
                        {
                            //Debug.Log("jump to:"+ l.nextTag);
                            sec = jump;
                            goto NEXT_SEC;
                        }
                    }
                    
                    if (l.title)
                    {
                        PauseManager.Instance.BackToMenu();
                    }
                }

                if (isRine)
                {
                    var rv = RineChatView.Instance;
                    if (rv != null) yield return rv.WaitUntilIdle(targetHeroine);
                }

                GameArchitecture.Interface.SendEvent(new EndSkipEvent());
            }
            
            // 選択肢
            if (sec.choices != null && sec.choices.Length > 0)
            {
                bool useRineChoiceUI = isRine;
                
                GameArchitecture.Interface.SendEvent(new ViewSkipButtonEvent(false)); //SkipButtonを非表示

                var indexMap = Enumerable.Range(0, sec.choices.Length).ToList();
                
                if(!sec.disableRandom)//Random
                {
                    for (int i = indexMap.Count - 1; i > 0; i--)
                    {
                        int j = UnityEngine.Random.Range(0, i + 1);
                        (indexMap[i], indexMap[j]) = (indexMap[j], indexMap[i]);
                    }
                }

                var labels = indexMap.Select(idx => sec.choices[idx]?.text ?? "").ToArray();
                bool[] isLieArray = indexMap.Select(idx => sec.choices[idx]?.isLie ?? false).ToArray();
                
                int chosenDisplay = -1;
                ui.ShowChoices(targetHeroine, labels, isLieArray, i => chosenDisplay = i, useRineChoiceUI);

                bool useTimer = (sec.choiceTimerSec > 0f) &&
                                (string.IsNullOrEmpty(sec.choiceTimerFor) || sec.choiceTimerFor == targetHeroine);

                bool timedOut = false;
                if (useTimer)
                {
                    ui.ShowChoiceTimer(
                        targetHeroine,
                        sec.choiceTimerSec,
                        onTick: null,
                        onTimeout: () => { timedOut = true; }
                    );
                }

                yield return new WaitUntil(() => chosenDisplay >= 0 || timedOut);

                ui.HideChoiceTimer(targetHeroine);

                if (chosenDisplay >= 0)
                {
                    int origIndex = indexMap[Mathf.Clamp(chosenDisplay, 0, indexMap.Count - 1)];
                    var ch = sec.choices[origIndex];

                    if (!string.IsNullOrWhiteSpace(ch.nextNodeIdOnEnd))
                        pendingNextNodeId = ch.nextNodeIdOnEnd;

                    if (ch.effects != null)
                    {
                        foreach (var effect in ch.effects)
                        {
                            switch (effect.type)
                            {
                                case 0: ports.AddAffinity?.Invoke(effect.id, effect.delta); break;
                                case 1: ports.AddTrust?.Invoke(effect.id, effect.delta); break;
                                case 2: ports.AddYandere?.Invoke(effect.id, effect.delta); break;
                                default: Debug.LogError($"[Conversation] effect type '{effect.type}' not found."); break;
                            }
                        }
                    }

                    if (string.Equals(ch.next, "END", System.StringComparison.OrdinalIgnoreCase))
                    {
                        var nextNodeId = !string.IsNullOrWhiteSpace(pendingNextNodeId)
                            ? pendingNextNodeId
                            : data.nextNodeIdOnEnd;

                        // 共通END
                        yield return DoEnd(targetHeroine, nextNodeId, isRine);
                        yield break;
                    }

                    GameArchitecture.Interface.SendEvent(new ViewSkipButtonEvent(true)); // SkipButtonを再表示

                    var nextSec = data.sections.FirstOrDefault(s => s.tag == ch.next);
                    if (nextSec == null)
                    {
                        Debug.LogError($"[Conversation] tag '{ch.next}' not found.");
                        
                        yield return DoEnd(targetHeroine, null, isRine);
                        yield break;
                    }

                    sec = nextSec;
                    continue;
                }
                else if (timedOut)
                {
                    ui.HideChoices(targetHeroine, useRineChoiceUI);

                    var toTag = string.IsNullOrWhiteSpace(sec.timeoutTag) ? "END" : sec.timeoutTag;
                    if (string.Equals(toTag, "END", System.StringComparison.OrdinalIgnoreCase))
                    {
                        var nextNodeId = !string.IsNullOrWhiteSpace(pendingNextNodeId)
                            ? pendingNextNodeId
                            : data.nextNodeIdOnEnd;
                        
                        yield return DoEnd(targetHeroine, nextNodeId, isRine);
                        yield break;
                    }
                    else
                    {
                        GameArchitecture.Interface.SendEvent(new ViewSkipButtonEvent(true)); // SkipButtonを再表示（一応）

                        sec = data.sections.FirstOrDefault(s => s.tag == toTag);
                        continue;
                    }
                }
            }

            // choices 無し → 共通END
            {
                var nextNodeId2 = !string.IsNullOrWhiteSpace(pendingNextNodeId)
                    ? pendingNextNodeId
                    : data.nextNodeIdOnEnd;

                yield return DoEnd(targetHeroine, nextNodeId2, isRine);
                yield break;
            }
        }

        // フォールバックも共通END（デフォルトヒロインで終端）
        yield return DoEnd(defaultHeroineId, null, false);
    }

    public void Stop()
    {
        ui.EndCoroutine(_runCoroutine);   
    }
    
    private static long? TryParseHHmm(string hhmm)
    {
        if (string.IsNullOrWhiteSpace(hhmm)) return null;
        var now = System.DateTime.Now;
        if (System.TimeSpan.TryParse(hhmm, out var ts))
        {
            var dt = new System.DateTime(now.Year, now.Month, now.Day, ts.Hours, ts.Minutes, 0, System.DateTimeKind.Local);
            return new System.DateTimeOffset(dt).ToUnixTimeMilliseconds();
        }
        return null;
    }

    private IEnumerator WaitUntilRequirementsMet(
        System.Collections.Generic.List<ConditionDef> reqs,
        string blockMessage,
        string heroineIdForMessage)
    {
        if (ConditionEvaluator.AllMet(reqs))
            yield break;

        if (!string.IsNullOrEmpty(blockMessage))
            ui.ShowSystemMessage(blockMessage);

        while (!ConditionEvaluator.AllMet(reqs))
            yield return null;
    }
}
