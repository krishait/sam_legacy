using System.Collections.Generic;

public class UENormalPack : UEInventory
{
	public const int CAN_USE_CHECK_INTERVAL = 1000;

	private List<int> _canUseCheckSet;

	private UECounter _counter;

	public UENormalPack()
	{
		_counter = new UECounter();
	}

	public override bool Init(int size, IVTR_TYPE ivtrType = IVTR_TYPE.IVTR_INVALID)
	{
		_counter.period = 1000u;
		return base.Init(size, ivtrType);
	}

	public override void Release()
	{
		base.Release();
	}

	public override void DoTick()
	{
		if (_counter.IncCounter(UEGlobal.GetGame().TickTime))
		{
			CheckItemCanUseNotify();
			_counter.Reset();
		}
		base.DoTick();
	}

	private void OnPackUpdate(IVTR_TYPE packType, bool isReload, int slot)
	{
		if (IsReady() && mIvtrType == packType && isReload)
		{
		}
	}

	private void CheckItemCanUseNotify()
	{
		if (_canUseCheckSet.Count != 0)
		{
		}
	}
}
