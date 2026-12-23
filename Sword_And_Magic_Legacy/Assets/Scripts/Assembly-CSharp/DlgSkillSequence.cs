using System.Collections.Generic;
using UnityEngine;

public class DlgSkillSequence : DlgChild
{
	public class SkillNode
	{
		public int skillId;

		public int preId;

		public int nextId;

		public uint activeTime;
	}

	public DlgGridView _skillGridView;

	public UIPlayTween _hidePlayTween;

	private UEShortcutSkill mShortCut;

	private int mSkillId;

	private int mcurrIndex;

	private bool isLastSkill;

	public List<SkillNode> skillList = new List<SkillNode>();

	public void ShowSkillSeq(UEShortcutSkill shortcut, int skillId)
	{
		if (shortcut == null)
		{
			Hide();
			return;
		}
		if (shortcut.GetShortcutCellDic().Count <= 1)
		{
			Hide();
			return;
		}
		isLastSkill = shortcut.IsEndSkill(skillId);
		UESkill uESkill = ((UEGlobal.GetHostUserSkill() == null) ? null : UEGlobal.GetHostUserSkill().GetSkill(skillId));
		mSkillId = skillId;
		Show();
		UpdateSkillGrid(shortcut);
		List<DlgGridCell> cellList = _skillGridView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgSkillSequenceCell component = cellList[i].GetComponent<DlgSkillSequenceCell>();
			if (component != null)
			{
				if (uESkill != null && uESkill.IsInstant() && isLastSkill)
				{
					component._playTween.onFinished.Add(new EventDelegate(playToHide));
				}
				else
				{
					component._playTween.onFinished.Clear();
				}
				component.PlayTween();
			}
		}
	}

	public void StopSkill(int skillId)
	{
		if (mShortCut != null && mShortCut.IsEndSkill(skillId))
		{
			playToHide();
		}
	}

	public void playToHide()
	{
		List<DlgGridCell> cellList = _skillGridView.GetCellList();
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgSkillSequenceCell component = cellList[i].GetComponent<DlgSkillSequenceCell>();
			if (component == null)
			{
				continue;
			}
			if (i != 0)
			{
				component._hideTweenPostion.from = cellList[i].transform.localPosition;
				component._hideTweenPostion.to = cellList[0].transform.localPosition;
				if (i == cellList.Count - 1)
				{
					component._hideTweenPostion.AddOnFinished(TweenFinish);
				}
				else
				{
					component._hideTweenPostion.onFinished.Clear();
				}
			}
			component.HideLine();
		}
		_hidePlayTween.ResetTween(true);
		_hidePlayTween.Play(true);
	}

	private void TweenFinish()
	{
		_hidePlayTween.ResetTween(true);
		_hidePlayTween.StopAll();
		Hide();
	}

	private void UpdateSkillGrid(UEShortcutSkill shortcut)
	{
		if (shortcut != mShortCut)
		{
			_hidePlayTween.StopAll();
			_hidePlayTween.ResetTween(true);
			mShortCut = shortcut;
			SortSkill();
			mcurrIndex = 0;
			for (int i = 0; i < skillList.Count; i++)
			{
				if (skillList[i].skillId == mSkillId)
				{
					mcurrIndex = i;
				}
			}
			_skillGridView.Init(skillList.Count, createSkillCell);
			_skillGridView.UpdateView();
			Vector3 localPosition = _skillGridView.transform.localPosition;
			localPosition.x = -skillList.Count * 30;
			_skillGridView.transform.localPosition = localPosition;
		}
		else
		{
			mcurrIndex = 0;
			for (int j = 0; j < skillList.Count; j++)
			{
				if (skillList[j].skillId == mSkillId)
				{
					mcurrIndex = j;
				}
			}
			_skillGridView.UpdateView();
		}
		List<DlgGridCell> cellList = _skillGridView.GetCellList();
		for (int k = 0; k < cellList.Count; k++)
		{
			DlgSkillSequenceCell component = cellList[k].GetComponent<DlgSkillSequenceCell>();
			if (!(component != null))
			{
				continue;
			}
			if (k < mcurrIndex)
			{
				component.UseState = DlgSkillSequenceCell.USE_STATE.complete;
			}
			else if (k == mcurrIndex)
			{
				component.UseState = DlgSkillSequenceCell.USE_STATE.isUsing;
			}
			else if (k == mcurrIndex + 1)
			{
				component.UseState = DlgSkillSequenceCell.USE_STATE.canUse;
				if (k >= 0 && k < skillList.Count)
				{
					component.ActiveTime = skillList[k].activeTime / 1000;
				}
			}
			else if (k > mcurrIndex + 1)
			{
				component.UseState = DlgSkillSequenceCell.USE_STATE.unUse;
			}
			component.UpdateInfo();
			component._hideTweenPostion.enabled = false;
		}
	}

	private void createSkillCell(DlgGridCell cell, int index)
	{
		DlgSkillSequenceCell component = cell.GetComponent<DlgSkillSequenceCell>();
		if (!(component == null))
		{
			switch (index)
			{
			case 0:
				component._finishIndexSp.spriteName = "Main_Skillsequence_GoldOne";
				component._unfinishIndexSp.spriteName = "Main_Skillsequence_GrayOne";
				break;
			case 1:
				component._finishIndexSp.spriteName = "Main_Skillsequence_GoldTwo";
				component._unfinishIndexSp.spriteName = "Main_Skillsequence_GrayTwo";
				break;
			case 2:
				component._finishIndexSp.spriteName = "Main_Skillsequence_GoldThree";
				component._unfinishIndexSp.spriteName = "Main_Skillsequence_GrayThree";
				break;
			case 3:
				component._finishIndexSp.spriteName = "Main_Skillsequence_GoldFour";
				component._unfinishIndexSp.spriteName = "Main_Skillsequence_GrayFour";
				break;
			case 4:
				component._finishIndexSp.spriteName = "Main_Skillsequence_GoldFive";
				component._unfinishIndexSp.spriteName = "Main_Skillsequence_GrayFive";
				break;
			}
			if (index == skillList.Count - 1)
			{
				component.isEnd = true;
			}
			else
			{
				component.isEnd = false;
			}
		}
	}

	private void SortSkill()
	{
		SkillNode value = null;
		Dictionary<int, SkillNode> dictionary = new Dictionary<int, SkillNode>();
		Dictionary<int, ShortcutCellData>.Enumerator enumerator = mShortCut.GetShortcutCellDic().GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (!dictionary.ContainsKey(enumerator.Current.Key))
			{
				SkillNode skillNode = new SkillNode();
				skillNode.skillId = enumerator.Current.Key;
				skillNode.preId = enumerator.Current.Value.baseData.premiseSkillId;
				skillNode.activeTime = enumerator.Current.Value.baseData.premiseSkillActiveTime;
				skillNode.nextId = -1;
				dictionary.Add(enumerator.Current.Key, skillNode);
			}
		}
		Dictionary<int, SkillNode>.Enumerator enumerator2 = dictionary.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			if (enumerator2.Current.Value.preId > 0)
			{
				SkillNode value2;
				dictionary.TryGetValue(enumerator2.Current.Value.preId, out value2);
				if (value2 != null)
				{
					value2.nextId = enumerator2.Current.Key;
				}
			}
			else
			{
				value = enumerator2.Current.Value;
			}
		}
		skillList.Clear();
		skillList.Add(value);
		while (value != null && value.nextId > 0)
		{
			dictionary.TryGetValue(value.nextId, out value);
			if (value != null)
			{
				skillList.Add(value);
			}
		}
	}

	public override void OnHide()
	{
		base.OnHide();
		_hidePlayTween.StopAll();
		if (!(_skillGridView != null))
		{
			return;
		}
		List<DlgGridCell> cellList = _skillGridView.GetCellList();
		if (cellList == null)
		{
			return;
		}
		for (int i = 0; i < cellList.Count; i++)
		{
			DlgSkillSequenceCell component = cellList[i].GetComponent<DlgSkillSequenceCell>();
			if (component != null)
			{
				component.clear();
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		skillList = null;
	}
}
