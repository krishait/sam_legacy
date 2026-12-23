public class UEJapanUtil
{
	public static void ReportDownLoadConfirm()
	{
		string eventName = "2_Start_CDNStart";
		ReportPoint(eventName, UEJapanDef.PointType.ROCKS, "Start");
	}

	public static void ReportDownLoadFinish()
	{
		string eventName = "3_Start_CDNSuccess";
		ReportPoint(eventName, UEJapanDef.PointType.ROCKS, "Start");
	}

	public static void ReportRoleEvent(int prof, int gender, bool isCreate)
	{
		string roleEventName = GetRoleEventName(prof, gender, isCreate);
		if (isCreate)
		{
			ReportCreateRole();
		}
		ReportPoint(roleEventName, UEJapanDef.PointType.ROCKS, "Character");
	}

	public static void ReportActivity(int id)
	{
		string text = null;
		switch (id)
		{
		case 2:
			text = "21_Attendance_Con";
			break;
		case 3:
			text = "21_Coupon_\"Index\"";
			break;
		default:
			text = string.Empty;
			break;
		}
		ReportPoint(text, UEJapanDef.PointType.ROCKS, "Bonus");
	}

	public static void ReportGameJoin5rocks()
	{
		string eventName = "205_0_Login_GameJoin";
		ReportPoint(eventName, UEJapanDef.PointType.ROCKS, "Login");
	}

	public static void ReportGameJoinAppFlyer()
	{
		string eventName = "9_Start_GameJoin";
		ReportPoint(eventName, UEJapanDef.PointType.APPFLYER);
	}

	public static void ReportSignIn()
	{
		string eventName = "21_Attendance";
		ReportPoint(eventName, UEJapanDef.PointType.ROCKS, "Bonus");
	}

	public static void ReportCreateRole()
	{
		string eventName = "8_Start_Character";
		ReportPoint(eventName, UEJapanDef.PointType.ROCKS, "Start");
		ReportPoint(eventName, UEJapanDef.PointType.APPFLYER);
	}

	public static void ReportTaskComplete(uint id)
	{
		string eventName = null;
		switch (id)
		{
		case 209u:
			eventName = "220_Task_Guide_Stage_0";
			break;
		case 221u:
			eventName = "220_Task_Guide_Stage_1";
			break;
		case 158u:
			eventName = "220_Task_Guide_Stage_2";
			break;
		}
		ReportPoint(eventName, UEJapanDef.PointType.APPFLYER);
	}

	public static void ReportStartServer()
	{
		string eventName = "7_Start_Sever";
		ReportPoint(eventName, UEJapanDef.PointType.ROCKS, "Start");
	}

	public static void ReportOpenChargeDlg()
	{
		string eventName = "221_Open_Charge_Dialog";
		ReportPoint(eventName, UEJapanDef.PointType.APPFLYER);
	}

	private static void ReportPoint(string eventName, UEJapanDef.PointType pointType = UEJapanDef.PointType.ROCKS, string eventCategory = null)
	{
		if (!string.IsNullOrEmpty(eventName))
		{
			if (!string.IsNullOrEmpty(eventCategory))
			{
				string[] array = new string[2];
				int num = (int)pointType;
				array[0] = num.ToString();
				array[1] = eventCategory;
				SDKMan.GetInstance().ReportClientEvent(eventName, array);
			}
			else
			{
				string[] array2 = new string[1];
				int num2 = (int)pointType;
				array2[0] = num2.ToString();
				SDKMan.GetInstance().ReportClientEvent(eventName, array2);
			}
		}
	}

	public static string GetRoleEventName(int prof, int gender, bool isCreate)
	{
		switch (prof)
		{
		case 1:
			if (isCreate)
			{
				switch (gender)
				{
				case 0:
					return "211_Character_W_M_C";
				case 1:
					return "212_Character_W_F_C";
				}
			}
			else
			{
				switch (gender)
				{
				case 0:
					return "211_Character_W_M_D";
				case 1:
					return "212_Character_W_F_D";
				}
			}
			break;
		case 2:
			if (isCreate)
			{
				switch (gender)
				{
				case 0:
					return "213_Character_R_M_C";
				case 1:
					return string.Empty;
				}
			}
			else
			{
				switch (gender)
				{
				case 0:
					return "213_Character_R_M_D";
				case 1:
					return string.Empty;
				}
			}
			break;
		case 3:
			if (isCreate)
			{
				switch (gender)
				{
				case 0:
					return "214_Character_M_M_C";
				case 1:
					return "215_Character_M_F_C";
				}
			}
			else
			{
				switch (gender)
				{
				case 0:
					return "214_Character_M_M_D";
				case 1:
					return "215_Character_M_F_D";
				}
			}
			break;
		case 4:
			if (isCreate)
			{
				switch (gender)
				{
				case 0:
					return string.Empty;
				case 1:
					return "216_Character_D_F_C";
				}
			}
			else
			{
				switch (gender)
				{
				case 0:
					return string.Empty;
				case 1:
					return "216_Character_D_F_D";
				}
			}
			break;
		case 5:
			if (isCreate)
			{
				switch (gender)
				{
				case 0:
					return "217_Character_A_M_C";
				case 1:
					return "218_Character_A_F_C";
				}
			}
			else
			{
				switch (gender)
				{
				case 0:
					return "217_Character_A_M_D";
				case 1:
					return "218_Character_A_F_D";
				}
			}
			break;
		case 6:
			if (isCreate)
			{
				switch (gender)
				{
				case 0:
					return "219_Character_N_F_C";
				case 1:
					return "219_Character_N_F_C";
				}
			}
			else
			{
				switch (gender)
				{
				case 0:
					return "219_Character_N_F_D";
				case 1:
					return "219_Character_N_F_D";
				}
			}
			break;
		}
		return string.Empty;
	}

	public static string GetIconNameByPlatformType(JAPAN_LOGIN_TYPE type)
	{
		switch (type)
		{
		case JAPAN_LOGIN_TYPE.GUEST:
			return "ico_guest";
		case JAPAN_LOGIN_TYPE.FACEBOOK:
			return "ico_facebook";
		case JAPAN_LOGIN_TYPE.TWITTER:
			return "icon_twitte";
		case JAPAN_LOGIN_TYPE.GOOGLEPLAY:
			return "ico_google";
		default:
			return "ico_guest";
		}
	}
}
