// ============================================================
// 機能: 確認用コード・空実装
// このファイルの役割: キー入力でモデルを回転する確認用。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 現時点の全行がGit上でLand-Eaterに帰属します。
// 元ファイル: Assets/C#/Check/RotateWithWASD.cs
// 帰属行: 26 / 26（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using UnityEngine;
using UnityEngine.InputSystem;

public class RotateWithWASD : MonoBehaviour
{

    public float rotateSpeed = 100f;

    void Update()
    {
        float x = 0f;
        float y = 0f;

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (keyboard.wKey.isPressed) x = -1f;
        if (keyboard.sKey.isPressed) x = 1f;
        if (keyboard.aKey.isPressed) y = -1f;
        if (keyboard.dKey.isPressed) y = 1f;

        transform.Rotate(x * rotateSpeed * Time.deltaTime,
            y * rotateSpeed * Time.deltaTime,
            0f);
    }
}