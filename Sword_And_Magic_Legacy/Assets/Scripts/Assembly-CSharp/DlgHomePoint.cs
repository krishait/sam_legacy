using System;
using System.Collections.Generic;

public class DlgHomePoint : DlgPanel
{
	private class HomePointData
	{
		public string name;

		public string type;

		public int value;

		public HomePointData(string inputname, string inputType, int inputvale)
		{
			name = inputname;
			type = inputType;
			value = inputvale;
		}
	}

	private List<HomePointData> infos = new List<HomePointData>();

	public DlgScrollView view;

	public UILabel TotalNumLabel;

	public override void OnInit()
	{
		base.OnInit();
		if (view == null)
		{
			return;
		}
		GetHomePointList();
		if (infos != null && infos.Count > 0)
		{
			view.Show();
			view.Init(infos.Count, OnCreateFurnitureCallBack);
			view.UpdateView();
		}
		if (TotalNumLabel != null)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan != null)
			{
				int num = (int)homelandMan.GetHostHomeLivable();
				TotalNumLabel.text = num.ToString();
			}
		}
	}

	private void OnCreateFurnitureCallBack(DlgGridCell cell, int index)
	{
		DlgHomePointCell dlgHomePointCell = cell as DlgHomePointCell;
		if (dlgHomePointCell != null && infos != null && index < infos.Count)
		{
			dlgHomePointCell.SetNameAndValue(infos[index].name, infos[index].type, infos[index].value);
		}
	}

	private void GetHomePointList()
	{
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		UEHomeSuitMan homeSuitMan = UEGlobal.GetHomeSuitMan();
		infos.Clear();
		if (furnitureMan == null || homelandMan == null || homeSuitMan == null)
		{
			return;
		}
		if (!homelandMan.IsHostHaveHome() || !homelandMan.IsHostHaveLandMark())
		{
			UEGlobal.ShowNotify(UEGlobal.GetString("HOME_NO_INDOOR_OR_LANDMARK"));
			return;
		}
		INDOOR_CONFIG hostInDoorTemplate = homelandMan.GetHostInDoorTemplate();
		HOME_CONFIG hostLandMarkTemplate = homelandMan.GetHostLandMarkTemplate();
		HOME_COMFORT_CONFIG.ComfortConfig comfortInfo = homelandMan.GetComfortInfo();
		List<UEHomeSuitMan.HomeSuitShowInfo> homelivableShowList = homeSuitMan.GetHomelivableShowList();
		List<uint> haveBuyFurnitureTid = furnitureMan.GetHaveBuyFurnitureTid();
		if (hostLandMarkTemplate != null && hostLandMarkTemplate.livable_point > 0)
		{
			HomePointData item = new HomePointData(UEGlobal.GetDataMan().GetTextByID((uint)hostLandMarkTemplate.house_id_name), UEGlobal.GetString("HOME_LIVABLE_TYPE_LANDMARK"), hostLandMarkTemplate.livable_point);
			infos.Add(item);
		}
		if (hostInDoorTemplate != null && hostInDoorTemplate.livable_point > 0)
		{
			HomePointData item2 = new HomePointData(UEGlobal.GetString("HOME_TYPE_" + hostInDoorTemplate.home_type), UEGlobal.GetString("HOME_LIVABLE_TYPE_INDOOR"), hostInDoorTemplate.livable_point);
			infos.Add(item2);
		}
		if (comfortInfo != null)
		{
			float hostHomeLivable = homelandMan.GetHostHomeLivable();
			if (UEGlobal.GetDataMan() != null)
			{
				string textByID = UEGlobal.GetDataMan().GetTextByID((uint)comfortInfo.name);
				float num = hostHomeLivable / comfortInfo.coefficient * (1f - comfortInfo.coefficient);
				int num2 = (int)Math.Ceiling(num);
				if (num > 0f)
				{
					HomePointData item3 = new HomePointData(textByID, string.Empty, -num2);
					infos.Add(item3);
				}
			}
		}
		if (homelivableShowList != null)
		{
			for (int i = 0; i < homelivableShowList.Count; i++)
			{
				UEHomeSuitMan.HomeSuitShowInfo homeSuitShowInfo = homelivableShowList[i];
				if (homeSuitShowInfo.livableNum > 0)
				{
					HomePointData item4 = new HomePointData(homeSuitShowInfo.SuitName, homeSuitShowInfo.currentUsingCount + "/" + homeSuitShowInfo.AllCount, homeSuitShowInfo.livableNum);
					infos.Add(item4);
				}
			}
		}
		if (haveBuyFurnitureTid == null)
		{
			return;
		}
		for (int j = 0; j < haveBuyFurnitureTid.Count; j++)
		{
			DATA_TYPE dt;
			FURNITURE_CONFIG fURNITURE_CONFIG = UEGlobal.GetDataMan().GetData(haveBuyFurnitureTid[j], ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
			if (fURNITURE_CONFIG != null && fURNITURE_CONFIG.livable_value > 0)
			{
				HomePointData item5 = new HomePointData(fURNITURE_CONFIG.name, homeSuitMan.GetSuitStyleNameByFurnitureId(haveBuyFurnitureTid[j]), fURNITURE_CONFIG.livable_value);
				infos.Add(item5);
			}
		}
	}
}
