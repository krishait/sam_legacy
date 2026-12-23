using UnityEngine;

public class DlgGuidNewSkill : DlgChild
{
	public UISprite _skillSp;

	public UILabel _skillName;

	public UILabel _skillDesc;

	public GameObject _main;

	public UILabel _skillType;

	public UISprite _skillPosSp;

	public DlgButton _comfirmBtn;

	public DlgButton _checkBtn;

	public DlgSkillPreview _preview;

	public override void OnInit()
	{
		base.OnInit();
		if (_comfirmBtn != null)
		{
			_comfirmBtn.SetOnClickCallback(ComfirmClickHandler);
		}
		if (_checkBtn != null)
		{
			_checkBtn.SetOnClickCallback(CheckClickHandler);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		if (UEGlobal.GetHelpHintMan() == null)
		{
			return;
		}
		UESkill uESkill = UESkill.CreateSkill(UEGlobal.GetHelpHintMan().GetGuideSkill());
		if (uESkill == null)
		{
			return;
		}
		string desc = string.Empty;
		string compDesc = string.Empty;
		string empty = string.Empty;
		string attackType = string.Empty;
		string actionName = string.Empty;
		string postion = string.Empty;
		string descDetail = string.Empty;
		bool useDetail;
		uESkill.GetDesc(out desc, out compDesc, out empty, out attackType, out actionName, out postion, out useDetail, out descDetail);
		_skillName.text = empty;
		_skillDesc.text = desc;
		_skillType.text = attackType;
		UEUITools.SetSpriteName(_skillSp, uESkill.GetIconName());
		switch (postion)
		{
		case "0":
			_skillPosSp.spriteName = "skill_skillposition1_ico";
			break;
		case "1":
			_skillPosSp.spriteName = "skill_skillposition2_ico";
			break;
		case "2":
			_skillPosSp.spriteName = "skill_skillposition3_ico";
			break;
		case "3":
			_skillPosSp.spriteName = "skill_skillposition4_ico";
			break;
		case "4":
			_skillPosSp.spriteName = "skill_skillposition5_ico";
			break;
		}
		if (!string.IsNullOrEmpty(actionName))
		{
			_preview.PlayActionName(actionName);
			return;
		}
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			_preview.PlaySkillPreview(hostPlayer.Branch, int.Parse(postion), 0);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		if (UEGlobal.GetHelpHintMan() != null)
		{
			UEGlobal.GetHelpHintMan().SetGuideSkill(-1);
		}
	}

	private void ComfirmClickHandler()
	{
		Close();
		UEGlobal.GetUIMan().GetDialog<DlgGuidNewSkillCtrl>().Close();
	}

	private void CheckClickHandler()
	{
		Close();
		UEGlobal.GetUIMan().OpenDialog<DlgSkillMain>();
	}
}
