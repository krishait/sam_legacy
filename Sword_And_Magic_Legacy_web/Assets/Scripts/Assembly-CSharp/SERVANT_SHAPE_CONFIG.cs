using System.IO;

public class SERVANT_SHAPE_CONFIG : DATA_CONFIG
{
	public enum FOLLOW_TYPE
	{
		SURROUND = 0,
		TRAILING = 1,
		FLOAT = 2
	}

	public struct SERVANT_REQ
	{
		public uint req_unlock_servant_id;

		public int req_servant_level;

		public int req_servant_star;
	}

	public uint model_path;

	public FOLLOW_TYPE follow_type;

	public uint luck_skill_id;

	public uint passive_luck_skill_id;

	public uint luck_name_id;

	public SERVANT_REQ[] servant_requires = new SERVANT_REQ[5];

	public float model_ui_scale;

	public float model_ui_offset_y;

	public override void load_data(BinaryReader br)
	{
		model_path = br.ReadUInt32();
		follow_type = (FOLLOW_TYPE)br.ReadInt32();
		luck_skill_id = br.ReadUInt32();
		passive_luck_skill_id = br.ReadUInt32();
		luck_name_id = br.ReadUInt32();
		for (int i = 0; i < servant_requires.Length; i++)
		{
			servant_requires[i].req_unlock_servant_id = br.ReadUInt32();
			servant_requires[i].req_servant_level = br.ReadInt32();
			servant_requires[i].req_servant_star = br.ReadInt32();
		}
		model_ui_scale = br.ReadSingle();
		model_ui_offset_y = br.ReadSingle();
	}
}
