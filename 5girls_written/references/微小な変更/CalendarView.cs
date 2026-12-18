// ============================================================
// 機能: 小さな修正・追加の記録
// このファイルの役割: 表示行数・選択日のカーソルに関する2行の修正。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Views/Calendar/CalendarView.cs
// 帰属行: 2 / 106（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

﻿using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace QFramework.Views
{
    public class CalendarView:MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] GridLayoutGroup days;
        [SerializeField] GameObject eventDescriptionContent;
        [SerializeField] TextMeshProUGUI selectDayText;
        
        [Header("Prefab")]
        [SerializeField] GameObject dayPrefab;
        [SerializeField] GameObject eventPrefab;
        [SerializeField] GameObject eventDescriptionPrefab;
        
        private List<CalendarDayView>  _dayViews = new List<CalendarDayView>();
        
        public EasyEvent<int> OnClick = new EasyEvent<int>();
        
        
        public void SetCellSize(int date)
        {
            RectTransform rect  = days.GetComponent<RectTransform>();
            float width = rect.rect.width;
            float height = rect.rect.height;
            int widthCount = 7;
            int heightCount = Mathf.CeilToInt(date/7f);
            Vector2 cellSize = new Vector2( width /widthCount, height / heightCount);
            Debug.Log("UpDataCellSize:" + cellSize);
            days.cellSize = cellSize;
        }

        public void InstantiateDays(int date)
        {
            for (int i = 0; i < date; i++)
            {
                 CalendarDayView day = Instantiate(dayPrefab, days.transform).GetComponent<CalendarDayView>();
                 day.gameObject.name = "Day: " + (i + 1);
                 day.ChangeDayText(i);
                 _dayViews.Add(day);
                 day.OnClick.Register(dayIndex =>
                 {
                     SetSelectDayText(dayIndex);
                     OnClick.Trigger(dayIndex);
                 });
            }
        }
        void SetSelectDayText(int dayIndex)
        {
            selectDayText.text = "Day: " + (dayIndex + 1).ToString();
        }

        public void InstantiateEvent(int dayIndex, string time, EventData eventData)
        {
            _dayViews[dayIndex].InstantiateEvent(eventPrefab, time, eventData);
        }
        public void DestroyEvent(int dayIndex, string time)
        {
            _dayViews[dayIndex].DestroyEvent(time);
        }
        
        //----OnChange----
        
        //day0の時カーソルなし
        public void ChangeDayCursor(int dayIndex)
        {
            ChangeBackground(dayIndex);
            foreach (var dayView in _dayViews)
            {
                dayView.ChangeCursor(false);
            }

            if (dayIndex != -1)
                _dayViews[dayIndex].ChangeCursor(true);
        }
        
        private void ChangeBackground(int dayIndex)
        {
            for (int i = 0; i < dayIndex; i++)
//------ 私の担当範囲 BEGIN ------
            {
//------ 私の担当範囲 END ------
                _dayViews[i].ChangeBackground();
//------ 私の担当範囲 BEGIN ------
            }
//------ 私の担当範囲 END ------
        }

        
        public void ShowEventDescription(Dictionary<string, EventData> dayTimeTable)
        {
            foreach (Transform child in eventDescriptionContent.transform)
            {
                // 全子オブジェクトを破棄する
                Destroy(child.gameObject);
            }
            foreach (KeyValuePair<string, EventData> pair in dayTimeTable)
            {
                EventDescription eventDescription = Instantiate(eventDescriptionPrefab, eventDescriptionContent.transform).GetComponent<EventDescription>();
                eventDescription.Setup(pair.Key, pair.Value);
                Debug.Log($"キー: {pair.Key}, 値: {pair.Value}");
            }
        }
    }
}