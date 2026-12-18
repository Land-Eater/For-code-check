// ============================================================
// 機能: メモ表示の過去の実装
// このファイルの役割: DisplayCanvasとHideAllCanvasを含む初期実装。現在は削除済み。
// 担当区分: 担当中心 / Land-Eater
// Git上の帰属に基づく区分です。設計・原著の単独制作を保証するものではありません。
// 元ファイル: Assets/Scripts/MemoManager.cs
// 帰属行: 78 / 78（元ファイルの空行・コメント含む）
// 対象版: 過去の実装 a92e48ee
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MemoManager : MonoBehaviour
{

    private Dictionary<string, GameObject> memoCanvas;//メモのcanvasの辞書
    [SerializeField] private GameObject memoWindow;//ここにメモの大元オブジェクトが入る(inspector上で添付)
    
    // Start is called before the first frame update
    void Start()
    {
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

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplayCanvas(string word)//word + Canvas名のCanvasを表示する関数(元々の)
    {
        if (memoCanvas == null) return;

        if (memoCanvas.ContainsKey(word + "Canvas"))
        {
            HideAllCanvas();
            memoCanvas[word + "Canvas"].SetActive(true);
            //Debug.Log(word + "Canvas is active");デバック用
        }
        else
        {
            Debug.Log("該当の単語" + word + "はありません");
        }
    }

    public void HideAllCanvas()//全てのwordCanvasを非表示にする関数
    {
        if (memoCanvas == null) return;
        foreach (GameObject memo in memoCanvas.Values)
        {
            memo.SetActive(false);
            //Debug.Log("False");デバック用
        }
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
}
