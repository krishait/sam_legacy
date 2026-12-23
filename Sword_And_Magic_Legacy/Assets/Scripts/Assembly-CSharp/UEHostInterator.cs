public class UEHostInterator
{
	private const int LIFE_TOTAL_CNT = 15000;

	private int mLeftCnt;

	public long ObjID { get; set; }

	public INTERACT_TYPE InteractType { get; set; }

	public bool IsDuel { get; set; }

	public int LeftCnt
	{
		get
		{
			return mLeftCnt;
		}
	}

	public UEHostInterator(long id, INTERACT_TYPE type, bool duel = false)
	{
		InteractType = type;
		ObjID = id;
		IsDuel = duel;
		mLeftCnt = 15000;
	}

	public void ResetCnt()
	{
		mLeftCnt = 15000;
	}

	public void Tick(uint deltime)
	{
		mLeftCnt -= (int)deltime;
	}
}
