using System.IO;

public class UEIvtrMedalDynaData
{
	public int reinforceLv;

	public uint[] addon_props = new uint[6];

	public UEIvtrMedalDynaData()
	{
	}

	public UEIvtrMedalDynaData(UEIvtrMedalDynaData dynaData)
	{
		if (dynaData != null)
		{
			reinforceLv = dynaData.reinforceLv;
			for (int i = 0; i < addon_props.Length; i++)
			{
				addon_props[i] = dynaData.addon_props[i];
			}
		}
	}

	public bool SetItemInfo(BinaryReader info)
	{
		if (info == null)
		{
			return false;
		}
		reinforceLv = info.ReadInt32();
		for (int i = 0; i < addon_props.Length; i++)
		{
			addon_props[i] = (uint)info.ReadInt32();
		}
		return true;
	}

	public UEIvtrMedalDynaData Clone()
	{
		return new UEIvtrMedalDynaData(this);
	}
}
