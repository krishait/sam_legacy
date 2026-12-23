public struct UEPlayEndParam
{
	public string LTG;

	public string PID;

	public string ULV;

	public string ULVS;

	public GROWTHY_PLAYEND_GMOD Mod;

	public string PlayedStage;

	public GROWTHY_PLAYEND_PWIN Win;

	public GROWTHY_PLAYEND_PWIN_DTL WinDtl;

	public int SCR;

	public int KMON;

	public int CASH;

	public int GOLD;

	public int EXPR;

	public int PTM;

	public string REP;

	public string IREP;

	public string AUTO;

	public string IID;

	public int CNT;

	public string PGID;

	public string FCID;

	public string FLEV;

	public string STR2;

	public string STR3;

	public string GetItemStr()
	{
		return "[{L_IID:" + IID + ",L_CNT:" + CNT + "}]";
	}

	public string GetFCharStr()
	{
		return "[{L_CID:" + FCID + ",L_LEV:" + FLEV + "}]";
	}
}
