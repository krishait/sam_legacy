using System;
using UEEngine;
using UnityEngine;

public class UEBubbleDecal
{
	public enum DecalType
	{
		num = 0,
		Crit = 1,
		money = 2,
		buff = 3,
		other = 4
	}

	public static GameObject DecalRoot;

	private UEDecal mDecal;

	private UEBubbleDecalList mDecalList;

	private DecalType mDecalType;

	private bool mIsPlaying;

	public UEBubbleDecal(UEBubbleDecalList list, DecalType type)
	{
		mDecalList = list;
		mDecalType = type;
		CreateDecal();
	}

	private void CreateDecal()
	{
		GameObject gameObject = null;
		if (DecalRoot == null)
		{
			gameObject = LoadDecalPrefab("DecalRoot");
			if (gameObject == null)
			{
				UELogMan.LogError("cannot find ui path : DecalRoot");
				return;
			}
			DecalRoot = UEMonoTools.Instantiate(gameObject) as GameObject;
			DecalRoot.layer = 11;
			UnityEngine.Object.DontDestroyOnLoad(DecalRoot);
			DecalRoot.AddComponent<UIRoot>();
		}
		if (mDecalType == DecalType.num)
		{
			gameObject = LoadDecalPrefab("UEDecal_num");
		}
		else if (mDecalType == DecalType.Crit)
		{
			gameObject = LoadDecalPrefab("UEDecal_crit");
		}
		else if (mDecalType == DecalType.other)
		{
			gameObject = LoadDecalPrefab("UEDecal_other");
		}
		else if (mDecalType == DecalType.money)
		{
			gameObject = LoadDecalPrefab("UEDecal_money");
		}
		else if (mDecalType == DecalType.buff)
		{
			gameObject = LoadDecalPrefab("UEDecal_buff");
		}
		if (gameObject == null)
		{
			UELogMan.LogError("cannot find ui path : decalType =" + mDecalType);
			return;
		}
		GameObject gameObject2 = UEMonoTools.Instantiate(gameObject) as GameObject;
		gameObject2.transform.localScale = Vector3.one;
		gameObject2.transform.parent = DecalRoot.transform;
		gameObject2.SetActive(true);
		mDecal = gameObject2.GetComponent<UEDecal>();
		UEDecal uEDecal = mDecal;
		uEDecal._onPlayFinish = (EventDelegate.Callback)Delegate.Combine(uEDecal._onPlayFinish, new EventDelegate.Callback(OnPlayFinished));
	}

	private GameObject LoadDecalPrefab(string name)
	{
		return UEUITools.GetPrefab("Interface&Dialog&Decal&" + name);
	}

	public UEDecal GetDecal()
	{
		return mDecal;
	}

	public DecalType GetBubbleType()
	{
		return mDecalType;
	}

	public void Play()
	{
		mDecal._controller.LateUpdate();
		mDecal.Play();
		mIsPlaying = true;
	}

	public void Stop()
	{
		mIsPlaying = false;
		mDecal.transform.position = UEGlobal.INVALID_POS;
	}

	private void OnPlayFinished()
	{
		mIsPlaying = false;
		mDecal.transform.position = UEGlobal.INVALID_POS;
	}

	public void Destory()
	{
		if (mDecal != null)
		{
			mDecal.Destroy();
		}
	}

	public bool IsPlaying()
	{
		return mIsPlaying;
	}
}
