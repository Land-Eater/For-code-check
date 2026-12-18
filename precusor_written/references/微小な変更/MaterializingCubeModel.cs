// ============================================================
// 機能: 小さな接続変更・空行・using削除
// このファイルの役割: コンストラクタ引数と初期値代入の2行のみ。
// 担当区分: 部分担当 / Land-Eater
// 共同編集を含みます。他作者に帰属する行は 15 行です。ファイル全体の単独実装を示しません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Qframeworks/Gimmick/MaterializingCube/MaterializingCubeModel.cs
// 帰属行: 2 / 17（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
public class MaterializingCubeModel
{
    public bool IsMaterialized { get; private set; }

//------ 私の担当範囲 BEGIN ------
    public MaterializingCubeModel(bool initialValue)
//------ 私の担当範囲 END ------
    {
        // 初期状態は薄白（当たり判定がない）
        // false→当たり判定なし、薄灰色
        // true→当たり判定あり、白色
//------ 私の担当範囲 BEGIN ------
        IsMaterialized = initialValue;
//------ 私の担当範囲 END ------
    }

    public void ChangeState()
    {
        IsMaterialized = !IsMaterialized;
    }
}