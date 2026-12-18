// ============================================================
// 機能: ウィンドウの画面内復帰
// このファイルの役割: 最初に読む。OnPointerUp → ReturnInsideScreen。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Views/Window/WindowView.cs
// 帰属行: 85 / 170（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
//------ 私の担当範囲 BEGIN ------
using System.Numerics;
using DG.Tweening;
using Vector2 = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;
//------ 私の担当範囲 END ------

/// <summary>
/// Windowをドラッグ＆ドロップで移動する
/// Windowごとに一つ
/// </summary>
public class WindowView : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("Debug")]
    [SerializeField] private bool verboseLog = false;
    
    private RectTransform _rectTransform;
    private Canvas _canvas;
    private Vector2 _offset;
    private bool _isGrapping = false;
//------ 私の担当範囲 BEGIN ------
    
    //以下Land Eater 追加
    private RectTransform _sizeOfWindowrectTransform;
    
//------ 私の担当範囲 END ------

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        // 親をたどってCanvasコンポーネントを取得
//------ 私の担当範囲 BEGIN ------
        _canvas = GetComponentInParent<Canvas>();
        
        //以下LandEater 追加
        _sizeOfWindowrectTransform = transform.Find("WindowGrip").GetComponent<RectTransform>();
        //追加終了
        
//------ 私の担当範囲 END ------
    }

    /// <summary>
    /// マウスでクリックされたときに呼ばれる
    /// </summary>
    public void OnPointerDown(PointerEventData eventData)
    {
        if (verboseLog) Debug.Log("OnPointerDown");

        _isGrapping = true;
        GameObject clickedObject = eventData.pointerCurrentRaycast.gameObject;

        switch (this.tag)
        {
            //最前列表示をなくしたい、または個別のWindowのスクリプトで制御する場合ここに羅列
            case "HeroinWindow":
                break;
            default:
                //ウィンドウを一番手前に表示
                transform.SetAsLastSibling();
                break;
        }


        //マウスの座標とWindowのピポットの距離をoffsetに代入
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _rectTransform,
            eventData.position,
            _canvas.worldCamera,
            out _offset);
        if (verboseLog) Debug.Log("Offset:" + _offset);
    }

    /// <summary>
    /// ドラッグ中に呼ばれ続ける
    /// </summary>
//------ 私の担当範囲 BEGIN ------
    ///
//------ 私の担当範囲 END ------
    public void OnDrag(PointerEventData eventData)
    {
        //if(verboseLog)Debug.Log("OnDrag");
//------ 私の担当範囲 BEGIN ------
    
//------ 私の担当範囲 END ------
        if (_rectTransform == null || _canvas == null || _isGrapping == false)
        {
            return;
        }

        Vector2 localPoint;
        // マウスのスクリーン座標をRectTransformのローカル座標に変換
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)this.transform.parent.transform, // 親のRectTransformを基準にする
            eventData.position,
            _canvas.worldCamera,
            out localPoint);

        // オフセットを引いて、ウィンドウのアンカーポジションを更新
        _rectTransform.localPosition = localPoint - _offset;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        _isGrapping = false;
//------ 私の担当範囲 BEGIN ------
        
        Vector3[] corners = new Vector3[4];
        _sizeOfWindowrectTransform.GetWorldCorners(corners);

        bool isFullyInside = true;
        foreach (var corner in corners)
        {
            // 各 corner が画面の範囲内かどうか
            if (!RectTransformUtility.RectangleContainsScreenPoint(
                    (RectTransform)_canvas.transform,
                    corner,
                    _canvas.worldCamera))
            {
                isFullyInside = false;
                break;
            }
        }

        if (!isFullyInside)
        {
            ReturnInsideScreen(_rectTransform);
        }
//------ 私の担当範囲 END ------
    }
//------ 私の担当範囲 BEGIN ------
    
    //以下LandEater 追加
    private void ReturnInsideScreen(RectTransform rect)
    {
        Vector3[] corners = new Vector3[4];
        _sizeOfWindowrectTransform.GetWorldCorners(corners);

        float screenW = Screen.width;//スクリーン座標取得
        float screenH = Screen.height;

        // Window の AABB（外周）
        float minX = corners[0].x;
        float minY = corners[0].y;
        float maxX = corners[2].x;
        float maxY = corners[2].y;

        float windowWidth = maxX - minX;
        float windowHeight = maxY - minY;
        float windowArea = windowWidth * windowHeight;

        // 画面内に残っている部分の範囲
        float insideMinX = Mathf.Clamp(minX, 0, screenW);
        float insideMinY = Mathf.Clamp(minY, 0, screenH);
        float insideMaxX = Mathf.Clamp(maxX, 0, screenW);
        float insideMaxY = Mathf.Clamp(maxY, 0, screenH);
//------ 私の担当範囲 END ------

//------ 私の担当範囲 BEGIN ------
        float insideWidth = Mathf.Max(0, insideMaxX - insideMinX);
        float insideHeight = Mathf.Max(0, insideMaxY - insideMinY);
        float insideArea = insideWidth * insideHeight;

        float outsideRatio = 1f - (insideArea / windowArea); 
        float threshold = 0.8f; // ★ 80% 画面外なら戻す

        // 80% 以上画面外に出ていたら戻す
        if (outsideRatio < threshold)
            return;

        // --- ここから画面内へ戻す位置の計算 ---
        Vector3 pos = rect.position;

        if (minX < 0) pos.x += -minX;
        if (minY < 0) pos.y += -minY;
        if (maxX > screenW) pos.x -= (maxX - screenW);
        if (maxY > screenH) pos.y -= (maxY - screenH);

        // --- Dotween アニメーションで戻す ---
        rect.DOMove(pos, 0.25f).SetEase(Ease.OutQuad);
    }
//------ 私の担当範囲 END ------
}