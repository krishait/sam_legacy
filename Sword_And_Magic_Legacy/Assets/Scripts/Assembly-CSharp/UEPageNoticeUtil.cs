using UEEngine;

public class UEPageNoticeUtil
{
	public static bool IsAlwaysPopPageNotice()
	{
		if (UEGlobal.GetGame() == null)
		{
			return false;
		}
		int servStamp;
		bool canShowPageNotice = GetCanShowPageNotice(out servStamp);
		int curServStampTime = UEGlobal.GetGame().GetCurServStampTime();
		bool flag = UETimeUtil.InSameDay(servStamp, curServStampTime, true);
		UELogMan.LogMsg("IsAlwaysPopPageNotice: lasthide time: " + servStamp + " currtime: " + curServStampTime);
		if (!flag)
		{
			SetCanShowPageNotice(true);
		}
		return !flag || canShowPageNotice;
	}

	public static void SetCanShowPageNotice(bool isAlways)
	{
		UEGame game = UEGlobal.GetGame();
		UEConfig config = UEGlobal.GetConfig();
		if (game != null && config != null)
		{
			config.GameSet.CanShowPageNotice = isAlways;
			config.GameSet.LastShowPageNoticeTime = game.GetCurServStampTime();
			config.SaveGameConfigs(true);
		}
	}

	public static bool GetCanShowPageNotice(out int servStamp)
	{
		UEConfig config = UEGlobal.GetConfig();
		if (config == null)
		{
			servStamp = 0;
			return false;
		}
		servStamp = config.GameSet.LastShowPageNoticeTime;
		return config.GameSet.CanShowPageNotice;
	}
}
