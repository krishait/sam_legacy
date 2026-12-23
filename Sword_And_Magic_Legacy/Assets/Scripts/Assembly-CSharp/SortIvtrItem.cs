public class SortIvtrItem
{
	public int srcIndex;

	public int dstIndex;

	public SortIvtrItem()
	{
		dstIndex = (srcIndex = 0);
	}

	public SortIvtrItem(int srcIndex, int dstIndex)
	{
		this.srcIndex = srcIndex;
		this.dstIndex = dstIndex;
	}
}
