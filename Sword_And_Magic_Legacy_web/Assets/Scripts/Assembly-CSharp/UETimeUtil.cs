using System;

public class UETimeUtil
{
	private static DateTime _startTime = new DateTime(DateTime.Now.Ticks);

	public static int ONE_DAY_START_TIME = 5;

	public static uint GetMilliSecond()
	{
		return (uint)(DateTime.Now - _startTime).TotalMilliseconds;
	}

	public static int GetTime()
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		return (int)(DateTime.UtcNow - dateTime).TotalSeconds;
	}

	public static string GetServerTimeStr()
	{
		return GetTime(GetServDateTime()).ToString();
	}

	public static int GetTime(DateTime dt)
	{
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, dt.Kind);
		return (int)(dt - dateTime).TotalSeconds;
	}

	public static DateTime MakeTime(int time, DateTimeKind kind = DateTimeKind.Unspecified)
	{
		DateTime dateTime;
		switch (kind)
		{
		case DateTimeKind.Utc:
			dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			break;
		case DateTimeKind.Local:
			dateTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc));
			break;
		default:
			dateTime = new DateTime(1970, 1, 1, 0, 0, 0);
			break;
		}
		TimeSpan timeSpan = new TimeSpan((long)time * 10000000L);
		return dateTime + timeSpan;
	}

	public static DateTime UtcToServerTime(int time)
	{
		DateTime result = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		TimeSpan timeSpan = new TimeSpan((long)time * 10000000L);
		result += timeSpan;
		if (UEGlobal.GetGame() != null)
		{
			result = result.AddMinutes(-UEGlobal.GetGame().TimeZonebias);
		}
		return result;
	}

	public static int GetTodayPassSeconds(bool startFrom5 = false)
	{
		if (UEGlobal.GetGame() != null)
		{
			return GetTotalSecondsInDay(UEGlobal.GetGame().GetServLocalTime(), startFrom5);
		}
		return 0;
	}

	public static int GetTotalSecondsInDay(DateTime dataTime, bool startFrom5 = false)
	{
		int num = ((!startFrom5) ? dataTime.Hour : ((dataTime.Hour - ONE_DAY_START_TIME + 24) % 24));
		return num * 3600 + dataTime.Minute * 60 + dataTime.Second;
	}

	public static int GetOneDayTotalSeconds()
	{
		return 86400;
	}

	public static int GetServDaysInMonth(bool startFrom5 = false)
	{
		return DateTime.DaysInMonth(GetServYear(startFrom5), GetServMonth(startFrom5));
	}

	public static DateTime GetServFirstDayInMonth(bool startFrom5 = false)
	{
		return new DateTime(GetServYear(startFrom5), GetServMonth(startFrom5), 1);
	}

	public static int GetServDay(bool startFrom5 = false)
	{
		return GetServLocalTime(startFrom5).Day;
	}

	public static DateTime GetServDateTime()
	{
		if (UEGlobal.GetGame() != null)
		{
			return UEGlobal.GetGame().GetServLocalTime();
		}
		return DateTime.MinValue;
	}

	public static int GetServMonth(bool startFrom5 = false)
	{
		return GetServLocalTime(startFrom5).Month;
	}

	public static int GetServYear(bool startFrom5 = false)
	{
		return GetServLocalTime(startFrom5).Year;
	}

	public static int GetServWeekDay(bool startFrom5 = false)
	{
		if (GetServLocalTime(startFrom5).DayOfWeek == DayOfWeek.Sunday)
		{
			return 7;
		}
		return (int)GetServLocalTime(startFrom5).DayOfWeek;
	}

	public static int GetServHour(bool startFrom5 = false)
	{
		return GetServLocalTime(startFrom5).Hour;
	}

	public static int GetServMinute(bool startFrom5 = false)
	{
		return GetServLocalTime(startFrom5).Minute;
	}

	public static int GetServSecond(bool startFrom5 = false)
	{
		return GetServLocalTime(startFrom5).Second;
	}

	public static int GetWeekdayTotalSeconds(WEEKDAY_TIME weekDayTime)
	{
		return weekDayTime.hour * 3600 + weekDayTime.minute * 60 + weekDayTime.second;
	}

	public static int GetWeekdayIntervalSeconds(WEEKDAY_TIME weekDayTime, DateTime date)
	{
		int num = (int)date.DayOfWeek;
		if (num == 0)
		{
			num = 7;
		}
		int num2 = 0;
		if (weekDayTime.weekday > 0)
		{
			num2 += (weekDayTime.weekday - num) * 3600 * 24;
		}
		num2 += (weekDayTime.hour - date.Hour) * 3600;
		num2 += (weekDayTime.minute - date.Minute) * 60;
		return num2 + (weekDayTime.second - date.Second);
	}

	public static DateTime GetServLocalTime(bool startFrom5 = false)
	{
		DateTime result = DateTime.MinValue;
		if (UEGlobal.GetGame() != null)
		{
			DateTime servLocalTime = UEGlobal.GetGame().GetServLocalTime();
			result = ((!startFrom5) ? servLocalTime : servLocalTime.AddHours(-ONE_DAY_START_TIME));
		}
		return result;
	}

	public static bool InSameDay(int timeStamp1, int timeStamp2, bool startFrom5 = false)
	{
		int day_begin_time = 0;
		if (startFrom5)
		{
			day_begin_time = ONE_DAY_START_TIME * 3600;
		}
		DateTime dayStartTime = GetDayStartTime(timeStamp1, day_begin_time);
		DateTime dayStartTime2 = GetDayStartTime(timeStamp2, day_begin_time);
		return dayStartTime.Equals(dayStartTime2);
	}

	public static bool IsSameDayWithNow(int timeStamp, bool startFrom5 = false)
	{
		if (UEGlobal.GetGame() != null)
		{
			int servGMTTime = UEGlobal.GetGame().GetServGMTTime();
			return InSameDay(timeStamp, servGMTTime, startFrom5);
		}
		return false;
	}

	public static DateTime GetDayStartTime(int timestamp, int day_begin_time)
	{
		DateTime dateTime = MakeTime(timestamp, DateTimeKind.Local);
		int num = dateTime.Hour * 3600 + dateTime.Minute * 60 + dateTime.Second;
		if (num < day_begin_time)
		{
			dateTime = dateTime.AddDays(-1.0);
		}
		return dateTime.AddSeconds(-num).AddSeconds(day_begin_time);
	}

	public static bool InSameWeek(int timeStamp1, int timeStamp2, bool startFrom5 = false)
	{
		int num = 86400;
		if (startFrom5)
		{
			num += ONE_DAY_START_TIME * 3600;
		}
		DateTime weekStartTime = GetWeekStartTime(timeStamp1, num);
		DateTime weekStartTime2 = GetWeekStartTime(timeStamp2, num);
		return weekStartTime.Equals(weekStartTime2);
	}

	public static DateTime GetWeekStartTime(int timestamp, int week_begin_time)
	{
		DateTime dateTime = MakeTime(timestamp, DateTimeKind.Local);
		int num = (int)dateTime.DayOfWeek * 3600 * 24 + dateTime.Hour * 3600 + dateTime.Minute * 60 + dateTime.Second;
		if (num < week_begin_time)
		{
			dateTime = dateTime.AddDays(-7.0);
		}
		return dateTime.AddSeconds(-num).AddSeconds(week_begin_time);
	}

	public static bool InSameMonth(int timeStamp1, int timeStamp2, bool startFrom5 = false)
	{
		int num = 0;
		if (startFrom5)
		{
			num += ONE_DAY_START_TIME * 3600;
		}
		DateTime monthStartTime = GetMonthStartTime(timeStamp1, num);
		DateTime monthStartTime2 = GetMonthStartTime(timeStamp2, num);
		return monthStartTime.Equals(monthStartTime2);
	}

	public static DateTime GetMonthStartTime(int timestamp, int month_begin_time)
	{
		DateTime dateTime = MakeTime(timestamp, DateTimeKind.Local);
		int num = dateTime.Day * 3600 * 24 + dateTime.Hour * 3600 + dateTime.Minute * 60 + dateTime.Second;
		if (num < month_begin_time)
		{
			dateTime = dateTime.AddMonths(-1);
		}
		return dateTime.AddSeconds(-num).AddSeconds(month_begin_time);
	}

	public static bool InOpenTime(DateTime curDateTime, OPEN_TIME[] OpenTimes, ref int waitTime)
	{
		if (false || OpenTimes == null)
		{
			return false;
		}
		bool flag = true;
		bool isLastDay = curDateTime.AddDays(1.0).Month != curDateTime.Month;
		waitTime = 0;
		foreach (OPEN_TIME oPEN_TIME in OpenTimes)
		{
			if (oPEN_TIME == null || oPEN_TIME.open_time_type == 0)
			{
				continue;
			}
			flag = false;
			int num = 0;
			bool flag2 = false;
			switch ((OPEN_TIME.OPEN_TIME_TYPE)oPEN_TIME.open_time_type)
			{
			case OPEN_TIME.OPEN_TIME_TYPE.TIME_DATE:
			{
				bool flag9 = oPEN_TIME.start.Before(curDateTime);
				bool flag10 = oPEN_TIME.end.Before(curDateTime);
				flag2 = flag9 && !flag10;
				if (!flag2)
				{
					DateTime dateTime = new DateTime(oPEN_TIME.start.year, oPEN_TIME.start.month, oPEN_TIME.start.day, oPEN_TIME.start.hour, oPEN_TIME.start.min, 0);
					if (!flag9)
					{
						num = (int)new TimeSpan(dateTime.Ticks - curDateTime.Ticks).TotalSeconds;
					}
					else if (flag10)
					{
						num = 0;
					}
				}
				break;
			}
			case OPEN_TIME.OPEN_TIME_TYPE.TIME_DAY:
			{
				if (oPEN_TIME.end.hour < oPEN_TIME.start.hour || (oPEN_TIME.end.hour == oPEN_TIME.start.hour && oPEN_TIME.end.min < oPEN_TIME.start.min))
				{
					flag2 = oPEN_TIME.start.BeforePerDay(curDateTime) || oPEN_TIME.end.AfterPerDay(curDateTime);
					if (!flag2)
					{
						num = (oPEN_TIME.start.hour - curDateTime.Hour) * 3600 + (oPEN_TIME.start.min - curDateTime.Minute) * 60 - curDateTime.Second;
					}
					break;
				}
				bool flag7 = oPEN_TIME.start.BeforePerDay(curDateTime);
				bool flag8 = oPEN_TIME.end.BeforePerDay(curDateTime);
				flag2 = flag7 && !flag8;
				if (!flag2 && !flag7)
				{
					num = (oPEN_TIME.start.hour - curDateTime.Hour) * 3600 + (oPEN_TIME.start.min - curDateTime.Minute) * 60 - curDateTime.Second;
				}
				break;
			}
			case OPEN_TIME.OPEN_TIME_TYPE.TIME_MONTH:
			{
				bool flag5 = oPEN_TIME.start.BeforePerMonth(curDateTime, isLastDay);
				bool flag6 = oPEN_TIME.end.BeforePerMonth(curDateTime, isLastDay);
				flag2 = flag5 && !flag6;
				if (!flag2)
				{
					if (!flag5)
					{
						num = (oPEN_TIME.start.day - curDateTime.Day) * 3600 * 24 + (oPEN_TIME.start.hour - curDateTime.Hour) * 3600 + (oPEN_TIME.start.min - curDateTime.Minute) * 60 - curDateTime.Second;
					}
					else if (flag6)
					{
						int num2 = DateTime.DaysInMonth(curDateTime.Year, curDateTime.Month);
						num = (num2 + oPEN_TIME.start.day - curDateTime.Day) * 3600 * 24 + (oPEN_TIME.start.hour - curDateTime.Hour) * 3600 + (oPEN_TIME.start.min - curDateTime.Minute) * 60 - curDateTime.Second;
					}
				}
				break;
			}
			case OPEN_TIME.OPEN_TIME_TYPE.TIME_WEEK:
			{
				bool flag3 = oPEN_TIME.start.BeforePerWeek(curDateTime);
				bool flag4 = oPEN_TIME.end.BeforePerWeek(curDateTime);
				flag2 = flag3 && !flag4;
				if (!flag2)
				{
					if (!flag3)
					{
						num = (oPEN_TIME.start.wday - OPEN_TIME.week_map[(int)curDateTime.DayOfWeek]) * 3600 * 24 + (oPEN_TIME.start.hour - curDateTime.Hour) * 3600 + (oPEN_TIME.start.min - curDateTime.Minute) * 60 - curDateTime.Second;
					}
					else if (flag4)
					{
						num = (7 + oPEN_TIME.start.wday - OPEN_TIME.week_map[(int)curDateTime.DayOfWeek]) * 3600 * 24 + (oPEN_TIME.start.hour - curDateTime.Hour) * 3600 + (oPEN_TIME.start.min - curDateTime.Minute) * 60 - curDateTime.Second;
					}
				}
				break;
			}
			}
			if (flag2)
			{
				return true;
			}
			if (waitTime == 0)
			{
				if (num > 0)
				{
					waitTime = num;
				}
			}
			else if (waitTime > num)
			{
				waitTime = num;
			}
		}
		if (flag)
		{
			return true;
		}
		return false;
	}

	public static int GetIntervalDay(DateTime beginTime, DateTime endTime, bool startFrom5 = false)
	{
		if (startFrom5)
		{
			beginTime = beginTime.AddHours(-ONE_DAY_START_TIME);
			endTime = endTime.AddHours(-ONE_DAY_START_TIME);
		}
		TimeSpan value = new TimeSpan(0, -beginTime.Hour, -beginTime.Minute, -beginTime.Second, -beginTime.Millisecond);
		beginTime = beginTime.Add(value);
		TimeSpan value2 = new TimeSpan(0, -endTime.Hour, -endTime.Minute, -endTime.Second, -endTime.Millisecond);
		endTime = endTime.Add(value2);
		return (int)(endTime - beginTime).TotalDays;
	}
}
