public class BuffPair
{
	public int buffID { get; set; }

	public int level { get; set; }

	public int helphintID { get; set; }

	public BuffPair(int id, int lvl, int help)
	{
		buffID = id;
		level = lvl;
		helphintID = help;
	}
}
