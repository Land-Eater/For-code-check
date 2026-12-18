// ============================================================
// 機能: Inspectorでの設定支援
// このファイルの役割: 最初に読む。OnGUI・FindSwitchComponentで参照設定を支援。
// 担当区分: 担当中心 / Land-Eater
// 全行がGit上で対象作者に帰属します。原著者・設計者・実際の入力者を保証するものではありません。
// 元ファイル: UnityProject/MingeSummer2026_Team1/Assets/Scripts/Other/Editor/SwitchReferenceDrawer.cs
// 帰属行: 82 / 82（空行・コメント含む）
// 対象版: 現在の実装 b1ad331131833a8978970e7aa115a0215f4e3cb0
// 説明用の冒頭コメントと担当マーカー以外、元コード本文は保持しています。
// ============================================================
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(SwitchReference))]
public class SwitchReferenceDrawer : PropertyDrawer
{
    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        var sourceProperty = property.FindPropertyRelative("_source");

        EditorGUI.BeginProperty(position, label, property);

        // 現在設定されているComponent
        var currentSource =
            sourceProperty.objectReferenceValue as MonoBehaviour;

        // InspectorにはGameObjectとして表示する
        GameObject currentGameObject =
            currentSource != null
                ? currentSource.gameObject
                : null;

        // GameObjectをドラッグ&ドロップできるフィールド
        var selectedGameObject = EditorGUI.ObjectField(
            position,
            label,
            currentGameObject,
            typeof(GameObject),
            true
        ) as GameObject;

        // 変更された場合だけ検索
        if (selectedGameObject != currentGameObject)
        {
            if (selectedGameObject == null)
            {
                sourceProperty.objectReferenceValue = null;
            }
            else
            {
                MonoBehaviour switchComponent =
                    FindSwitchComponent(selectedGameObject);

                if (switchComponent != null)
                {
                    sourceProperty.objectReferenceValue =
                        switchComponent;
                }
                else
                {
                    Debug.LogWarning(
                        $"{selectedGameObject.name} に " +
                        $"ISwitch を実装したComponentがありません");

                    sourceProperty.objectReferenceValue = null;
                }
            }
        }

        EditorGUI.EndProperty();
    }

    private static MonoBehaviour FindSwitchComponent(
        GameObject gameObject)
    {
        var components =
            gameObject.GetComponents<MonoBehaviour>();

        foreach (var component in components)
        {
            if (component is ISwitch)
            {
                return component;
            }
        }

        return null;
    }
}