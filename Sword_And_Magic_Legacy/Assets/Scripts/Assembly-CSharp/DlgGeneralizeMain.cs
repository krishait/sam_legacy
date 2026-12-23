using UnityEngine;

public class DlgGeneralizeMain : DlgPanel
{
	public DlgSimpleTabView TabView;

	private DlgGeneralize GeneralizeChild;

	private DlgGeneralizeBind GeneralizeBindChild;

	public UILabel TipLabel;

	public GameObject Cell2;

	public override void OnInit()
	{
		base.OnInit();
		TabView.Init(TabSelect);
		TabView.UpdateView(0);
		int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
		UeHostSpread spreadInfo = UEGlobal.GetSpreadInfo();
		if (hostPlayerLevel >= 35)
		{
			if (spreadInfo.mInfo == null || (spreadInfo != null && spreadInfo.mInfo != null && spreadInfo.mInfo.leader == null))
			{
				if (TipLabel != null)
				{
					TipLabel.gameObject.SetActive(true);
				}
				if (Cell2 != null)
				{
					Cell2.SetActive(false);
				}
			}
			else if (spreadInfo != null && spreadInfo.mInfo != null && spreadInfo.mInfo.leader != null && spreadInfo.mInfo.leader.timeout <= UEGlobal.GetGame().GetServGMTTime())
			{
				if (TipLabel != null)
				{
					TipLabel.gameObject.SetActive(false);
				}
				if (Cell2 != null)
				{
					Cell2.SetActive(false);
				}
			}
			else if (spreadInfo != null && spreadInfo.mInfo != null && spreadInfo.mInfo.leader != null && spreadInfo.mInfo.leader.timeout > UEGlobal.GetGame().GetServGMTTime())
			{
				if (TipLabel != null)
				{
					TipLabel.gameObject.SetActive(false);
				}
				if (Cell2 != null)
				{
					Cell2.SetActive(true);
				}
			}
		}
		else if (spreadInfo != null && spreadInfo.mInfo != null && spreadInfo.mInfo.leader != null && spreadInfo.mInfo.leader.timeout <= UEGlobal.GetGame().GetServGMTTime())
		{
			if (TipLabel != null)
			{
				TipLabel.gameObject.SetActive(false);
			}
			if (Cell2 != null)
			{
				Cell2.SetActive(false);
			}
		}
		else
		{
			if (TipLabel != null)
			{
				TipLabel.gameObject.SetActive(false);
			}
			if (Cell2 != null)
			{
				Cell2.SetActive(true);
			}
		}
	}

	private void TabSelect(DlgGridCell cell, int index)
	{
		switch (index)
		{
		case 0:
			if (GeneralizeBindChild != null)
			{
				GeneralizeBindChild.Close();
				GeneralizeBindChild = null;
			}
			GeneralizeChild = UEGlobal.GetUIMan().OpenDialog<DlgGeneralize>();
			break;
		case 1:
			if (GeneralizeChild != null)
			{
				GeneralizeChild.Close();
				GeneralizeChild = null;
			}
			GeneralizeBindChild = UEGlobal.GetUIMan().OpenDialog<DlgGeneralizeBind>();
			break;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (GeneralizeChild != null)
		{
			GeneralizeChild.Close();
		}
		if (GeneralizeBindChild != null)
		{
			GeneralizeBindChild.Close();
		}
	}
}
