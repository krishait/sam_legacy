using UnityEngine;

internal class DlgAdventureNameDetail : DlgChild
{
	public UISprite titleImg;

	public UILabel titleLabel;

	public UILabel[] mProp;

	public UILabel unlockDec;

	public UILabel timeLimitDec;

	public DlgButton useButton;

	public DlgButton unloadButton;

	public DlgButton hideButton;

	private UETitleInfo mInfo;

	private UECounter mCntFreshInfo;

	private string mEffectName;

	private UIEffect mUIEffect;

	public void Init(UETitleInfo info)
	{
		base.Init();
		mCntFreshInfo = new UECounter();
		mCntFreshInfo.Reset();
		if (info != null)
		{
			mInfo = info;
			if (useButton != null)
			{
				useButton.SetOnClickCallback(UsingOnClick);
				useButton.active = !info.isUsing;
				useButton.SetGray(!info.CanUse);
			}
			if (unloadButton != null)
			{
				unloadButton.SetOnClickCallback(UnloadBtnOnClick);
				unloadButton.active = info.isUsing;
			}
			string str = info.name;
			if (UIUtility.ParseText(ref str, "$<title_couples_name", ">", UIUtility.TextType.TITLE_COUPLES_NAME))
			{
				UEHostMarry hostMerry = UEGlobal.GetHostMerry();
				string text = ((hostMerry == null) ? UEGlobal.GetString("TITLE_SPOUSE_UNKNOW") : hostMerry.GetSpouseName());
				if (string.IsNullOrEmpty(text))
				{
					text = UEGlobal.GetString("TITLE_SPOUSE_UNKNOW");
				}
				str = string.Format(str, text);
			}
			if (info.type == 0)
			{
				if (!string.IsNullOrEmpty(str) && titleLabel != null)
				{
					titleImg.active = false;
					titleLabel.active = true;
					titleLabel.text = UETitleMan.Get().setNameLabelColor(str, info.color);
				}
			}
			else if (info.type == 1)
			{
				if (!string.IsNullOrEmpty(info.imgPath) && titleImg != null)
				{
					titleImg.active = true;
					titleLabel.active = false;
					UEUITools.SetSpriteName(titleImg, info.imgPath);
				}
			}
			else if (info.type == 2 && !string.IsNullOrEmpty(info.imgPath) && titleImg != null && !string.IsNullOrEmpty(str) && titleLabel != null)
			{
				titleImg.active = true;
				titleLabel.active = true;
				UEUITools.SetSpriteName(titleImg, info.imgPath);
				titleLabel.text = UETitleMan.Get().setNameLabelColor(str, info.color);
			}
			if (mProp != null)
			{
				for (int i = 0; i < mProp.Length; i++)
				{
					if (i < info.propInfo.Count)
					{
						mProp[i].active = true;
						mProp[i].text = info.propInfo[i];
					}
					else
					{
						mProp[i].active = false;
					}
				}
			}
			if (unlockDec != null)
			{
				unlockDec.text = info.unLock;
			}
			if (timeLimitDec != null)
			{
				timeLimitDec.text = info.timeLimit;
			}
			UpDate();
		}
		SetTitleEffect();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCntFreshInfo != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			mCntFreshInfo.IncCounter((uint)cnt);
			if (mCntFreshInfo.counter > 500)
			{
				UpDate();
				mCntFreshInfo.Reset();
			}
		}
	}

	public void UpDate()
	{
		if (timeLimitDec != null && mInfo != null)
		{
			if (mInfo.duratioon > 0.0 && mInfo.CanUse && mInfo.needTick)
			{
				timeLimitDec.text = UIUtility.FormatCounterTime((int)mInfo.duratioon, 0);
			}
			else
			{
				timeLimitDec.text = mInfo.timeLimit;
			}
		}
	}

	private void UsingOnClick()
	{
		if (mInfo != null)
		{
			if (mInfo.CanUse)
			{
				UEC2SCmd.TitleSelect(0, mInfo.id);
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("TITLE_ERRO_HAVE"));
			}
		}
	}

	private void UnloadBtnOnClick()
	{
		if (mInfo != null && mInfo.isUsing)
		{
			UEC2SCmd.TitleSelect(0, 0);
		}
	}

	private void HideBtnOnClick()
	{
		if (mInfo != null && mInfo.isUsing)
		{
			UEC2SCmd.TitleSelect(0, 0);
		}
	}

	private void SetTitleEffect()
	{
		if (!(titleImg != null))
		{
			return;
		}
		if (mInfo != null)
		{
			if (mEffectName != mInfo.GetEffectPath())
			{
				DestoryEffect();
				if (!string.IsNullOrEmpty(mInfo.GetEffectPath()) && UEGlobal.AddUIEffect(mInfo.GetEffectPath(), titleImg.transform, AddEffectCallBack))
				{
					mEffectName = mInfo.GetEffectPath();
				}
			}
		}
		else
		{
			DestoryEffect();
		}
	}

	private void DestoryEffect()
	{
		UEMonoTools.DestroyAllChildren(titleImg.gameObject, false);
		mEffectName = mInfo.GetEffectPath();
		mUIEffect = null;
	}

	private void AddEffectCallBack(UIEffect effect)
	{
		mUIEffect = effect;
	}
}
