namespace UEEngine
{
	public abstract class UEScnData
	{
		public ScnDataType DatType { get; private set; }

		public uint ID { get; set; }

		public string Name { get; set; }

		public uint DatSet { get; set; }

		public UEScnData(ScnDataType dt)
		{
			DatType = dt;
		}

		public bool IsDataSet(uint set)
		{
			return (DatSet & (1 << (int)set)) > 0;
		}

		public virtual void UnLoad()
		{
		}

		public virtual void CloneData(UEScnData data)
		{
			Name = data.Name;
			DatSet = data.DatSet;
		}

		public virtual bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			ID = fs.Reader.ReadUInt32();
			Name = EditSLBinary.LoadString(fs);
			DatSet = fs.Reader.ReadUInt32();
			return true;
		}

		public virtual bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			fs.Writer.Write(ID);
			EditSLBinary.SaveString(fs, Name);
			fs.Writer.Write(DatSet);
			return true;
		}

		public virtual bool WriteLog(UETextFile file)
		{
			if (file == null)
			{
				return false;
			}
			file.WriteLine(ID.ToString() + ": " + ID);
			if (!string.IsNullOrEmpty(Name))
			{
				file.WriteLine(Name.ToString() + ": " + Name);
			}
			else
			{
				file.WriteLine("Name: " + Name);
			}
			file.WriteLine(DatSet.ToString() + ": " + DatSet);
			return true;
		}
	}
}
