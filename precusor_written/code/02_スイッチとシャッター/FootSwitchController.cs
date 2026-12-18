// ============================================================
// 機能: クリック・踏圧スイッチとシャッター
// このファイルの役割: 最初に読む。OnTriggerEnter2D・RemoveActivatorで接触集合を管理。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 4 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/Switch/FootSwitch/FootSwitchController.cs
// 帰属行: 128 / 132（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using QFramework;
using QFrameworks.Gimmick.Wire;

public class FootSwitchController : MonoBehaviour, IConnectableWire
{
    [FormerlySerializedAs("_holdSwitch")]
    [SerializeField] private bool _isHold;

    private FootSwitchModel _model;

    // Activatorごとに接触中のColliderを持つ。
    // 同じActivatorに複数Colliderがあっても、最初のEnterと最後のExitだけを扱う。
    private readonly Dictionary<SwitchActivator, HashSet<Collider2D>> _contacts = new();

    public void Initialize(FootSwitchModel model)
    {
        _model = model;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var activator = other.GetComponentInParent<SwitchActivator>();

        if (activator == null)
            return;

        if (!_contacts.TryGetValue(activator, out var colliders))
        {
            colliders = new HashSet<Collider2D>();
            _contacts.Add(activator, colliders);
            activator.Deactivated += OnActivatorDeactivated;
        }

        if (!colliders.Add(other))
            return;

        if (colliders.Count == 1)
            OnActivatorEnter();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var activator = other.GetComponentInParent<SwitchActivator>();

        if (activator != null && RemoveCollider(activator, other))
            return;

        // Exit時には親子関係が変更済みの場合があるため、登録済みの接触からも探す。
        foreach (var contact in _contacts)
        {
            if (contact.Value.Contains(other))
            {
                RemoveCollider(contact.Key, other);
                return;
            }
        }
    }

    private void OnActivatorEnter()
    {
        if (_isHold)
        {
            SetSwitch(true);
        }
        else
        {
            SetSwitch(!_model.IsOn.Value);
        }
    }

    private void OnActivatorDeactivated(SwitchActivator activator)
    {
        RemoveActivator(activator);
    }

    private bool RemoveCollider(SwitchActivator activator, Collider2D collider)
    {
        if (!_contacts.TryGetValue(activator, out var colliders) || !colliders.Remove(collider))
            return false;

        if (colliders.Count == 0)
            RemoveActivator(activator);

        return true;
    }

    private void RemoveActivator(SwitchActivator activator)
    {
        if (!_contacts.Remove(activator))
            return;

        if (activator != null)
            activator.Deactivated -= OnActivatorDeactivated;

        if (_isHold)
            RefreshHoldState();
    }

    private void RefreshHoldState()
    {
        SetSwitch(_contacts.Count > 0);
    }

    private void OnDisable()
    {
        foreach (var activator in _contacts.Keys)
        {
            if (activator != null)
                activator.Deactivated -= OnActivatorDeactivated;
        }

        _contacts.Clear();

        if (_isHold && _model != null)
            SetSwitch(false);
    }

    private void SetSwitch(bool isOn)
    {
        if (_model.IsOn.Value == isOn)
            return;

        GameArchitecture.Interface.SendCommand(
            new ChangeFootSwitchStateCommand(_model, isOn)
        );
    }

    public IReadonlyBindableProperty<bool> IsOn => _model.IsOn;
}
