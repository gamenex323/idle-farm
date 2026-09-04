

#if UNITY_EDITOR

using AlNasrReactors.Modules;
using UnityEngine;
using UnityEditor;

namespace AlNasrReactors.Editor
{
	[InitializeOnLoad]
	internal class AlNasrEditorIcons
	{
        //===================================================
        // METHODS
        //===================================================
		static AlNasrEditorIcons() => EditorApplication.hierarchyWindowItemOnGUI += HDKManagerIcon;

		static void HDKManagerIcon(int instanceId, Rect selectionRect) => CheckInstance<AlNasrAdsManager>(instanceId, selectionRect, "HDK_Logo");

		private static void CheckInstance<T>(int instanceId, Rect selectionRect, string iconName) where T : UnityEngine.Object
		{
			GameObject go = EditorUtility.InstanceIDToObject(instanceId) as GameObject;

			if (go == null) 
                return;
                
			if (go.GetComponent<T> () != null) 
                DrawIcon(iconName, selectionRect);
		}//CheckInstance() end

		private static void DrawIcon(string name, Rect rect)
		{
			Rect texRect = new(rect.x + rect.width - 5f, rect.y, 16f, 16f);
			Texture2D tex = (Texture2D)AssetDatabase.LoadAssetAtPath($"Assets/__Hub Reactors/EditorResources/Logo/{name}.png", typeof(Texture2D));

			if (tex != null)
				GUI.DrawTexture (texRect, tex);
		}//DrawIcon() end

	}//class end

}//namespace end

#endif