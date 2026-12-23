using GNET.Common;

public class UEGSS2CHorcruxInfo : UEGSCmd
{
	public struct HorcruxInfo
	{
		public uint HorcruxID;

		public byte HorcruxLevel;

		public byte[] HorcruxStar;

		public float breakPro;
	}

	public uint tid;

	public byte readnext;

	public short num;

	public HorcruxInfo[] attrs;

	public UEGSS2CHorcruxInfo()
		: base(316)
	{
	}

	public override void UnMarshal(OctetsStreamLE os)
	{
		base.UnMarshal(os);
		tid = os.unmarshal_uint();
		readnext = os.unmarshal_byte();
		if (readnext != 1)
		{
			return;
		}
		num = os.unmarshal_short();
		attrs = new HorcruxInfo[num];
		for (int i = 0; i < attrs.Length; i++)
		{
			attrs[i] = default(HorcruxInfo);
			attrs[i].HorcruxID = os.unmarshal_uint();
			attrs[i].HorcruxLevel = os.unmarshal_byte();
			attrs[i].HorcruxStar = new byte[8];
			for (int j = 0; j < 8; j++)
			{
				attrs[i].HorcruxStar[j] = os.unmarshal_byte();
			}
			attrs[i].breakPro = os.unmarshal_float();
		}
	}
}
