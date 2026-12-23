public class UEPlayerInfo
{
	public class OnlineState
	{
		public const int ONLINE_STATE_UNKNOWN = -2;

		public const int ONLINE_STATE_OFFLINE = -1;

		public const int ONLINE_STATE_ONLINE = 65535;
	}

	public int prof;

	public int gender;

	public int level;

	public int line;

	public long leagueID;

	public UEPlayerInfo()
	{
		prof = 0;
		gender = 0;
		level = 0;
		line = -2;
		leagueID = 0L;
	}

	public bool IsOnline()
	{
		return line >= 0;
	}
}
