using System.Collections.Generic;
using UnityEngine;

public class DlgMsgBoxManager : DlgPanel
{
	private const int MAX_POS = 15;

	public GameObject _center;

	public Vector2 _posOffset = new Vector2(20f, -20f);

	public UIPanel _uiPanel;

	private List<DlgMsgBox> mMsgBoxes = new List<DlgMsgBox>();

	private List<DlgMsgBox.MsgBoxPos> mMsgBoxPoses = new List<DlgMsgBox.MsgBoxPos>();

	public DlgMsgBox PopupMsgBox(DlgMsgBox.MB_STYLE dwType, string pszText, string ppszTittle, DlgMsgBox.DelegateMsgBox msgBoxCallBack, bool bBtnPosChange, object info1 = null, object info2 = null, object info3 = null)
	{
		for (int i = 0; i < mMsgBoxes.Count; i++)
		{
			DlgMsgBox dlgMsgBox = mMsgBoxes[i];
			if (dlgMsgBox != null && dlgMsgBox.TitleStr == ppszTittle && dlgMsgBox._text.text == pszText)
			{
				return null;
			}
		}
		DlgMsgBox dlgMsgBox2 = UEGlobal.GetUIMan().OpenDialog<DlgMsgBox>(true);
		dlgMsgBox2.Init(this, ppszTittle, pszText, dwType, bBtnPosChange, msgBoxCallBack, info1, info2, info3);
		dlgMsgBox2.SetParent(_center);
		dlgMsgBox2.SetPos(GetFreePos());
		AddDepth(dlgMsgBox2);
		mMsgBoxes.Add(dlgMsgBox2);
		return dlgMsgBox2;
	}

	public void SetMsgBoxOnTop(DlgMsgBox DlgMsgBox)
	{
		DeleteDepth(DlgMsgBox);
		AddDepth(DlgMsgBox);
	}

	public void Remove(DlgMsgBox DlgMsgBox)
	{
		mMsgBoxes.Remove(DlgMsgBox);
		DeleteDepth(DlgMsgBox);
		ReleasePos(DlgMsgBox._boxPos);
		if (mMsgBoxes.Count == 0)
		{
			UEGlobal.GetUIMan().CloseDialog<DlgMsgBoxManager>();
		}
	}

	private void DeleteDepth(DlgMsgBox DlgMsgBox)
	{
		for (int i = 0; i < mMsgBoxes.Count; i++)
		{
			DlgMsgBox dlgMsgBox = mMsgBoxes[i];
			if (DlgMsgBox.Depth < dlgMsgBox.Depth)
			{
				dlgMsgBox.Depth--;
			}
		}
		DlgMsgBox.Depth = -1;
	}

	private void AddDepth(DlgMsgBox DlgMsgBox)
	{
		int depth = _uiPanel.depth;
		for (int i = 0; i < mMsgBoxes.Count; i++)
		{
			DlgMsgBox dlgMsgBox = mMsgBoxes[i];
			if (dlgMsgBox.Depth > depth)
			{
				depth = dlgMsgBox.Depth;
			}
		}
		DlgMsgBox.Depth = depth + 1;
	}

	private void ReleasePos(DlgMsgBox.MsgBoxPos boxPos)
	{
		if (boxPos != null)
		{
			boxPos.IsInUse = false;
		}
	}

	private DlgMsgBox.MsgBoxPos GetFreePos()
	{
		int num = int.MaxValue;
		for (int i = 0; i < mMsgBoxPoses.Count; i++)
		{
			DlgMsgBox.MsgBoxPos msgBoxPos = mMsgBoxPoses[i];
			if (!msgBoxPos.IsInUse && msgBoxPos.Index < num)
			{
				num = msgBoxPos.Index;
			}
		}
		if (num == int.MaxValue)
		{
			DlgMsgBox.MsgBoxPos msgBoxPos2 = new DlgMsgBox.MsgBoxPos();
			msgBoxPos2.Index = mMsgBoxPoses.Count;
			int num2 = ((msgBoxPos2.Index < 14) ? msgBoxPos2.Index : 14);
			msgBoxPos2.Pos = _posOffset * num2;
			msgBoxPos2.IsInUse = true;
			mMsgBoxPoses.Add(msgBoxPos2);
			return msgBoxPos2;
		}
		mMsgBoxPoses[num].IsInUse = true;
		return mMsgBoxPoses[num];
	}

	public bool HaveRepeatMsg(string title, string desc)
	{
		bool result = false;
		List<DlgMsgBox> list = mMsgBoxes;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].TitleStr == title && list[i].DescStr == desc)
			{
				result = true;
			}
		}
		return result;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mMsgBoxes = null;
		mMsgBoxPoses = null;
	}
}
