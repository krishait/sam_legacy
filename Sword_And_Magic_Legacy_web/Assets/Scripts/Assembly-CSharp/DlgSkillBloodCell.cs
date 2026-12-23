using UnityEngine;

public class DlgSkillBloodCell : DlgTabCell
{
	public UESkillBlood SkillData;

	public UISprite _skillIcon;

	public float lockAlhap = 0.2f;

	private Transform mUnLockMark;

	private Transform mLockMark;

	private Transform mActiveMark;

	public void Init(UESkillBlood data)
	{
		if (data == null)
		{
			return;
		}
		SkillData = data;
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
			mUnLockMark.gameObject.SetActive(!SkillData.IsLocked() && !SkillData.Active);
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
				mActiveMark.gameObject.SetActive(SkillData.Active);
			}
			else
			{
				mActiveMark.gameObject.SetActive(false);
			}
		}
		ShowRedPoint(SkillData.CanUnlockOrUpgrade());
	}

	private void UpdateAlpha()
	{
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		TweenAlpha component = base.gameObject.GetComponent<TweenAlpha>();
		if (SkillData != null && hostPlayer != null && !(component == null))
		{
			if (SkillData.IsRune() && SkillData.IsLocked() && SkillData.GetUnlockLevel() > hostPlayer.Level)
			{
				component.to = lockAlhap;
			}
			else
			{
				component.to = 1f;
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
