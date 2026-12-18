// ============================================================
// 機能: タイトル・設定UIと設定値管理
// このファイルの役割: トグルの状態切り替えと表示アニメーション。
// 担当区分: 担当中心（帰属行が過半数） / Land-Eater
// 共同編集を含みます。ファイル全体を単独執筆したことを示すものではありません。
// 元ファイル: Assets/C#/TitleScripts/ToggleSwitch.cs
// 帰属行: 104 / 120（元ファイルの空行・コメント含む）
// 説明用の冒頭コメントと担当マーカーを追加。元コード本文は保持しています。
// ============================================================

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UniRx;

public class ToggleSwitch : MonoBehaviour, IPointerClickHandler
{

    [SerializeField] private Image _background;

    [SerializeField] private Color32 _onColor;
    [SerializeField] private Color32 _offColor;
    
    [SerializeField] private RectTransform _handleRectTransform;
    [SerializeField]private float _handlePos;
    [SerializeField]private float _moveSpeed;
    
    [SerializeField] private UserDataModel _userDataModel;//Assets/Resources/SO にある "UserData" をアタッチ
    
    
    
    private ReactiveProperty<bool> _isMute　 = new ReactiveProperty<bool>();
    public IReadOnlyReactiveProperty<bool>  IsMute => _isMute;
    private ReactiveProperty<bool> _isMove　 = new ReactiveProperty<bool>();
    public IReadOnlyReactiveProperty<bool>  IsMove => _isMove;

    public void OnPointerClick(PointerEventData eventData)
    {
        ToggleValue();
        return;
        
        if (!_isMove.Value)
        {
            _isMute.Value = !_isMute.Value;
            UpDateUI();
            //OnClick();
        }
    }

    // キーボード入力を受け付けるために上を分離しました。
    public void ToggleValue()
    {
        if (!_isMove.Value)
        {
            _isMute.Value = !_isMute.Value;
            UpDateUI();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        _isMute.Value = _userDataModel.IsMute.Value;
        
        UpDateUI();
        
        if (_isMute.Value)
        {
            _background.color  = _offColor;
        }
        else
        {
            _background.color  = _onColor;
        }
        _isMove.Value = false;
        
        _isMute.Subscribe(value =>
        {
            _userDataModel.SetIsMute(value);
        }).AddTo(this);
        
    }

    public void OnClick()
    {
        if (!_isMute.Value)
        {
            Debug.Log("On");
        }
        else
        {
            Debug.Log("Off");
        }
    }

    //ok
    public void UpDateUI()
    {
        Vector2 endPos;
        if (!_isMute.Value)
        {
            endPos = new Vector2(_handlePos,_handleRectTransform.anchoredPosition.y);
            _background.color = _onColor;
        }
        else
        {
            endPos = new Vector2(-_handlePos,_handleRectTransform.anchoredPosition.y);
            _background.color = _offColor;
        }
        StartCoroutine(SmoothMove(_handleRectTransform.anchoredPosition,endPos));
    }

    //ok
    IEnumerator SmoothMove(Vector3 startPos, Vector2 endPos)
    {
        _isMove.Value = true;
        float elapsedTime = 0;
        while (elapsedTime < 1)
        {
            _handleRectTransform.anchoredPosition = Vector3.Lerp(startPos, endPos, elapsedTime);
            elapsedTime += Time.deltaTime * _moveSpeed;
            yield return null;
        }
        _handleRectTransform.anchoredPosition = endPos;
        _isMove.Value = false;
    }
    
}
