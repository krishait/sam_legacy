public class UELinkHomeInputCoord : UELinkCoordBase
{
	public override string Name
	{
		get
		{
			return base.Name;
		}
		set
		{
			if (line > 0)
			{
				name = string.Format(UEGlobal.GetString("CHAT_HOME_POS_INVITE"), UEGlobal.GetHostPlayerName()) + string.Format(UEGlobal.GetString("CHAT_COORD_FORMAT_WITH_LINE"), value, (int)pos.x, (int)pos.z, line);
			}
			else
			{
				name = string.Format(UEGlobal.GetString("CHAT_HOME_POS_INVITE"), UEGlobal.GetHostPlayerName()) + string.Format(UEGlobal.GetString("CHAT_COORD_FORMAT"), value, (int)pos.x, (int)pos.z);
			}
		}
	}

	public UELinkHomeInputCoord()
		: base(UEEditItemType.HomeInputCoord)
	{
	}
}
