using UnityEngine;

public class DlgBossTarget : DlgTarget
{
	public GameObject effectNode;

	public GameObject BeforeBroken;

	public GameObject AfterBroken;

	public string effectPath;

	public float BreakWaringValue = 0.2f;

	private bool BreakWaring;

	private int preHpIndex;

	public override void ShowSkillProgress(bool forward, float totalTime, float currentTime, string skillName)
	{
		base.ShowSkillProgress(forward, totalTime, currentTime, skillName);
		if (effectNode != null)
		{
			UEGlobal.AddUIEffect(effectPath, effectNode.transform);
		}
	}

	public override void HideSkillProgress()
	{
		base.HideSkillProgress();
		if (effectNode != null)
		{
			UEGlobal.GetUIMan().ReleaseEffect(effectPath);
		}
	}

	public override void InterruptSkill()
	{
		base.InterruptSkill();
		if (effectNode != null)
		{
			UEGlobal.GetUIMan().ReleaseEffect(effectPath);
		}
	}

	protected override void UpdateTargetNpc(long iTargetID)
	{
		base.UpdateTargetNpc(iTargetID);
		if (_breakValue.gameObject.activeSelf)
		{
			if (_breakValue.value > 0f)
			{
				if (AfterBroken != null)
				{
					AfterBroken.SetActive(false);
				}
				if (BeforeBroken != null)
				{
					BeforeBroken.SetActive(true);
				}
			}
			else
			{
				if (AfterBroken != null && !AfterBroken.activeSelf)
				{
					AfterBroken.SetActive(true);
					UEUITools.ResetTween(AfterBroken, 51, true, true);
					UEUITools.PlayTween(AfterBroken, 51);
				}
				if (BeforeBroken != null)
				{
					BeforeBroken.SetActive(false);
				}
			}
			if (_breakValue.value <= BreakWaringValue)
			{
				if (!BreakWaring)
				{
					UEUITools.PlayTween(BeforeBroken, 50);
					BreakWaring = true;
				}
			}
			else if (BreakWaring)
			{
				UEUITools.ResetTween(BeforeBroken, 50, true, true);
				BreakWaring = false;
			}
		}
		if (!ChangeTarget && preHpIndex != 0 && preHpIndex != _hpBar.CurHpIndex)
		{
			UEUITools.PlayTween(_hpBar.gameObject, 52);
		}
		preHpIndex = _hpBar.CurHpIndex;
	}

	public override void OnShow()
	{
		base.OnShow();
		if (BeforeBroken != null && BeforeBroken.activeInHierarchy)
		{
			UEUITools.PlayTween(BeforeBroken, -2);
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		preHpIndex = 0;
	}
}
