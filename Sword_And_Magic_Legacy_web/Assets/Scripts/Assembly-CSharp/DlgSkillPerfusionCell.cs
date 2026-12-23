using UnityEngine;

public class DlgSkillPerfusionCell : DlgTabCell
{
	public UISprite _skillIcon;

	public UESkillRune SkillData;

	public int skillType;

	public GameObject SelectedEffect_Node;

	public GameObject SelectedEffect_Node2;

	public void Init(UESkillRune data, int Type)
	{
		SkillData = data;
		skillType = Type;
		UESkillRuneMan skillRuneMan = UEGlobal.GetSkillRuneMan();
		if (data == null || skillRuneMan == null)
		{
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
			if (_skillIcon == null)
			{
				_skillIcon = UEMonoTools.GetComponentInChildrenByName<UISprite>(base.gameObject, "Icon");
			}
			if (_skillIcon != null)
			{
				_skillIcon.spriteName = null;
				_skillIcon.SetGray(true);
			}
		}
	}

	public bool IsDataInited()
	{
		return SkillData != null;
	}

	public void AddSelectedEffect(string path, string path1, bool isAnim)
	{
		if (SelectedEffect_Node != null)
		{
			UEMonoTools.DestroyAllChildren(SelectedEffect_Node, false);
			UEMonoTools.DestroyAllChildren(SelectedEffect_Node2, false);
			if (path != null)
			{
				UEGlobal.AddUIEffect(path, SelectedEffect_Node.transform);
			}
			if (path1 != null)
			{
				UEGlobal.AddUIEffect(path1, SelectedEffect_Node2.transform);
			}
			if (isAnim)
			{
				UEUITools.ResetTween(this, 7, true);
				UEUITools.PlayTween(this, 7);
			}
			else
			{
				UEUITools.ResetTween(this, 7, false);
				UEUITools.StopTween(base.gameObject, 7);
			}
		}
	}

	public void DeleteSelectedEffect()
	{
		if (SelectedEffect_Node != null)
		{
			UEMonoTools.DestroyAllChildren(SelectedEffect_Node, false);
			UEMonoTools.DestroyAllChildren(SelectedEffect_Node2, false);
			UEUITools.ResetTween(this, 7, false);
			UEUITools.StopTween(base.gameObject, 7);
		}
	}
}
