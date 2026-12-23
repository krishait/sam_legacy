using System.IO;

public class ROBOT_CRUISIONG_CONFIG : DATA_CONFIG
{
	public struct CRUISING
	{
		public int type;

		public int param;
	}

	public CRUISING[] cruis = new CRUISING[10];

	public override void load_data(BinaryReader br)
	{
		for (int i = 0; i < cruis.Length; i++)
		{
			cruis[i].type = br.ReadInt32();
			cruis[i].param = br.ReadInt32();
		}
	}
}
