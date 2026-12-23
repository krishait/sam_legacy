using GNET;

public class DlgHomeNew : DlgPanel
{
	public UILabel homeBoard_Label;

	private string homeBoard_Str;

	public UISprite owner_Icon;

	public UISprite ownerVip_Icon;

	public UILabel ownerName_Label;

	public UILabel ownerLeague_Label;

	private UEGSS2CSyncHouseInfo.house_info homeinfo;

	public UISprite home_Icon;

	public UILabel homeType_Label;

	public override void OnInit()
	{
		base.OnInit();
		if (home_Icon != null)
		{
			home_Icon.spriteName = null;
		}
		if (homeBoard_Label != null)
		{
			homeBoard_Label.text = null;
		}
		if (owner_Icon != null)
		{
			owner_Icon.spriteName = null;
		}
		if (ownerVip_Icon != null)
		{
			ownerVip_Icon.spriteName = null;
		}
		if (ownerName_Label != null)
		{
			ownerName_Label.text = null;
		}
		if (ownerLeague_Label != null)
		{
			ownerLeague_Label.text = null;
		}
		homeBoard_Str = null;
		homeinfo = null;
	}

	public void InitHomeBoard(UEGSS2CSyncHouseInfo.house_info info)
	{
		if (info != null)
		{
			homeinfo = info;
			UEWorld curWorld = UEGlobal.GetCurWorld();
			if (curWorld != null)
			{
				UEC2SCmd.GetHouseInfo(curWorld.InstanceID, homeinfo.house_id);
			}
			UEC2SDlv.QueryHomeBoard(UEGlobal.GetHostPlayerID(), homeinfo.owner_id);
		}
	}

	public void OnQueryMsgReceive(HomeAnnouncementQuery_Re cmd)
	{
		if (cmd == null)
		{
			return;
		}
		homeBoard_Str = UEDataUtil.UnmarshalString(cmd.data);
		if (homeBoard_Label != null)
		{
			homeBoard_Label.text = homeBoard_Str;
		}
		if (owner_Icon != null)
		{
			UEUITools.SetSpriteName(owner_Icon, UEPlayerUtil.GetHeadIcon(cmd.prof, cmd.gender));
		}
		if (ownerVip_Icon != null)
		{
			VIP_CONFIG vipConfig = UEDataUtil.GetVipConfig();
			if (vipConfig != null && homeinfo != null)
			{
				UEUITools.SetSpriteName(ownerVip_Icon, UIUtility.GetIconName((uint)vipConfig.level_conf[homeinfo.vip_level].portrait_path));
			}
		}
		if (ownerName_Label != null && homeinfo != null)
		{
			ownerName_Label.text = homeinfo.owner_name;
		}
		if (ownerLeague_Label != null)
		{
			ownerLeague_Label.text = UEDataUtil.UnmarshalString(cmd.league_name);
		}
	}

	public void OnHouseInfoReceive(UEGSS2CHomeGetHouseInfoRE cmd)
	{
		if (cmd != null && cmd.info != null)
		{
			DATA_TYPE dt;
			HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)cmd.info.tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
			if (home_Icon != null && hOME_CONFIG != null)
			{
				UEUITools.SetSpriteName(home_Icon, UIUtility.GetIconName((uint)hOME_CONFIG.house_id_icon));
			}
			if (homeType_Label != null)
			{
				homeType_Label.text = UEGlobal.GetString("HOME_LANDMARK_TYPE_" + cmd.info.house_type);
			}
		}
	}
}
