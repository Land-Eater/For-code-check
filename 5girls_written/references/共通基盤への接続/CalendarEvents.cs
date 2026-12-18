// ============================================================
// 機能: 既存基盤への接続と日付の保存
// このファイルの役割: 日付・予定を扱うイベント型の定義。
// 担当区分: 担当中心 / Land-Eater
// Git上の帰属に基づく区分です。設計・原著の単独制作を保証するものではありません。
// 元ファイル: Assets/Scripts/Events/CalendarEvents.cs
// 帰属行: 35 / 35（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

namespace Events.Calendar
{
    public readonly struct ProcessDayEvent
    {
        public readonly int DayNumber;//日付 ※進めた日数ではない
        public ProcessDayEvent(int dayNumber) => DayNumber = dayNumber;
    }

    public readonly struct SetThisDayEvent
    {
        public readonly int ThisDayNumber;//設定した日付
        public SetThisDayEvent(int thisDayNumber) => ThisDayNumber = thisDayNumber;
    }

    public readonly struct SetIsPassed
    {
        public readonly bool IsPassed;//経過したかどうかのbool
        public SetIsPassed(bool isPassed) => IsPassed = isPassed;
    }

    public readonly struct SetDayEvent
    {
        public readonly int DayNumber;//イベントを登録した日付
        public readonly string EventTime;//イベントの時間帯, Morning, Afternoon, Evening, Night
        public readonly string EventName;//イベント名

        public SetDayEvent(int dayNumber, string eventTime, string eventName)
        {
            DayNumber = dayNumber;
            EventTime = eventTime;
            EventName = eventName;
        }
    }
}

