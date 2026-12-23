public class IncExp
{
	public long expInc { get; set; }

	public long curExp { get; set; }

	public int curLevel { get; set; }

	public IncExp(long expAdd, long exp, int level)
	{
		expInc = expAdd;
		curExp = exp;
		curLevel = level;
	}
}
