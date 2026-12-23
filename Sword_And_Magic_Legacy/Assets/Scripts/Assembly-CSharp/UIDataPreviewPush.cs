public class UIDataPreviewPush : UIDataBase
{
	public string title;

	public string bgPath;

	public string desc;

	public bool isShowTime;

	public string timeDesc;

	public bool isShowCountdown;

	public string countdownDesc;

	public string beginTime;

	public string endTime;

	public int timeType;

	public int delay;

	public int period;

	public int linkOperateId;

	public int layer;

	public float priority;

	public int triggerType;

	public int triggerParam;

	public int limitType;

	public int limitParam;

	public int limitThreshold;

	protected override bool ReadData()
	{
		base.ReadData();
		title = ReadStringByID();
		bgPath = ReadString();
		desc = ReadStringByID();
		isShowTime = ReadInt() == 1;
		timeDesc = ReadStringByID();
		isShowCountdown = ReadInt() == 1;
		countdownDesc = ReadStringByID();
		beginTime = ReadString();
		endTime = ReadString();
		timeType = ReadInt();
		delay = ReadInt();
		period = ReadInt();
		linkOperateId = ReadInt();
		layer = ReadInt();
		priority = ReadFloat();
		triggerType = ReadInt();
		triggerParam = ReadInt();
		limitType = ReadInt();
		limitParam = ReadInt();
		limitThreshold = ReadInt();
		return true;
	}
}
