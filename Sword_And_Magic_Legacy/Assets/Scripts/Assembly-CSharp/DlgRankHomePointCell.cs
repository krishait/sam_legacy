using System;
using GNET.Rpcdata;

public class DlgRankHomePointCell : DlgRankCell
{
	public UILabel houseType;

	public UILabel value;

	public DlgButton visit_Btn;

	private uint homeTid;

	private int worldId;

	public override void Init(TopItem data, int rank)
	{
		base.Init(data, rank);
		if (value != null)
		{
			value.text = Math.Abs(data.value).ToString();
		}
		homeTid = (uint)data.show1;
		worldId = (int)data.show2;
		DATA_TYPE dt;
		HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData(homeTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
		if (houseType != null && hOME_CONFIG != null)
		{
			houseType.text = UEGlobal.GetDataMan().GetTextByID((uint)hOME_CONFIG.house_id_name);
		}
		if (visit_Btn != null)
		{
			visit_Btn.SetOnClickCallback(OnVisitBtnClick);
		}
	}

	private void OnVisitBtnClick()
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan != null)
		{
			homelandMan.NavToHome(homeTid, worldId);
			DlgPanel.CloseAll();
		}
	}
}
