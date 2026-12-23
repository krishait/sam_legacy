using UnityEngine;

public class DlgAwakeInfoCell : DlgScrollCell
{
	public UILabel Name;

	public UISprite ServantAvatar;

	public DlgGridView StarView;

	public UILabel StarNumLabel;

	public UILabel ServantLevelLabel;

	public DlgCheckBox AchiveCheckBox;

	public AWAKE_LUCKY_CONFIG.servant AwakeConf;

	public UEHostServant.ServantItem Item;

	public bool MeetDemand;

	public void Init(AWAKE_LUCKY_CONFIG.servant baseAwakeData)
	{
		if (baseAwakeData == null)
		{
			return;
		}
		AwakeConf = baseAwakeData;
		Item = ((UEGlobal.GetHostServant() == null) ? null : UEGlobal.GetHostServant().GetServantItem((uint)baseAwakeData.id));
		MeetDemand = true;
		if (Item == null)
		{
			return;
		}
		if (StarView != null)
		{
			StarView.Init(5, OnCreateStarCell);
			StarView.UpdateView();
		}
		if (Name != null)
		{
			Name.text = Item.GetName();
		}
		if (StarNumLabel != null)
		{
			if (AwakeConf.star > 0)
			{
				StarNumLabel.text = Item.StarNum + "/" + AwakeConf.star;
				if (Item.StarNum >= AwakeConf.star)
				{
					StarNumLabel.color = Color.green;
				}
				else
				{
					StarNumLabel.color = Color.red;
					MeetDemand = false;
				}
			}
			else
			{
				StarNumLabel.text = Item.StarNum.ToString();
				StarNumLabel.color = Color.green;
			}
		}
		if (ServantLevelLabel != null)
		{
			if (AwakeConf.level > 0)
			{
				ServantLevelLabel.text = Item.Level + "/" + AwakeConf.level;
				if (Item.Level >= AwakeConf.level)
				{
					ServantLevelLabel.color = Color.green;
				}
				else
				{
					ServantLevelLabel.color = Color.red;
					MeetDemand = false;
				}
			}
			else
			{
				ServantLevelLabel.text = Item.Level.ToString();
				ServantLevelLabel.color = Color.green;
			}
		}
		if (ServantAvatar != null)
		{
			string icon = Item.GetIcon();
			if (!string.IsNullOrEmpty(icon))
			{
				UEUITools.SetSpriteName(ServantAvatar, icon);
			}
		}
		if (AchiveCheckBox != null)
		{
			AchiveCheckBox.LockClick(true, LockType.None);
			if (MeetDemand)
			{
				AchiveCheckBox.SetChecked(true);
			}
			else
			{
				AchiveCheckBox.SetChecked(false);
			}
		}
	}

	private void OnCreateStarCell(DlgGridCell cell, int index)
	{
		if (cell != null)
		{
			Transform cellComponent = cell.GetCellComponent<Transform>(0);
			if (Item != null)
			{
				cellComponent.gameObject.SetActive(Item.StarNum > index);
			}
		}
	}
}
