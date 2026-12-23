using GNET.Common;

public class TaskSubTags
{
	public byte size;

	public uint[] tagsIndex = new uint[32];

	public void UnMarshal(OctetsStreamLE os)
	{
		size = os.unmarshal_byte();
		for (int i = 0; i < size; i++)
		{
			tagsIndex[i] = os.unmarshal_uint();
		}
	}
}
