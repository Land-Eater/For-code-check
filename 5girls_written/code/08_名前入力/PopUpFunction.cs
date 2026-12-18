// ============================================================
// 機能: 名前入力に含まれる記号の制限
// このファイルの役割: 最初に読む。NameBlankCheck内のhasRichTagとボタン・表示の更新。
// 担当区分: 部分担当（BEGIN/ENDで表示） / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Views/Window/PopUpFunction.cs
// 帰属行: 10 / 222（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class PopUpFunction : MonoBehaviour
{
    [Header("アニメーション関連")]
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private Ease ease = Ease.InOutQuart;

    [Header("起動時のアクティブ状態")]
    [SerializeField] private bool isActive = false;

    [Header("開始スケール")]
    [SerializeField] private Vector3 startScale = new Vector3(0.016f, 0.009f, 0f);
    
    [Header("SE設定")]
    [SerializeField] private AudioClip openSe;
    [SerializeField] private AudioClip closeSe;
    
    private AudioSource _source;

    
    [System.Serializable]
    public struct WindowSizeEntry
    {
        public string tag;    
        public Vector2 size;    
    }

    [Header("ウィンドウサイズ（タグ→サイズのマップ）")]
    [SerializeField] private List<WindowSizeEntry> windowSizes = new();

    Vector3 defaultPos;
    private Vector3 defaultScale;
    private bool isrun = false;
    private bool defaultScaleInitialized = false;

    void Awake()
    {
        // 非アクティブでも呼ばれるので、ここで持っておく
        
        defaultPos = transform.position;
        defaultScale = transform.localScale;
        if (defaultScale == Vector3.zero) defaultScale = Vector3.one;
        //Debug.Log("SetAsAwake:"+ defaultScale);
        defaultScaleInitialized = true;
        _source = GetComponent<AudioSource>();
    }

    void Start()
    {
        // 起動時の可視状態
        gameObject.SetActive(isActive);
    }

    void Reset()
    {
        transform.position = defaultPos;
        transform.localScale = defaultScale;
    }

    //isSlideで表示・非表示の方法を上下スライドに変える（Save時に使用）
    public void popUpFunction(bool isSlide = false)
    {
        Debug.Log("popUpFunctionが呼ばれている！！！！: "+ isSlide);
        if (isrun) return;

        //isSlideで移動する距離
        Vector3 deltaSlide = new Vector3(0, Screen.height);
        
        // サイズの適用
        ResizeWindowFromMap();

        // 競合中の Tween を止めてから開始
        transform.DOKill(true);

        if (!isActive)
        {
            if(isSlide) SlideShow(deltaSlide);
            else        NormalShow();
        }
        else 
        {
            if(isSlide) SlideHide(deltaSlide);
            else        NormalHide();
        }
    }

    private void NormalShow()
    {
        isActive = true;
        isrun = true;
            
        if (!defaultScaleInitialized || defaultScale == Vector3.zero)
        {
            defaultScale = transform.localScale == Vector3.zero ? Vector3.one : transform.localScale;
            //Debug.Log("SetAsPoUp:"+ defaultScale);
            defaultScaleInitialized = true;
        }

        transform.localScale = startScale;
        gameObject.SetActive(true);

        _source.PlayOneShot(openSe);
        //Debug.Log("AnimationStart:" + defaultScale);
        transform.DOScale(defaultScale, duration).SetEase(ease)
            .OnComplete(() =>
            {
                //Debug.Log("AnimationEnd");
                isrun = false;
            });
    }

    private void NormalHide()
    {
        isActive = false;
        isrun = true; // 再入防止

        _source.PlayOneShot(closeSe);
            
        // defaultScale は固定で保持
        transform.DOScale(startScale, duration).SetEase(ease)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
                isrun = false;
            });
    }

    private void SlideShow(Vector3 deltaSlide)
    {
        isActive = true;
        isrun = true;
            
        if (!defaultScaleInitialized || defaultScale == Vector3.zero)
        {
            defaultScale = transform.localScale == Vector3.zero ? Vector3.one : transform.localScale;
            //Debug.Log("SetAsPoUp:"+ defaultScale);
            defaultScaleInitialized = true;
        }

        transform.localScale = Vector3.one;
        transform.localPosition += deltaSlide;
        gameObject.SetActive(true);

        _source.PlayOneShot(openSe);
        //Debug.Log("AnimationStart:" + defaultScale);
        transform.DOMove(-deltaSlide, duration).SetEase(ease).SetRelative()
            .OnComplete(() =>
            {
                //Debug.Log("AnimationEnd");
                isrun = false;
            });   
    }

    private void SlideHide(Vector3 deltaSlide)
    {
        isActive = false;
        isrun = true; // 再入防止

        _source.PlayOneShot(closeSe);
            
        // defaultScale は固定で保持
        transform.DOMove(deltaSlide, duration).SetEase(ease).SetRelative()
            .OnComplete(() =>
            {
                Reset();
                gameObject.SetActive(false);
                isrun = false;
            });
    }

    private void ResizeWindowFromMap()
    {
        var rt = GetComponent<RectTransform>();
        if (!rt) return;

        var tagName = gameObject.tag;
        for (int i = 0; i < windowSizes.Count; i++)
        {
            if (windowSizes[i].tag == tagName)
            {
                rt.sizeDelta = windowSizes[i].size;
                return;
            }
        }
    }
    
    public void NameBlankCheck(string inputName)
    {
        Transform okTr = transform.Find("OKButton");
        var ok = okTr ? okTr.GetComponent<Button>() : null;

        Transform errTr = transform.Find("errorText");
        var errorText = errTr ? errTr.GetComponent<TextMeshProUGUI>() : null;

        bool hasText = !string.IsNullOrEmpty(inputName);
//------ 私の担当範囲 BEGIN ------
        //LandEater追加
        bool hasRichTag = hasText ?  inputName.Contains("<") && inputName.Contains(">") : false;
        

        if (ok)
        {
            errorText.text = hasRichTag ? "＊使えない文字列(<>の組)が含まれています＊" : "＊名前を入力しないと決定ボタンが押せません＊";
            ok.interactable = hasText && !hasRichTag;
        }
        if (errorText) errorText.gameObject.SetActive(!hasText || hasRichTag);
//------ 私の担当範囲 END ------
    }

    //isActiveのゲッター
    public bool IsActive
    {
        get
        {
            return isActive;
        }
    }
}
