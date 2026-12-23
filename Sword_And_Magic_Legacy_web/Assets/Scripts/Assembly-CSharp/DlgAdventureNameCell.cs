using UnityEngine;

internal class DlgAdventureNameCell : DlgScrollCell
{
	public UETitleInfo info;

	public GameObject usingTitle;

	public GameObject Recommend;

	public UISprite lockedBg;

	public UISprite titleImg;

	public UILabel titleLabel;

	private string mEffectName;

	private UIEffect mUIEffect;

	public void Init(UETitleInfo info)
	{
		if (info != null)
		{
			this.info = info;
			if (usingTitle != null)
			{
				if (info.isUsing && info.CanUse)
				{
					usingTitle.SetActive(true);
				}
				else
				{
					usingTitle.SetActive(false);
				}
			}
			if (Recommend != null)
			{
				if (!info.isUsing && info.isHighestpower && info.CanUse)
				{
					Recommend.SetActive(true);
				}
				else
				{
					Recommend.SetActive(false);
				}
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
			if (lockedBg != null)
			{
				lockedBg.active = !info.CanUse;
			}
			ShowRedPoint(info.isRed && info.CanUse, RedPointType.New);
		}
		SetTitleEffect();
	}

	private void SetTitleEffect()
	{
		if (!(titleImg != null))
		{
			return;
		}
		if (info != null)
		{
			if (mEffectName != info.GetEffectPath())
			{
				DestoryEffect();
				if (!string.IsNullOrEmpty(info.GetEffectPath()) && UEGlobal.AddUIEffect(info.GetEffectPath(), titleImg.transform, AddEffectCallBack))
				{
					mEffectName = info.GetEffectPath();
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
		mEffectName = info.GetEffectPath();
		mUIEffect = null;
	}

	private void AddEffectCallBack(UIEffect effect)
	{
		mUIEffect = effect;
	}
}
