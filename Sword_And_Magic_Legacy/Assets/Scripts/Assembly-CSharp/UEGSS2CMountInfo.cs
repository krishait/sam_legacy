using GNET.Common;

public class UEGSS2CMountInfo : UEGSCmd
{
	public struct MountInfo
	{
		public int mountID;

		public byte mountLevel;

		public byte[] mountStar;

		public int bless;
	}

	public int tid;

	public int switch_tid;

	public byte readnext;

	public short num;

	public MountInfo[] attrs;

	public UEGSS2CMountInfo()
		: base(225)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_int();
		switch_tid = os.unmarshal_int();
		readnext = os.unmarshal_byte();
		if (readnext != 1)
		{
			return;
		}
		num = os.unmarshal_short();
		attrs = new MountInfo[num];
		for (int i = 0; i < attrs.Length; i++)
		{
			attrs[i] = default(MountInfo);
			attrs[i].mountID = os.unmarshal_int();
			attrs[i].mountLevel = os.unmarshal_byte();
			attrs[i].mountStar = new byte[8];
			for (int j = 0; j < 8; j++)
			{
				attrs[i].mountStar[j] = os.unmarshal_byte();
			}
			attrs[i].bless = os.unmarshal_int();
		}
	}
}
