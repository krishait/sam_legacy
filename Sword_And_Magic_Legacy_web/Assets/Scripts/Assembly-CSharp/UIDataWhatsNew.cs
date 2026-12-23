using System;

public class UIDataWhatsNew : UIDataBase
{
	public const int MAX_COMMON_TEXT_COUNT = 20;

	public string name;

	public bool isshow;

	public string BeginTime;

	public string EndTime;

	public string descTitle;

	public string Texture1;

	public string Texture2;

	public string Texture3;

	public string Texture4;

	public string Texture5;

	public string desc;

	public int button1;

	public int button2;

	public int button3;

	public int button4;

	public int button5;

	public string buttonText1;

	public string buttonText2;

	public string buttonText3;

	public string buttonText4;

	public string buttonText5;

	public string[] commondesc = new string[20];

	public DateTime BeginDateTime;

	public DateTime EndDateTime;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadStringByID();
		isshow = ((ReadInt() != 0) ? true : false);
		BeginTime = ReadString();
		EndTime = ReadString();
		descTitle = ReadStringByID();
		Texture1 = ReadString();
		Texture2 = ReadString();
		Texture3 = ReadString();
		Texture4 = ReadString();
		Texture5 = ReadString();
		desc = ReadStringByID();
		button1 = ReadInt();
		buttonText1 = ReadStringByID();
		button2 = ReadInt();
		buttonText2 = ReadStringByID();
		button3 = ReadInt();
		buttonText3 = ReadStringByID();
		button4 = ReadInt();
		buttonText4 = ReadStringByID();
		button5 = ReadInt();
		buttonText5 = ReadStringByID();
		for (int i = 0; i < 20; i++)
		{
			commondesc[i] = ReadStringByID();
		}
		SetDateTime();
		return true;
	}

	public bool DoesCurrentTimeDisplay()
	{
		DateTime servDateTime = UETimeUtil.GetServDateTime();
		if (CommonUtility.CompareDateTime(servDateTime, BeginDateTime) < 0 || CommonUtility.CompareDateTime(servDateTime, EndDateTime) > 0)
		{
			return false;
		}
		return true;
	}

	private void SetDateTime()
	{
		BeginDateTime = CommonUtility.ConverStringToDateTime(BeginTime);
		EndDateTime = CommonUtility.ConverStringToDateTime(EndTime);
		if (EndDateTime == DateTime.MinValue)
		{
			EndDateTime = DateTime.MinValue;
		}
	}
}
