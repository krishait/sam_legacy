public class UEService
{
	private bool _endInNextTick;

	public long nidSevNPC { get; set; }

	private bool CheckNPCAvailable()
	{
		if (!IsInteracting())
		{
			return false;
		}
		UENPC nPC = UEGlobal.GetNPC(nidSevNPC);
		if (nPC != null)
		{
			return nPC.DistToHost <= 5f;
		}
		return false;
	}

	public void Tick(uint deltime)
	{
		if (IsInteracting())
		{
			if (_endInNextTick)
			{
				EndServece();
			}
			else if (!CheckNPCAvailable())
			{
				EndServece();
			}
		}
	}

	public bool IsInteracting()
	{
		return nidSevNPC != 0;
	}

	public void PrepareService()
	{
	}

	public bool BeginNPCService(UENPC npc)
	{
		return true;
	}

	public bool BeginNPCService(long nid)
	{
		UENPC nPC = UEGlobal.GetNPC(nid);
		if (nPC == null)
		{
			return false;
		}
		return BeginNPCService(nPC);
	}

	public bool BeginSelfService(uint tidNPC)
	{
		return false;
	}

	public void EndServece()
	{
	}
}
