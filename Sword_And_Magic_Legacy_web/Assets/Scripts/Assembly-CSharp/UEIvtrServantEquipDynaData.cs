using System.IO;

public class UEIvtrServantEquipDynaData
{
	public int ReinforceLv;

	public int ContinueFail;

	public UEIvtrServantEquipDynaData()
	{
	}

	public UEIvtrServantEquipDynaData(UEIvtrServantEquipDynaData dynaData)
	{
		if (dynaData != null)
		{
			ReinforceLv = dynaData.ReinforceLv;
			ContinueFail = dynaData.ContinueFail;
		}
	}

	public bool SetItemInfo(BinaryReader info)
	{
		if (info == null)
		{
			return false;
		}
		ReinforceLv = info.ReadInt32();
		ContinueFail = info.ReadInt32();
		return true;
	}

	public UEIvtrServantEquipDynaData Clone()
	{
		return new UEIvtrServantEquipDynaData(this);
	}
}
