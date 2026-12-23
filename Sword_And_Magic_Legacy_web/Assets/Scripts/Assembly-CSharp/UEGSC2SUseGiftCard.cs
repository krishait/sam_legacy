using GNET.Common;

public class UEGSC2SUseGiftCard : UEGSCmd
{
	public uint size;

	public byte[] num;

	public UEGSC2SUseGiftCard()
		: base(80)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(size);
		for (int i = 0; i < num.Length; i++)
		{
			octetsStreamLE.marshal(num[i]);
		}
		return octetsStreamLE;
	}
}
