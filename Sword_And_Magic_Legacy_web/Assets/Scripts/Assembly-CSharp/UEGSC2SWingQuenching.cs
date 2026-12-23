using GNET.Common;

public class UEGSC2SWingQuenching : UEGSCmd
{
	public int wingTid;

	public int pointIndex;

	public int[] elementWings = new int[5];

	public bool isTypeOnly;

	public UEGSC2SWingQuenching()
		: base(190)
	{
	}

	public override OctetsStreamLE Marshal()
	{
		OctetsStreamLE octetsStreamLE = base.Marshal();
		octetsStreamLE.marshal(wingTid);
		octetsStreamLE.marshal(pointIndex);
		for (int i = 0; i < 5; i++)
		{
			octetsStreamLE.marshal(elementWings[i]);
		}
		octetsStreamLE.marshal(isTypeOnly);
		return octetsStreamLE;
	}
}
