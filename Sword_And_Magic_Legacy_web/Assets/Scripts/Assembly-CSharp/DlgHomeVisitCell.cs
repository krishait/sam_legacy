using GNET.Rpcdata;
using UnityEngine;

public class DlgHomeVisitCell : DlgFoldingScrollCell
{
	public DlgButton visit_Btn;

	public UISprite player_icon;

	public UILabel playerName_Label;

	public UILabel houseNumer_Label;

	public UILabel houseType_Label;

	public UILabel homeVisit_Label;

	public GameObject gift_Node;

	private long role_id;

	public override void OnInit()
	{
		base.OnInit();
		if (visit_Btn != null)
		{
			visit_Btn.SetOnClickCallback(OnVisitBtnClickCallBack);
		}
	}

	public void SetCellInfo(HouseItem data)
	{
		if (data == null)
		{
			return;
		}
		role_id = data.roleid;
		if (gift_Node != null)
		{
			gift_Node.SetActive((data.is_have_gift != 0) ? true : false);
		}
		if (playerName_Label != null)
		{
			playerName_Label.text = UEDataUtil.UnmarshalString(data.role_name);
		}
		if (houseNumer_Label != null)
		{
			houseNumer_Label.text = string.Format(UEGlobal.GetString("HOME_DOOR_NUMBER"), data.house_id);
		}
		if (player_icon != null)
		{
			UEUITools.SetSpriteName(player_icon, UEPlayerUtil.GetHeadIcon(data.prof, data.gender));
		}
		if (homeVisit_Label != null)
		{
			if (data.roleid == UEGlobal.GetHostPlayerID())
			{
				homeVisit_Label.text = UEGlobal.GetString("HOME_GOTO_CELL");
			}
			else
			{
				homeVisit_Label.text = UEGlobal.GetString("HOME_VISIT_CELL");
			}
		}
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan != null)
		{
			DATA_TYPE dt;
			INDOOR_CONFIG iNDOOR_CONFIG = dataMan.GetData((uint)data.indoor_tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as INDOOR_CONFIG;
			if (iNDOOR_CONFIG != null && houseType_Label != null)
			{
				houseType_Label.text = UEGlobal.GetString("HOME_TYPE_" + iNDOOR_CONFIG.home_type);
			}
		}
	}

	private void OnVisitBtnClickCallBack()
	{
		UEC2SCmd.EnterHome(role_id);
	}
}
