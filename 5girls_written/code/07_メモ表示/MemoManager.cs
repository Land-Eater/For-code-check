// ============================================================
// 機能: メモCanvasの表示と管理
// このファイルの役割: 現在残るStart、AddMemo、RemoveMemo。初期の表示メソッドは過去の実装を参照。
// 担当区分: 担当中心 / Land-Eater
// 共同編集を含みます。全体を単独執筆したことを示しません。
// 元ファイル: Assets/Scripts/QFramework/Views/Window/MemoApplication/MemoManager.cs
// 帰属行: 46 / 63（元ファイルの空行・コメント含む）
// 対象版: 現在の実装 277f00aa
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class MemoManager : MonoBehaviour
{
    public static MemoManager Instance{get;private set;} 

    private Dictionary<string, GameObject> memoCanvas;//メモのcanvasの辞書
    [SerializeField] private GameObject memoWindow;//ここにメモの大元オブジェクトが入る(inspector上で添付)
    
    // Start is called before the first frame update
    void Start()
    {
        Instance = this;
        memoCanvas = new Dictionary<string, GameObject>();
        
        foreach (Transform child in memoWindow.transform)//memoWindowの子ノードのうちCanvasのみをdictionaryに格納
        { 
            if (child.GetComponent<Canvas>() != null)
            {
                memoCanvas[child.name] = child.GameObject();
                memoCanvas[child.name].SetActive(false);
            }
        }
        
        //DEBUG :デバッグ用
        //DisplayCanvas("カフェ");
        //DisplayCanvas("ねこ");
    }

    //ConversationSystemからメモの内容を更新
    public void UpdateMemo(string key, string word)
    {
        TextMeshProUGUI text = memoCanvas[key + "Canvas"].GetComponentInChildren<TextMeshProUGUI>(true);
        text.text += word;
    }

    public void AddMemo(GameObject memo)
    {
        if (memoCanvas == null) return;
        if (memo.GetComponent<Canvas>() == null) return;
        memoCanvas.Add(memo.name , memo);
    }

    public void RemoveMemo(GameObject memo)
    {
        if (memoCanvas == null) return;
        if (memoCanvas.ContainsKey(memo.name))
        {
            memoCanvas.Remove(memo.name);
        }
    }

    public void ShowFront()
    {
        if (!memoWindow.TryGetComponent<FrontPopUp>(out var front)) return;
        
        front.BringFront();
    }
}
