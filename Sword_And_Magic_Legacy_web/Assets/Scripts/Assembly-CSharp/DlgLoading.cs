using System.Collections.Generic;
using UnityEngine;

public class DlgLoading : DlgPanel
{
	private const int TEXTURE_NUM = 5;

	private static Texture msCurTexture;

	private static int msCurTexIndex = -1;

	private static string LOADING_TEXTURE_PATH = "Interface&Atlas&Textures&Texture_Loading&Theme";

	private static List<UIDataLoading> mUIData;

	private static List<UIDataLoadingWeight> mLoadWeight;

	private static Dictionary<int, List<string>> mLoadTip;

	public UITexture LoadingTexture;

	public UILabel Lv;

	public UILabel Name;

	public GameObject LowLvShow;

	public UILabel Tip;

	public Transform EffectRoot;

	public string EffectPath;

	private bool mDelayClose;

	private float mDelaySecond;

	public override void OnInit()
	{
		base.OnInit();
		if (EffectRoot != null && !string.IsNullOrEmpty(EffectPath))
		{
			UEGlobal.AddUIEffect(EffectPath, EffectRoot);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		DlgJoystick dialog = UEGlobal.GetUIMan().GetDialog<DlgJoystick>();
		if (dialog != null)
		{
			dialog.ResetJoystick();
		}
		if (msCurTexIndex < 0)
		{
			PreloadLoadTexture();
		}
		if (LoadingTexture != null)
		{
			if (msCurTexture != null)
			{
				LoadingTexture.mainTexture = msCurTexture;
			}
			else
			{
				UEGlobal.GetUIAsset(LOADING_TEXTURE_PATH + "1", OnTextureLoaded);
			}
		}
		if (mUIData == null || msCurTexIndex < 0 || msCurTexIndex >= mUIData.Count || mUIData[msCurTexIndex] == null || !(Lv != null) || !(Name != null) || !(Tip != null))
		{
			return;
		}
		int num = UEGlobal.GetHostPlayerLevel();
		if (num == 0)
		{
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (gameRun != null && gameRun.SelRoleInfo != null)
			{
				num = gameRun.SelRoleInfo.level;
			}
		}
		if (num < mUIData[msCurTexIndex].level)
		{
			LowLvShow.SetActive(true);
			Tip.active = false;
			Lv.text = mUIData[msCurTexIndex].level.ToString();
			Name.text = mUIData[msCurTexIndex].name;
			return;
		}
		LowLvShow.SetActive(false);
		Tip.active = true;
		if (mLoadTip != null)
		{
			if (mLoadTip.ContainsKey(msCurTexIndex) && mLoadTip[msCurTexIndex].Count > 0)
			{
				int index = Random.Range(0, mLoadTip[msCurTexIndex].Count);
				Tip.text = mLoadTip[msCurTexIndex][index];
			}
			else if (mLoadTip.ContainsKey(1) && mLoadTip[1].Count > 0)
			{
				int index = Random.Range(0, mLoadTip[1].Count);
				Tip.text = mLoadTip[1][index];
			}
		}
	}

	public void DelayClose(float delayTime)
	{
		mDelayClose = true;
		mDelaySecond = delayTime;
	}

	protected override void Tick()
	{
		base.Tick();
		if (mDelayClose)
		{
			mDelaySecond -= Time.deltaTime;
			if (mDelaySecond < 0f)
			{
				Close();
			}
		}
	}

	public void ResetDelayClose()
	{
		mDelayClose = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			hostPlayer.OnEnterWorld();
		}
		if (LoadingTexture != null)
		{
			LoadingTexture.mainTexture = null;
		}
		PreloadLoadTexture();
	}

	public static void PreloadLoadTexture()
	{
		if (mUIData == null)
		{
			mUIData = UIDataUtil.GetLstLoading();
		}
		if (mLoadTip == null)
		{
			mLoadTip = UIDataUtil.GetLstLoadingTip();
		}
		int imgIndexByWeightRandom = GetImgIndexByWeightRandom();
		bool flag = true;
		if (msCurTexture != null)
		{
			if (msCurTexIndex == imgIndexByWeightRandom)
			{
				flag = false;
			}
			else
			{
				msCurTexture = null;
				UEUITools.ReleaseAsset(LOADING_TEXTURE_PATH + msCurTexIndex, OnTextureLoaded);
			}
		}
		if (flag)
		{
			UEGlobal.GetUIAsset(LOADING_TEXTURE_PATH + imgIndexByWeightRandom, OnTextureLoaded);
			msCurTexIndex = imgIndexByWeightRandom;
		}
	}

	private static void OnTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			msCurTexture = obj as Texture;
		}
	}

	public static string GetCurTexturePath()
	{
		return LOADING_TEXTURE_PATH + msCurTexIndex;
	}

	public static int GetImgIndexByWeightRandom()
	{
		if (mLoadWeight == null)
		{
			mLoadWeight = UIDataUtil.GetLstLoadingWeight();
		}
		int num = UEGlobal.GetHostPlayerLevel();
		if (num == 0)
		{
			UEGameRun gameRun = UEGlobal.GetGameRun();
			if (gameRun != null && gameRun.SelRoleInfo != null)
			{
				num = gameRun.SelRoleInfo.level;
			}
		}
		if (num == 0)
		{
			num = 1;
		}
		if (num <= mLoadWeight.Count && mLoadWeight[num - 1] != null)
		{
			List<int> list = new List<int>();
			list.Add(mLoadWeight[num - 1].ImgWeight0);
			list.Add(mLoadWeight[num - 1].ImgWeight1);
			list.Add(mLoadWeight[num - 1].ImgWeight2);
			list.Add(mLoadWeight[num - 1].ImgWeight3);
			list.Add(mLoadWeight[num - 1].ImgWeight4);
			list.Add(mLoadWeight[num - 1].ImgWeight5);
			list.Add(mLoadWeight[num - 1].ImgWeight6);
			list.Add(mLoadWeight[num - 1].ImgWeight7);
			list.Add(mLoadWeight[num - 1].ImgWeight8);
			list.Add(mLoadWeight[num - 1].ImgWeight9);
			int num2 = 0;
			for (int i = 0; i < list.Count; i++)
			{
				num2 += list[i];
			}
			int num3 = Random.Range(0, num2);
			int num4 = 0;
			for (int j = 0; j < list.Count; j++)
			{
				if (num4 <= num3 && num3 < num4 + list[j])
				{
					return j;
				}
				num4 += list[j];
			}
		}
		return 0;
	}
}
