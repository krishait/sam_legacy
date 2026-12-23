public class UECounter
{
	public uint counter;

	public uint period;

	public bool pause;

	public bool IsFull()
	{
		return counter >= period;
	}

	public void Reset(bool full = false)
	{
		counter = (full ? period : 0u);
	}

	public bool IncCounter(uint cnt)
	{
		if (!pause)
		{
			counter += cnt;
		}
		return IsFull();
	}

	public void DecCounter(uint cnt)
	{
		if (!pause)
		{
			if (counter <= cnt)
			{
				counter = 0u;
			}
			else
			{
				counter -= cnt;
			}
		}
	}
}
