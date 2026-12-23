public class DlgCreateRoleCell : DlgGridCell
{
	public UILabel _roleName;

	public UISprite _icon;

	public UISprite _nameUp;

	public UISprite _nameDown;

	public UILabel _profName;

	public int Prof { get; private set; }

	public int Gender { get; private set; }

	public void SetProf(int prof, int gender)
	{
		Prof = prof;
		Gender = gender;
		if (gender < 0)
		{
			Gender = ((prof == 4) ? 1 : 0);
		}
		if (_nameUp != null)
		{
			UEUITools.SetSpriteName(_nameUp, GetProfNameSprite());
		}
		if (_nameDown != null)
		{
			UEUITools.SetSpriteName(_nameDown, GetProfNameSprite(false));
		}
		if (_profName != null)
		{
			_profName.text = UEPlayerUtil.GetProfessionName(Prof);
		}
		UEUITools.SetSpriteName(_icon, UEPlayerUtil.GetHeadIcon(Prof, Gender));
	}

	public string GetProfNameSprite(bool isUp = true)
	{
		switch (Prof)
		{
		case 1:
			return (!isUp) ? "create_ZS_btn_down" : "create_ZS_btn_up";
		case 2:
			return (!isUp) ? "create_SM_btn_down" : "create_SM_btn_up";
		case 3:
			return (!isUp) ? "create_FS_btn_down" : "create_FS_btn_up";
		case 4:
			return (!isUp) ? "create_WN_btn_down" : "create_WN_btn_up";
		case 5:
			return (!isUp) ? "create_YX_btn_down" : "create_YX_btn_up";
		case 6:
			return (!isUp) ? "create_XC_btn_down" : "create_XC_btn_up";
		default:
			return string.Empty;
		}
	}

	public string GetHeadIcon()
	{
		UELoginRoleConf config = UEXmlConfigMan.GetInstance().GetConfig<UELoginRoleConf>(UEXmlConfigMan.ConfigType.LoginRole);
		if (config != null)
		{
			UELoginRoleConf.CreateRoleInfo createRoleInfo = config.GetCreateRoleInfo(Prof, Gender);
			if (createRoleInfo != null)
			{
				return createRoleInfo.icon;
			}
		}
		return string.Empty;
	}
}
