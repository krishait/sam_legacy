using GNET.Common;

public class FinishedTaskInfo
{
	public uint taskCount;

	public byte[] arrBitset = new byte[2000];

	public void UnMarshal(OctetsStreamLE os)
	{
		taskCount = os.unmarshal_uint();
		for (int i = 0; i < arrBitset.Length; i++)
		{
			arrBitset[i] = os.unmarshal_byte();
		}
	}
}
