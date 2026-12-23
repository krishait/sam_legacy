using System.IO;

public class DATA_COMPRESSED : DATA_BASE
{
	public byte[] data;

	public DATA_COMPRESSED(int len)
	{
		data = new byte[len];
	}

	public override void load(Stream s)
	{
		s.Read(data, 0, data.Length);
	}
}
