using System;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace SAM.Editor.BytesData
{
    public static class BytesDataProjectIntegration
    {
        private const string TargetDataDirectory = "Assets/bundleresources/data";

        [OnOpenAsset(1)]
        public static bool OnOpenAsset(UnityEngine.EntityId entityId)
        {
            var targetObj = EditorUtility.EntityIdToObject(entityId) ?? Selection.activeObject;
            if (targetObj == null) return false;

            string path = AssetDatabase.GetAssetPath(targetObj);
            if (IsTargetBytesAsset(path))
            {
                BytesDataEditorWindow.OpenWithFile(path);
                return true;
            }
            return false;
        }

        [MenuItem("Assets/Редагувати у Bytes Data Editor", false, 25)]
        public static void OpenSelectedFileFromProject()
        {
            var obj = Selection.activeObject;
            if (obj != null)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                if (IsTargetBytesAsset(path))
                {
                    BytesDataEditorWindow.OpenWithFile(path);
                }
            }
        }

        [MenuItem("Assets/Редагувати у Bytes Data Editor", true)]
        public static bool ValidateOpenSelectedFileFromProject()
        {
            var obj = Selection.activeObject;
            if (obj != null)
            {
                string path = AssetDatabase.GetAssetPath(obj);
                return IsTargetBytesAsset(path);
            }
            return false;
        }

        [MenuItem("Tools/Bytes Data Editor (bundleresources\\data)", false, 100)]
        [MenuItem("Window/Data/Bytes Data Editor", false, 100)]
        public static void OpenEditorWindow()
        {
            BytesDataEditorWindow.ShowWindow();
        }

        public static bool IsTargetBytesAsset(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;
            string normalized = path.Replace('\\', '/');
            return normalized.StartsWith(TargetDataDirectory, StringComparison.OrdinalIgnoreCase) &&
                   normalized.EndsWith(".bytes", StringComparison.OrdinalIgnoreCase);
        }
    }
}
