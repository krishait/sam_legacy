public class UEHostDuel
{
	public enum DUEL_STATE
	{
		DUEL_STATE_NONE = 0,
		DUEL_STATE_PREPARE = 1,
		DUEL_STATE_FIGHTING = 2
	}

	private UECounter mCntPrepare = new UECounter();

	public int CashAdd { get; private set; }

	public int VipGiftReceived { get; private set; }

	public void Tick(uint deltime)
	{
	}
}
