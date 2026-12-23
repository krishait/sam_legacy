namespace UEEngine
{
	public class UETerrData
	{
		public TERRAINDATA_TYPE TDatType { get; private set; }

		public uint ID { get; set; }

		public UETerrData(TERRAINDATA_TYPE type)
		{
			TDatType = type;
		}

		public virtual void Update()
		{
		}

		public virtual void UnLoad()
		{
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			ID = fs.Reader.ReadUInt32();
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(ID);
			return true;
		}

		public static UETerrData CreateTerrData(TERRAINDATA_TYPE type)
		{
			UETerrData result = null;
			if (type == TERRAINDATA_TYPE.CONVEX_HULL)
			{
				result = new UECollide();
			}
			return result;
		}
	}
}
