// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: 0b092432でUnityEditorのusingを削除。現在の帰属行は0。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 38 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/BeltConveyor/BeltConveyorController.cs
// 帰属行: 0 / 38（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 帰属行0: 根拠差分のusing削除のみ。現在の本文を本人の実装とは扱いません。
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class BeltConveyorController : MonoBehaviour
{
    [Tooltip("マウスを何もしてないときの速さ")]
    [SerializeField] float _baseSpeed;
    [Tooltip("マウスをスクロールした際")]
    [SerializeField] float _sensitivity = 500;
    
    BeltConveyorModel _model;
    BeltConveyorView _view;
    void Start()
    {
        var animator = GetComponent<Animator>();
        _model = new(_baseSpeed);
        _view = new(animator, _model);
    }
    void Update()
    {
        if (!PauseManager.CanPlayerInput || Mouse.current == null)
        {
            _model.MouseSpeed.Value = 0f;
            return;
        }

        var mouseScroll = Mouse.current.scroll.ReadValue().y;
        _model.MouseSpeed.Value = mouseScroll * Time.deltaTime * _sensitivity;
        Debug.Log($"scroll:{mouseScroll},  mouseSpeed: {_model.MouseSpeed.Value}, Speed: {_model.Speed.Value}");
    }

    void OnDestroy()
    {
        _view.Dispose();
    }
}
