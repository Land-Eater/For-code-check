// ============================================================
// 機能: Inspectorでの設定支援
// このファイルの役割: CreatePropertyGUIでbool条件から表示を切り替え。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Other/Editor/ShowIfDrawer.cs
// 帰属行: 36 / 36（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

[CustomPropertyDrawer(typeof(ShowIfAttribute))]
public class ShowIfDrawer : PropertyDrawer
{
    public override VisualElement CreatePropertyGUI(
        SerializedProperty property)
    {
        ShowIfAttribute showIf = (ShowIfAttribute)attribute;

        SerializedProperty conditionProperty =
            property.serializedObject.FindProperty(showIf.ConditionName);

        PropertyField field = new PropertyField(property);

        field.TrackPropertyValue(
            conditionProperty,
            condition =>
            {
                field.style.display =
                    condition.boolValue
                        ? DisplayStyle.Flex
                        : DisplayStyle.None;
            }
        );

        field.style.display =
            conditionProperty.boolValue
                ? DisplayStyle.Flex
                : DisplayStyle.None;

        return field;
    }
}