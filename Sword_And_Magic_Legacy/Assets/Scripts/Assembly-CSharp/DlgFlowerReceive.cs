using System;
using UnityEngine;

public class DlgFlowerReceive : DlgPanel
{
	[Serializable]
	public class FlowerEffect
	{
		public float flowerNum;

		public float EffectTime;

		public Transform EffectNode;

		public string EffectName;

		public string FlowerIcon;
	}

	public UILabel NameLabel;

	public UISprite FlowerSprite;

	public FlowerEffect[] FlowerEffects;

	public GameObject TipObj;

	public int TipTweenID = 1;

	private float mCurFlowerNum;

	public override void OnInit()
	{
		base.OnInit();
		mCurFlowerNum = 0f;
	}

	public void PlayEffect(int flowerNum)
	{
		if (SamClientSettings.DisableRoseEffect)
		{
			DelayClose(0.1f);
			return;
		}
		if (flowerNum > 0 && (float)flowerNum > mCurFlowerNum)
		{
			FlowerEffect effect = GetEffect(flowerNum);
			if (effect != null)
			{
				mCurFlowerNum = flowerNum;
				UEGlobal.AddUIEffect(effect.EffectName, effect.EffectNode);
				DelayClose(effect.EffectTime);
			}
		}
	}

	private FlowerEffect GetEffect(int flowerNum)
	{
		for (int i = 0; i < FlowerEffects.Length; i++)
		{
			if (FlowerEffects[i] != null && FlowerEffects[i].flowerNum == (float)flowerNum)
			{
				return FlowerEffects[i];
			}
		}
		return null;
	}

	private void DelayClose(float delayTime)
	{
		CancelInvoke();
		Invoke("Close", delayTime);
	}

	public void ShowTip(bool isShow)
	{
		if (TipObj != null)
		{
			TipObj.SetActive(isShow);
			UEUITools.PlayTween(TipObj, TipTweenID);
		}
	}

	public void SetData(int num, string senderName)
	{
		if (NameLabel != null)
		{
			NameLabel.text = string.Format(UEGlobal.GetString("SEND_FLOWER_TIP"), senderName, num);
		}
		if (FlowerSprite != null)
		{
			FlowerEffect effect = GetEffect(num);
			if (effect != null)
			{
				UEUITools.SetSpriteName(FlowerSprite, effect.FlowerIcon);
			}
		}
	}
}
