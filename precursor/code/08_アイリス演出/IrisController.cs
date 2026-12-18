// ============================================================
// 機能: プレイヤーを中心に開閉するアイリス演出
// このファイルの役割: 最初に読む。IrisIn・IrisOut・AnimateRadiusで半径更新を確認。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 87 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Other/IrisController.cs
// 帰属行: 98 / 185（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using System.Collections;
using UnityEngine;

public class IrisController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform _player;
    [SerializeField] private Camera _targetCamera;
    [SerializeField] private Material _irisMaterial;

    [Header("Iris Settings")]
    [SerializeField] private float _normalRadius = 2f;
    [SerializeField] private float _irisRadius = 0.1f;
    [SerializeField] private float _duration = 1f;
    [SerializeField] private bool _isStartIris;

    private Coroutine irisCoroutine;

    public bool IsAnimating => irisCoroutine != null;

    private void Start()
    {
        if (_irisMaterial == null)
        {
            return;
        }

        if (_isStartIris)
        {
            _irisMaterial.SetFloat("_Radius", _irisRadius);
        }
        else
        {
            _irisMaterial.SetFloat("_Radius", _normalRadius);
        }
    }

    private void LateUpdate()
    {
        UpdateCenterNow();
    }

    // 実行時に追従対象のプレイヤーとカメラを設定する
    public void SetTargets(Transform player, Camera targetCamera)
    {
        if (player != null)
        {
            _player = player;
        }

        if (targetCamera != null)
        {
            _targetCamera = targetCamera;
        }
    }

    // 現在のプレイヤー座標を即座にアイリス中心へ反映する
    public void UpdateCenterNow()
    {
        if (_irisMaterial == null || _player == null)
        {
            return;
        }

        Camera cam = _targetCamera != null ? _targetCamera : Camera.main;
        if (cam == null)
        {
            return;
        }

        Vector3 viewportPosition = cam.WorldToViewportPoint(_player.position);

        _irisMaterial.SetVector(
            "_Center",
            new Vector4(
                viewportPosition.x,
                viewportPosition.y,
                0f,
                0f
            )
        );
    }

    // アイリスアウト
    public void IrisOut()
    {
        StartIrisAnimation(_irisRadius);
    }

    // アイリスイン
    public void IrisIn()
    {
        StartIrisAnimation(_normalRadius);
    }

    // アイリスアウトを実行し、完了まで待機するコルーチン
    public IEnumerator IrisOutRoutine()
    {
        if (_irisMaterial == null)
        {
            yield break;
        }

        UpdateCenterNow();
        IrisOut();
        while (irisCoroutine != null)
        {
            yield return null;
        }
    }

    // アイリスインを実行し、完了まで待機するコルーチン
    public IEnumerator IrisInRoutine()
    {
        if (_irisMaterial == null)
        {
            yield break;
        }

        UpdateCenterNow();
        IrisIn();
        while (irisCoroutine != null)
        {
            yield return null;
        }
    }

    // 演出の中断時などに即座に通常状態（全開）へ戻す
    public void ResetToNormalImmediate()
    {
        if (irisCoroutine != null)
        {
            StopCoroutine(irisCoroutine);
            irisCoroutine = null;
        }

        if (_irisMaterial != null)
        {
            _irisMaterial.SetFloat("_Radius", _normalRadius);
        }
    }

    private void StartIrisAnimation(float targetRadius)
    {
        if (_irisMaterial == null)
        {
            return;
        }

        if (irisCoroutine != null)
        {
            StopCoroutine(irisCoroutine);
        }

        irisCoroutine = StartCoroutine(
            AnimateRadius(targetRadius)
        );
    }

    private IEnumerator AnimateRadius(float targetRadius)
    {
        float startRadius = _irisMaterial.GetFloat("_Radius");
        float elapsedTime = 0f;

        while (elapsedTime < _duration)
        {
            elapsedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elapsedTime / _duration);

            float currentRadius = Mathf.Lerp(
                startRadius,
                targetRadius,
                t
            );

            _irisMaterial.SetFloat("_Radius", currentRadius);

            yield return null;
        }

        _irisMaterial.SetFloat("_Radius", targetRadius);
        irisCoroutine = null;
    }
}