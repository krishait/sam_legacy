using System.IO;

public class WING_QUENCHING_CONFIG : DATA_CONFIG
{
	public class QuenchingPointPosition
	{
		public float x;

		public float y;
	}

	public class WingQuenchingQuality
	{
		public int lowerLimit;

		public int upperLimit;
	}

	public class WingMutateSection
	{
		public int min_count;

		public int max_count;

		public float prob;
	}

	public int fee;

	public int type_only_fee;

	public int quench_point_count;

	public QuenchingPointPosition[] quenchingScreenPoints = new QuenchingPointPosition[10];

	public QuenchingPointPosition selectedQuenchingPoint = new QuenchingPointPosition();

	public WingQuenchingQuality[] quenchingQualities = new WingQuenchingQuality[5];

	public float[] quality_probs = new float[5];

	public float suc_prob_uint;

	public float type_only_suc_prob_uint;

	public uint mutate_mode_id;

	public int can_mutate;

	public WingMutateSection[] mutateSections = new WingMutateSection[5];

	public int consumeItemTid;

	public int consumeItemNum;

	public override void load_data(BinaryReader br)
	{
		fee = br.ReadInt32();
		type_only_fee = br.ReadInt32();
		quench_point_count = br.ReadInt32();
		for (int i = 0; i < quenchingScreenPoints.Length; i++)
		{
			quenchingScreenPoints[i] = new QuenchingPointPosition();
			quenchingScreenPoints[i].x = br.ReadSingle();
			quenchingScreenPoints[i].y = br.ReadSingle();
		}
		selectedQuenchingPoint.x = br.ReadSingle();
		selectedQuenchingPoint.y = br.ReadSingle();
		for (int j = 0; j < quenchingQualities.Length; j++)
		{
			quenchingQualities[j] = new WingQuenchingQuality();
			quenchingQualities[j].lowerLimit = br.ReadInt32();
			quenchingQualities[j].upperLimit = br.ReadInt32();
		}
		for (int k = 0; k < quality_probs.Length; k++)
		{
			quality_probs[k] = br.ReadSingle();
		}
		suc_prob_uint = br.ReadSingle();
		type_only_suc_prob_uint = br.ReadSingle();
		mutate_mode_id = br.ReadUInt32();
		can_mutate = br.ReadInt32();
		for (int l = 0; l < mutateSections.Length; l++)
		{
			mutateSections[l] = new WingMutateSection();
			mutateSections[l].min_count = br.ReadInt32();
			mutateSections[l].max_count = br.ReadInt32();
			mutateSections[l].prob = br.ReadSingle();
		}
		consumeItemTid = br.ReadInt32();
		consumeItemNum = br.ReadInt32();
	}
}
