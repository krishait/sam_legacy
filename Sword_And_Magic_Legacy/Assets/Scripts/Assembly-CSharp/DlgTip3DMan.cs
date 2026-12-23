using System;
using UEEngine;
using UnityEngine;

public class DlgTip3DMan : DlgPanel
{
	[Serializable]
	public class TipProperty
	{
		public Color msgColor;

		public int bgWidth;

		public Color bgColor;

		public int tweenGroupID;

		public string[] ExceptDialogs;

		public string[] ShowObjNames;

		public string[] HideObjNames;
	}

	public GameObject CellRoot;

	public float StayTime = 3f;

	public float AlphaChangeTime = 1f;

	public TipProperty ServantUpgradeProperty;

	public TipProperty SmallExpProperty;

	public Transform DefaultPos;

	public int MaxCount = 10;

	private GameObject mPromptCellPrefab;

	private UIResPool mResPool;

	private int mCurCount;

	public override void OnInit()
	{
		base.OnInit();
		mPromptCellPrefab = GetDialog<DlgTip3DCell>().gameObject;
		mPromptCellPrefab.transform.parent = base.transform;
		mPromptCellPrefab.SetActive(false);
		mResPool = new UIResPool(base.gameObject, mPromptCellPrefab, MaxCount);
	}

	private void ShowTip(string msg, Vector3 pos, bool is3DPos, TipProperty property)
	{
		if (string.IsNullOrEmpty(msg))
		{
			UELogMan.LogError("msg cannot be null or empty !");
		}
		else
		{
			if (property == null)
			{
				return;
			}
			if (property.ExceptDialogs != null && property.ExceptDialogs.Length > 0)
			{
				for (int i = 0; i < property.ExceptDialogs.Length; i++)
				{
					if (!string.IsNullOrEmpty(property.ExceptDialogs[i]))
					{
						DlgPanel dialog = UEGlobal.GetUIMan().GetDialog(property.ExceptDialogs[i]);
						if (dialog != null && dialog.IsShow())
						{
							return;
						}
					}
				}
			}
			if (!is3DPos)
			{
				if (Camera.main != null && UICamera.currentCamera != null)
				{
					pos = Camera.main.WorldToScreenPoint(pos);
					pos.z = 0f;
					pos = UICamera.currentCamera.ScreenToWorldPoint(pos);
				}
			}
			else if (pos == Vector3.zero && DefaultPos != null)
			{
				pos = DefaultPos.position;
			}
			CreateMessage(msg, pos, property);
		}
	}

	public void ShowServantUpgradeTip(Vector3 worldPos)
	{
		string msg = string.Format(UEGlobal.GetString("SERVANT_UPGRADE_LEVEL"));
		ShowTip(msg, worldPos, false, ServantUpgradeProperty);
	}

	public void ShowSmallExpTip(Vector3 Pos2D, long expInc)
	{
		string msg = "EXP+" + expInc;
		ShowTip(msg, Pos2D, true, SmallExpProperty);
	}

	protected void CreateMessage(string msg, Vector3 pos, TipProperty property)
	{
		if (mCurCount <= MaxCount)
		{
			DlgTip3DCell dlgTip3DCell = CreateCell(msg, property);
			UEMonoTools.SetChildIdentity(CellRoot, dlgTip3DCell.gameObject);
			dlgTip3DCell.transform.position = pos;
			dlgTip3DCell.StartToChange();
		}
	}

	protected DlgTip3DCell CreateCell(string msg, TipProperty property)
	{
		DlgTip3DCell dlgTip3DCell = null;
		if (mResPool != null)
		{
			GameObject res = mResPool.GetRes();
			res.SetActive(true);
			dlgTip3DCell = res.GetComponent<DlgTip3DCell>();
			dlgTip3DCell.Init(msg, property.msgColor, property.bgWidth, property.bgColor, property.tweenGroupID, property.ShowObjNames, property.HideObjNames, StayTime, AlphaChangeTime);
			mCurCount++;
		}
		return dlgTip3DCell;
	}

	public int GetTipCount()
	{
		return mCurCount;
	}

	public void ReleaseTip(DlgTip3DCell dlgTip3DCell)
	{
		if (dlgTip3DCell != null && mResPool != null)
		{
			mResPool.ReleaseRes(dlgTip3DCell.gameObject);
			mCurCount--;
		}
	}
}
