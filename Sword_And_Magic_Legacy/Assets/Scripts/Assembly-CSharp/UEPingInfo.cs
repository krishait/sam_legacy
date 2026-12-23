public struct UEPingInfo
{
	public float BeginTime;

	public float EndTime;

	public float GetPing()
	{
		float num = (EndTime - BeginTime) * 1000f;
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}
}
