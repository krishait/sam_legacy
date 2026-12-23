using GNET.Common;

public class UEGSC2SMilitaryMedalDecompose : UEGSCmd
{
	public int num;

	public ushort[] slots;

	public UEGSC2SMilitaryMedalDecompose()
		: base(230)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(num);
		for (int i = 0; i < slots.Length; i++)
		{
			octetsStreamLE.marshal(slots[i]);
		}
		return octetsStreamLE;
	}
}
