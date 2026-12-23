using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class DlgPreloadSound : MonoBehaviour
{
	private List<string> mSoundPaths = new List<string>();

	private void Start()
	{
		TweenFinishSound[] componentsInChildren = UEMonoTools.GetComponentsInChildren<TweenFinishSound>(base.gameObject, true);
		if (componentsInChildren == null)
		{
			return;
		}
		mSoundPaths.Clear();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (!(componentsInChildren[i] != null))
			{
				continue;
			}
			string soundName = componentsInChildren[i].soundName;
			if (!string.IsNullOrEmpty(soundName) && !soundName.StartsWith("Audio&UI&"))
			{
				soundName = "Audio&UI&" + soundName;
				mSoundPaths.Add(soundName);
				if (UEEngineRoot.Root != null && UEEngineRoot.ResMgrImp != null)
				{
					UEEngineRoot.ResMgrImp.GetAsset(soundName, OnSoundLoaded);
				}
			}
		}
	}

	private void OnSoundLoaded(string name, object obj)
	{
	}

	private void OnDestory()
	{
		if (mSoundPaths == null)
		{
			return;
		}
		for (int i = 0; i < mSoundPaths.Count; i++)
		{
			if (!string.IsNullOrEmpty(mSoundPaths[i]))
			{
				UEEngineRoot.ResMgrImp.ReleaseAsset(mSoundPaths[i]);
			}
		}
	}
}
