using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Lingo.Core.EditorTools
{
    [CustomEditor(typeof(SpriteSequencePlayer))]
    public class SpriteSequencePlayerEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            if (GUILayout.Button("Auto-fill frames from folder of first sprite"))
            {
                AutoFill();
            }
        }

        private void AutoFill()
        {
            var framesProp = serializedObject.FindProperty("frames");
            if (framesProp == null || framesProp.arraySize == 0)
            {
                EditorUtility.DisplayDialog("Auto-fill",
                    "Assign at least one Sprite first so I know which folder to scan.", "OK");
                return;
            }

            var first = framesProp.GetArrayElementAtIndex(0).objectReferenceValue as Sprite;
            if (first == null)
            {
                EditorUtility.DisplayDialog("Auto-fill", "First slot is empty.", "OK");
                return;
            }

            var path = AssetDatabase.GetAssetPath(first);
            var folder = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(folder)) return;

            var sprites = AssetDatabase.FindAssets("t:Sprite", new[] { folder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => Path.GetDirectoryName(p)?.Replace('\\', '/') == folder)
                .OrderBy(p => p, System.StringComparer.Ordinal)
                .Select(AssetDatabase.LoadAssetAtPath<Sprite>)
                .Where(s => s != null)
                .ToArray();

            framesProp.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
                framesProp.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];

            serializedObject.ApplyModifiedProperties();
            Debug.Log($"[SpriteSequencePlayer] auto-filled {sprites.Length} frames from {folder}");
        }
    }
}
