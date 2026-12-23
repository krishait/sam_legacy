using UEEngine;
using UnityEngine;

public class DlgLeagueSkillCell : DlgTabCell
{
	public UESkillLeague SkillData;

	public UISprite _skillIcon;

	public float LockAlpha = 0.2f;

	public UIWidget[] AlphaChangeWidgets;

	private Transform mUnLockMark;

	private Transform mLockMark;

	private Transform mActiveMark;

	public void Init(UESkillLeague data)
	{
		SkillData = data;
		if (SkillData == null)
		{
			UELogMan.LogError("DlgLeagueSkillCell Init error : SkillData == null");
			return;
		}
		UEPassiveSkillMan passiveSkillMan = UEGlobal.GetPassiveSkillMan();
		if (passiveSkillMan == null)
		{
			DisableAll();
			if (_skillIcon != null)
			{
				_skillIcon.gameObject.SetActive(false);
			}
			return;
		}
		if (_skillIcon == null)
		{
			_skillIcon = UEMonoTools.GetComponentInChildrenByName<UISprite>(base.gameObject, "Icon");
		}
		if (_skillIcon != null)
		{
			UEUITools.SetSpriteName(_skillIcon, UESkill.GetIconName((uint)SkillData.GetSkillID()));
			_skillIcon.SetGray(SkillData.IsLocked());
		}
		mUnLockMark = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "UnLock");
		if (mUnLockMark != null)
		{
			mUnLockMark.gameObject.SetActive(!SkillData.IsLocked() && !SkillData.IsActive());
		}
		mLockMark = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "Lock");
		if (mLockMark != null)
		{
			mLockMark.gameObject.SetActive(SkillData.IsLocked());
		}
		mActiveMark = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "Activation");
		if (mActiveMark != null)
		{
			if (SkillData.IsRune())
			{
				mActiveMark.gameObject.SetActive(SkillData.IsActive());
			}
			else
			{
				mActiveMark.gameObject.SetActive(false);
			}
		}
		UpdateAlpha();
		ShowRedPoint(SkillData.CanUnlockOrUpgrade());
	}

	private void UpdateAlpha()
	{
		if (AlphaChangeWidgets == null)
		{
			return;
		}
		for (int i = 0; i < AlphaChangeWidgets.Length; i++)
		{
			if (AlphaChangeWidgets[i] != null)
			{
				AlphaChangeWidgets[i].alpha = ((!SkillData.IsLocked()) ? 1f : LockAlpha);
			}
		}
	}

	private void DisableAll()
	{
		ShowRedPoint(false);
	}

	public override void OnClickCell()
	{
		if (SkillData != null)
		{
			if (SkillData.GetSkillID() > 0)
			{
				base.OnClickCell();
			}
			else
			{
				UEGlobal.ShowNotify("no rune");
			}
		}
	}

	public bool IsDataInited()
	{
		return SkillData != null;
	}
}
