using UEEngine;
using UnityEngine;

public class UISoundMan
{
	public void PlaySound(string soundPath)
	{
		if (string.IsNullOrEmpty(soundPath))
		{
			return;
		}
		if (!soundPath.StartsWith("Audio&UI&"))
		{
			soundPath = "Audio&UI&" + soundPath;
		}
		if (UEEngineRoot.Root != null && UEEngineRoot.ResMgrImp != null)
		{
			if (UEEngineRoot.ResMgr.HasAsset(soundPath))
			{
				UEEngineRoot.SoundMan.PlayUISound(soundPath);
			}
			return;
		}
		AudioClip audioClip = CommonUtility.GetAsset(soundPath, false) as AudioClip;
		if (audioClip != null)
		{
			NGUITools.PlaySound(audioClip);
		}
	}
}
