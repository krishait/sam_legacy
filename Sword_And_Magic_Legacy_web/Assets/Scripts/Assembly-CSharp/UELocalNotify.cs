using System;
using System.Collections.Generic;
using UEEngine;
using UEPlatform;

public class UELocalNotify
{
	public struct ROLE_CREATE_TIME
	{
		public string Name;

		public int CreateTime;
	}

	private static UELocalNotify mInstance;

	private Dictionary<long, ROLE_CREATE_TIME> mDictRoleCreateTime = new Dictionary<long, ROLE_CREATE_TIME>();

	public static UELocalNotify Get()
	{
		if (mInstance == null)
		{
			mInstance = new UELocalNotify();
		}
		return mInstance;
	}

	public void ClearRoleTimeInfo()
	{
		mDictRoleCreateTime.Clear();
	}

	public void AddRoleCreateTimeInfo(long id, string name, int time)
	{
		if (UENetDef.IsPlayerID(id) && !string.IsNullOrEmpty(name) && !mDictRoleCreateTime.ContainsKey(id))
		{
			ROLE_CREATE_TIME value = new ROLE_CREATE_TIME
			{
				Name = name,
				CreateTime = time
			};
			mDictRoleCreateTime.Add(id, value);
		}
	}

	public void ClearAllNotifies()
	{
		if (UEDistrictConf.IsEnableLocalNotify())
		{
			UEPlatformUtil.Get().CancelLocalNotify();
		}
	}

	public void RegistLocalNotifies()
	{
		if (!UEDistrictConf.IsEnableLocalNotify() || UEGlobal.GetGame() == null || !UEGlobal.GetGame().SyncedServerTime)
		{
			return;
		}
		UELocalNotifyConf config = UEXmlConfigMan.GetInstance().GetConfig<UELocalNotifyConf>(UEXmlConfigMan.ConfigType.LocalNotify);
		if (config != null)
		{
			for (int i = 0; i < config.LstDayRepeatNotify.Count; i++)
			{
				AddDayRepeatNotify(config.LstDayRepeatNotify[i]);
			}
			for (int j = 0; j < config.LstFixDateNotify.Count; j++)
			{
				AddFixDateNotify(config.LstFixDateNotify[j]);
			}
			for (int k = 0; k < config.LstFirstLoginNotify.Count; k++)
			{
				AddFirstLoginNotify(config.LstFirstLoginNotify[k]);
			}
		}
	}

	public void AddDayRepeatNotify(UELocalNotifyConf.DayRepeatNotify notify)
	{
		if (notify != null)
		{
			DateTime dateTime = UETimeUtil.MakeTime(UEGlobal.GetGame().GetServGMTTime(), DateTimeKind.Utc);
			DateTime dateTime2 = new DateTime(2000, 1, 1, notify.Hour, notify.Minute, notify.Second, DateTimeKind.Utc);
			TimeSpan timeSpan = new TimeSpan((long)UEGlobal.GetGame().TimeZonebias * 600000000L);
			dateTime2 += timeSpan;
			DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime2.Hour, dateTime2.Minute, dateTime2.Second, DateTimeKind.Utc);
			if (dateTime3 <= dateTime)
			{
				timeSpan = new TimeSpan(864000000000L);
				dateTime3 += timeSpan;
			}
			UEPlatformUtil.Get().LocalNotify(notify.Content, dateTime3, true);
		}
	}

	public void AddFixDateNotify(UELocalNotifyConf.FixDateNotify notify, bool dayrepeat = false)
	{
		if (notify != null)
		{
			DateTime dateTime = UETimeUtil.MakeTime(UEGlobal.GetGame().GetServGMTTime(), DateTimeKind.Utc);
			TimeSpan timeSpan = new TimeSpan((long)UEGlobal.GetGame().TimeZonebias * 600000000L);
			DateTime dateTime2 = notify.Date + timeSpan;
			if (!(dateTime2 <= dateTime))
			{
				UEPlatformUtil.Get().LocalNotify(notify.Content, dateTime2);
			}
		}
	}

	public void AddFirstLoginNotify(UELocalNotifyConf.FirstLoginNotify notify)
	{
		UELogMan.LogMsg("AddFirstLoginNotify Called!");
		if (notify == null)
		{
			UELogMan.LogMsg("AddFirstLoginNotify notify is null!");
			return;
		}
		long num = ((UEGlobal.GetSession() == null) ? 0 : UEGlobal.GetSession().CharacterID);
		if (num == 0)
		{
			UELogMan.LogMsg("AddFirstLoginNotify currole is null!");
			return;
		}
		Dictionary<long, ROLE_CREATE_TIME>.Enumerator enumerator = mDictRoleCreateTime.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (num == enumerator.Current.Key)
			{
				string name = enumerator.Current.Value.Name;
				DateTime dateTime = UETimeUtil.MakeTime(enumerator.Current.Value.CreateTime, DateTimeKind.Utc);
				UELogMan.LogMsg(string.Format("CurRoleCreateInfo id:{0} utc_date:{1}", num, dateTime.ToString()));
				DateTime dateTime2 = new DateTime(2000, 1, 1, notify.DayBeginHour, notify.DayBeginMinute, 0, DateTimeKind.Utc);
				TimeSpan timeSpan = new TimeSpan((long)UEGlobal.GetGame().TimeZonebias * 600000000L);
				dateTime2 += timeSpan;
				DateTime dateTime3 = new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, dateTime2.Hour, dateTime2.Minute, dateTime2.Second, DateTimeKind.Utc);
				if (dateTime3 < dateTime)
				{
					timeSpan = new TimeSpan(864000000000L);
					dateTime3 += timeSpan;
				}
				timeSpan = new TimeSpan((long)notify.OffsetSeconds * 10000000L);
				DateTime dateTime4 = dateTime3 + timeSpan;
				UELogMan.LogMsg(string.Format("CurRoleNotify utc_date:{0}", dateTime4.ToString()));
				if (!(dateTime4 < DateTime.UtcNow))
				{
					UEPlatformUtil.Get().LocalNotify(string.Format(notify.Content, name), dateTime4);
				}
			}
		}
	}
}
