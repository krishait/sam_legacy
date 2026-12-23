using System;
using System.Collections.Generic;
using UnityEngine;

public class DlgMessageCenter : DlgPanel
{
	[Serializable]
	public class MessageTypeIcon
	{
		public UEMessageCenterMan.MessageType MessageType = UEMessageCenterMan.MessageType.None;

		public string BgPath;

		public string IconPath;
	}

	public DlgGridView _gridView;

	public List<UEMessageCenterMan.UEMessageProperty> mGridTypeList;

	public MessageTypeIcon[] Icons;

	private const string mEffectPath = "Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang";

	private UEMessageCenterMan.MessageType mNewMessageType = UEMessageCenterMan.MessageType.None;

	public override void OnShow()
	{
		base.OnShow();
		UpdataMessage();
	}

	public void UpdataMessage()
	{
		UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
		if (messageCenter != null)
		{
			mGridTypeList = messageCenter.PropertyList;
		}
		if (mGridTypeList == null || mGridTypeList.Count == 0)
		{
			Close();
			return;
		}
		bool flag = true;
		for (int i = 0; i < mGridTypeList.Count; i++)
		{
			if (!mGridTypeList[i].isNull())
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			Close();
		}
		else if (_gridView != null)
		{
			_gridView.Init(mGridTypeList.Count, CreateBallHandler, ClickBallHandler);
			_gridView.UpdateView();
		}
	}

	public void AddMessage(UEMessageCenterMan.UEMessageProperty property)
	{
		mNewMessageType = property.Type;
		UpdataMessage();
	}

	private void CreateBallHandler(DlgGridCell cell, int index)
	{
		UISprite cellComponent = cell.GetCellComponent<UISprite>(0);
		UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
		if (Icons != null)
		{
			for (int i = 0; i < Icons.Length; i++)
			{
				if (Icons[i] != null && index >= 0 && index < mGridTypeList.Count && Icons[i].MessageType == mGridTypeList[index].Type)
				{
					if (cellComponent != null && !string.IsNullOrEmpty(Icons[i].BgPath))
					{
						UEUITools.SetSpriteName(cellComponent, Icons[i].BgPath);
					}
					if (cellComponent2 != null && !string.IsNullOrEmpty(Icons[i].IconPath))
					{
						UEUITools.SetSpriteName(cellComponent2, Icons[i].IconPath);
					}
					break;
				}
			}
		}
		switch (mGridTypeList[index].Type)
		{
		}
		if (mNewMessageType == mGridTypeList[index].Type)
		{
			Transform cellComponent3 = cell.GetCellComponent<Transform>(2);
			if (cellComponent3 != null)
			{
				UEGlobal.AddUIEffect("Effect&UI&Prefabs&UI_DianJin_Jin_BaoGuang", cellComponent3);
			}
			mNewMessageType = UEMessageCenterMan.MessageType.None;
		}
	}

	private void ClickBallHandler(DlgGridCell cell, int index)
	{
		if (UEGlobal.IsServerCentral())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("ARENA_FORBID"));
		}
		else if (UEPlayerUtil.IsHostInChaosMazeMap())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("GENERAL_OP_FORBID"));
		}
		else if (mGridTypeList.Count > index)
		{
			UEMessageCenterMan.UEMessageProperty uEMessageProperty = mGridTypeList[index];
			uEMessageProperty = mGridTypeList[index];
			if (!uEMessageProperty.isNull() && uEMessageProperty.Type == UEMessageCenterMan.MessageType.Invite)
			{
				UEGlobal.GetUIMan().OpenDialog<DlgMessageCenterList>();
				return;
			}
			UEMessageCenterMan messageCenter = UEGlobal.GetMessageCenter();
			if (messageCenter != null)
			{
				messageCenter.ClickProperty(uEMessageProperty);
			}
			UpdataMessage();
		}
		else
		{
			UpdataMessage();
		}
	}

	public Vector3 GetNextBallPos()
	{
		if (_gridView != null)
		{
			return _gridView.GetNextPos(false);
		}
		return Vector3.zero;
	}
}
