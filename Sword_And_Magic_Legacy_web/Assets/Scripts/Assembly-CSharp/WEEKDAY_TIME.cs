using System;
using System.IO;

public struct WEEKDAY_TIME
{
	public sbyte weekday;

	public byte second;

	public byte minute;

	public byte hour;

	public bool IsValid()
	{
		return weekday != 0;
	}

	public uint GetInt()
	{
		return (uint)((weekday << 24) | (hour << 16) | (minute << 8) | second);
	}

	public void FromInt(uint value)
	{
		weekday = (sbyte)((value & 0xFF000000u) >> 24);
		hour = (byte)((value & 0xFF0000) >> 16);
		minute = (byte)((value & 0xFF00) >> 8);
		second = (byte)(value & 0xFF);
	}

	public void load_data(BinaryReader br)
	{
		FromInt(br.ReadUInt32());
	}

	public bool TimeIsOver(DateTime date)
	{
		if (weekday > 0 && weekday <= 7)
		{
			int num = (int)date.DayOfWeek;
			if (num == 0)
			{
				num = 7;
			}
			if (num < weekday)
			{
				return false;
			}
			if (num > weekday)
			{
				return true;
			}
		}
		if (hour >= 0 && hour <= 23)
		{
			if (date.Hour < hour)
			{
				return false;
			}
			if (date.Hour > hour)
			{
				return true;
			}
		}
		if (minute >= 0 && minute <= 59)
		{
			if (date.Minute < minute)
			{
				return false;
			}
			if (date.Minute > minute)
			{
				return true;
			}
		}
		if (second >= 0 && second <= 59)
		{
			if (date.Second < second)
			{
				return false;
			}
			if (date.Second > second)
			{
				return true;
			}
		}
		return true;
	}
}
