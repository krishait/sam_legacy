using System;
using System.IO;

public class OPEN_TIME
{
	public enum OPEN_TIME_TYPE
	{
		TIME_INVALID = 0,
		TIME_DATE = 1,
		TIME_MONTH = 2,
		TIME_WEEK = 3,
		TIME_DAY = 4
	}

	public struct TimeStruct
	{
		public int year;

		public int month;

		public int day;

		public int hour;

		public int min;

		public int wday;

		public bool After(DateTime time)
		{
			if (year < time.Year)
			{
				return false;
			}
			if (year > time.Year)
			{
				return true;
			}
			if (month < time.Month)
			{
				return false;
			}
			if (month > time.Month)
			{
				return true;
			}
			if (day < time.Day)
			{
				return false;
			}
			if (day > time.Day)
			{
				return true;
			}
			if (hour < time.Hour)
			{
				return false;
			}
			return hour > time.Hour || min > time.Minute;
		}

		public bool Before(DateTime time)
		{
			if (year > time.Year)
			{
				return false;
			}
			if (year < time.Year)
			{
				return true;
			}
			if (month > time.Month)
			{
				return false;
			}
			if (month < time.Month)
			{
				return true;
			}
			if (day > time.Day)
			{
				return false;
			}
			if (day < time.Day)
			{
				return true;
			}
			if (hour > time.Hour)
			{
				return false;
			}
			return hour < time.Hour || min <= time.Minute;
		}

		public bool AfterPerDay(DateTime time)
		{
			if (hour < time.Hour)
			{
				return false;
			}
			return hour > time.Hour || min > time.Minute;
		}

		public bool BeforePerDay(DateTime time)
		{
			if (hour > time.Hour)
			{
				return false;
			}
			return hour < time.Hour || min <= time.Minute;
		}

		public bool AfterPerMonth(DateTime time, bool isLastDay)
		{
			if (day < time.Day)
			{
				return false;
			}
			if (!isLastDay && day > time.Day)
			{
				return true;
			}
			if (hour < time.Hour)
			{
				return false;
			}
			return hour > time.Hour || min > time.Minute;
		}

		public bool BeforePerMonth(DateTime time, bool isLastDay)
		{
			if (day < time.Day)
			{
				return true;
			}
			if (!isLastDay && day > time.Day)
			{
				return false;
			}
			if (hour > time.Hour)
			{
				return false;
			}
			return hour < time.Hour || min <= time.Minute;
		}

		public bool AfterPerWeek(DateTime time)
		{
			int num = week_map[(int)time.DayOfWeek];
			if (wday < num)
			{
				return false;
			}
			if (wday < num)
			{
				return true;
			}
			if (hour < time.Hour)
			{
				return false;
			}
			return hour > time.Hour || min > time.Minute;
		}

		public bool BeforePerWeek(DateTime time)
		{
			int num = week_map[(int)time.DayOfWeek];
			if (wday > num)
			{
				return false;
			}
			if (wday < num)
			{
				return true;
			}
			if (hour > time.Hour)
			{
				return false;
			}
			return hour < time.Hour || min <= time.Minute;
		}
	}

	public static int[] week_map = new int[7] { 7, 1, 2, 3, 4, 5, 6 };

	public int open_time_type;

	public TimeStruct start;

	public TimeStruct end;

	public void load_data(BinaryReader br)
	{
		open_time_type = br.ReadInt32();
		start.year = br.ReadInt32();
		start.month = br.ReadInt32();
		start.day = br.ReadInt32();
		start.hour = br.ReadInt32();
		start.min = br.ReadInt32();
		start.wday = br.ReadInt32();
		end.year = br.ReadInt32();
		end.month = br.ReadInt32();
		end.day = br.ReadInt32();
		end.hour = br.ReadInt32();
		end.min = br.ReadInt32();
		end.wday = br.ReadInt32();
	}
}
