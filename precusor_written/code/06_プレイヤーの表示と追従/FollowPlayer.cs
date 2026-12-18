// ============================================================
// 機能: 状態に応じた表示と遅延追従
// このファイルの役割: Updateで位置履歴の更新と時刻補間。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 10 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Player/FollowPlayer.cs
// 帰属行: 79 / 89（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using QFramework;

public class FollowPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;

    // 何秒遅れてPlayerの軌道を辿るか
    [SerializeField] private float followDelay = 0.5f;
    

    private struct PositionRecord
    {
        public float time;
        public Vector3 position;

        public PositionRecord(float time, Vector3 position)
        {
            this.time = time;
            this.position = position;
        }
    }

    private readonly List<PositionRecord> positionHistory = new();

    public void OnEnable()
    {
        positionHistory.Clear();
        if (player != null) transform.position = player.position;
    }

    public void ResetAfterSpawn(Transform target)
    {
        if (player != target) return;
        positionHistory.Clear();
        transform.position = target.position;
    }

    private void Update()
    {
        if (player == null)
            return;

        // Playerの現在位置を記録
        positionHistory.Add(
            new PositionRecord(Time.time, player.position)
        );

        float targetTime = Time.time - followDelay;

        if (positionHistory.Count < 2)
            return;

        // 古くなった履歴を削除
        while (positionHistory.Count >= 2 &&
               positionHistory[1].time <= targetTime)
        {
            positionHistory.RemoveAt(0);
        }

        // まだfollowDelay秒分の履歴がない
        if (positionHistory[0].time > targetTime)
            return;
        

        // -------------------------
        // ○秒前のPlayer位置を取得
        // -------------------------

        PositionRecord from = positionHistory[0];
        PositionRecord to = positionHistory[1];

        float t = Mathf.InverseLerp(
            from.time,
            to.time,
            targetTime
        );

        Vector3 targetPosition = Vector3.Lerp(
            from.position,
            to.position,
            t
        );

        // ○秒前のPlayer位置へ移動
        transform.position = targetPosition;
    }
}
