using UnityEngine;

public class DlgSkillCell : DlgTabCell
{
	public UISprite _skillIcon;

	public UESkillRune SkillData;

	public float lockAlhap = 0.2f;

	private Transform mActiveMark;

	private Transform mEffectRootBig;

	private Transform mEffectRootSmall;

	private Transform mEffectRootLine;

	private DlgSkillActive.BranchEffect mLastBranchEffect;

	public void Init(UESkillRune data, bool isCurBranch)
	{
		SkillData = data;
		UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();
		if (data == null || skillRuneMan == null)
		{
			DisableAll();
			if (_skillIcon != null)
			{
				_skillIcon.gameObject.SetActive(false);
			}
			return;
		}
		SkillData = data;
		if (!SkillData.IsRune())
		{
			if (_skillIcon == null)
			{
				_skillIcon = UEMonoTools.GetComponentInChildrenByName<UISprite>(base.gameObject, "Icon");
			}
			if (_skillIcon != null)
			{
				UEUITools.SetSpriteName(_skillIcon, UESkill.GetIconName((uint)SkillData.GetSkillID()));
				_skillIcon.SetGray(SkillData.IsLocked());
			}
		}
		else
		{
			DlgSkillActive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
			if (dialog != null && SkillData.IsLocked())
			{
				_skillIcon.color = dialog.RuneIconUnlockColor;
			}
		}
		if (!isCurBranch)
		{
			DisableAll();
			return;
		}
		ShowRedPoint(SkillData.CanUnlockOrUpgrade());
		mActiveMark = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "ActiveMark");
		if (mActiveMark != null)
		{
			if (SkillData.IsRune())
			{
				mActiveMark.gameObject.SetActive(SkillData.IsActived());
				if (SkillData.IsActived())
				{
					AddBranchEffect();
				}
			}
			else
			{
				mActiveMark.gameObject.SetActive(false);
			}
		}
		UpdateAlpha();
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

	private void AddBranchEffect()
	{
		DlgSkillActive dialog = UEGlobal.GetUIMan().GetDialog<DlgSkillActive>();
		if (dialog == null)
		{
			return;
		}
		DlgSkillActive.BranchEffect branchEffect = dialog.GetBranchEffect();
		if (branchEffect != null && (mLastBranchEffect == null || mLastBranchEffect != branchEffect))
		{
			mLastBranchEffect = branchEffect;
			mEffectRootBig = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "ActiveMark/EffectRootBig");
			mEffectRootSmall = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "ActiveMark/EffectRootSmall");
			mEffectRootLine = UEMonoTools.GetComponentInChildrenByName<Transform>(base.gameObject, "ActiveMark/EffectRootLine");
			if (mEffectRootBig != null)
			{
				UEMonoTools.DestroyAllChildren(mEffectRootBig.gameObject, false);
			}
			if (mEffectRootSmall != null)
			{
				UEMonoTools.DestroyAllChildren(mEffectRootSmall.gameObject, false);
			}
			if (mEffectRootLine != null)
			{
				UEMonoTools.DestroyAllChildren(mEffectRootLine.gameObject, false);
			}
			UEGlobal.AddUIEffect(branchEffect.effetPathBig, mEffectRootBig);
			UEGlobal.AddUIEffect(branchEffect.effetPathSmall, mEffectRootSmall);
			UEGlobal.AddUIEffect(branchEffect.effetPathLine, mEffectRootLine);
		}
	}

	private void DisableAll()
	{
		ShowRedPoint(false);
		if (mActiveMark != null)
		{
			mActiveMark.gameObject.SetActive(false);
		}
	}

	public bool IsDataInited()
	{
		return SkillData != null;
	}

	public override void OnClickCell()
	{
		if (SkillData != null)
		{
			base.OnClickCell();
		}
		else
		{
			UEGlobal.ShowNotify("no rune");
		}
	}
}
