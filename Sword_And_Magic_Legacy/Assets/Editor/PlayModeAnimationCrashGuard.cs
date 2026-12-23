// Claude: editor-only workaround for a native Unity 6000.6.4f1 crash on leaving Play mode.
// Editor crashes (access violation in Animation::ClearTargetObjects called from
// Animation::AnimationObjectDeletionCallback while EditorSceneManager::RestoreSceneBackups
// destroys the play-mode scene) show that legacy Animation components can touch already
// destroyed target objects during scene teardown.
// Destroying the legacy Animation components first, while all their targets are still alive,
// removes them from that deletion path. Runs only in the editor, never in a player build.
// v2: FindObjectsByType skips objects with HideFlags (DontSave / HideAndDontSave), so the first
// version left some Animation components alive and the crash came back. This version walks every
// loaded Animation (Resources.FindObjectsOfTypeAll), skips assets, runs again on Application.quitting
// and logs what it found, so a further crash can be traced.
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class PlayModeAnimationCrashGuard
{
	static PlayModeAnimationCrashGuard()
	{
		EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
		EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
		Application.quitting -= OnQuitting;
		Application.quitting += OnQuitting;
	}

	private static void OnPlayModeStateChanged(PlayModeStateChange state)
	{
		if (state == PlayModeStateChange.ExitingPlayMode)
		{
			RemoveSceneAnimations("ExitingPlayMode");
		}
	}

	private static void OnQuitting()
	{
		if (EditorApplication.isPlaying)
		{
			RemoveSceneAnimations("Application.quitting");
		}
	}

	private static void RemoveSceneAnimations(string stage)
	{
		Animation[] animations = Resources.FindObjectsOfTypeAll<Animation>();
		int removed = 0;
		int hidden = 0;
		int assets = 0;
		for (int i = 0; i < animations.Length; i++)
		{
			Animation anim = animations[i];
			if (anim == null)
			{
				continue;
			}
			if (EditorUtility.IsPersistent(anim))
			{
				// prefab or asset-bundle asset, not part of the play-mode scene
				assets++;
				continue;
			}
			if (anim.hideFlags != HideFlags.None || anim.gameObject.hideFlags != HideFlags.None)
			{
				hidden++;
			}
			try
			{
				anim.Stop();
				Object.DestroyImmediate(anim);
				removed++;
			}
			catch (System.Exception e)
			{
				Debug.LogWarning("[PlayModeAnimationCrashGuard] " + e.Message);
			}
		}
		if (removed > 0 || assets > 0)
		{
			Debug.Log("[PlayModeAnimationCrashGuard] " + stage + ": removed " + removed + " legacy Animation components (hidden: " + hidden + "), skipped assets: " + assets);
		}
	}
}
