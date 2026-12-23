public class UEBubbleDecalMan
{
	private static UEBubbleDecalMan instance;

	public UEBubbleDecalList NumDecalList;

	public UEBubbleDecalList SelfNumDecalList;

	public UEBubbleDecalList CritDecalList;

	public UEBubbleDecalList OtherDecalList;

	public UEBubbleDecalList MoneyDecalList;

	public UEBubbleDecalList BuffDecalList;

	private UEBubbleDecalMan()
	{
		NumDecalList = new UEBubbleDecalList(10, UEBubbleDecal.DecalType.num);
		SelfNumDecalList = new UEBubbleDecalList(10, UEBubbleDecal.DecalType.num);
		CritDecalList = new UEBubbleDecalList(10, UEBubbleDecal.DecalType.Crit);
		OtherDecalList = new UEBubbleDecalList(10, UEBubbleDecal.DecalType.other);
		MoneyDecalList = new UEBubbleDecalList(10, UEBubbleDecal.DecalType.money);
		BuffDecalList = new UEBubbleDecalList(10, UEBubbleDecal.DecalType.buff);
	}

	public static UEBubbleDecalMan GetInstance()
	{
		if (instance == null)
		{
			instance = new UEBubbleDecalMan();
		}
		return instance;
	}

	public void ShowBubbleDecal(UEBubbleDecalList.BubbleArg arg)
	{
		if ((arg._type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_SKILL_DAMAGE) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN || (arg._type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_HITMISSED) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			if (arg._idFrom == UEGlobal.GetHostPlayerID())
			{
				NumDecalList.BubbleText(arg);
			}
			else
			{
				SelfNumDecalList.BubbleText(arg);
			}
		}
		else if ((arg._type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_BLOCK) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			OtherDecalList.BubbleText(arg);
		}
		else if ((arg._type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_PIERCE) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN || (arg._type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_CRITICAL_STRIKE) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			CritDecalList.BubbleText(arg);
		}
		else if ((arg._type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_GAIN_MONEY) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			MoneyDecalList.BubbleText(arg);
		}
		else if ((arg._type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_BUFF) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN || (arg._type & UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_HEAL) != UEBubbleDecalList.BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			BuffDecalList.BubbleText(arg);
		}
		else
		{
			OtherDecalList.BubbleText(arg);
		}
	}

	public void Release()
	{
		NumDecalList.Clear();
		NumDecalList = null;
		SelfNumDecalList.Clear();
		SelfNumDecalList = null;
		CritDecalList.Clear();
		CritDecalList = null;
		OtherDecalList.Clear();
		OtherDecalList = null;
		MoneyDecalList.Clear();
		MoneyDecalList = null;
		BuffDecalList.Clear();
		BuffDecalList = null;
		instance = null;
	}
}
