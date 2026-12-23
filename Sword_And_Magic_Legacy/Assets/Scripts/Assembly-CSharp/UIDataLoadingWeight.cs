public class UIDataLoadingWeight : UIDataBase
{
	public string name;

	public int ImgWeight0;

	public int ImgWeight1;

	public int ImgWeight2;

	public int ImgWeight3;

	public int ImgWeight4;

	public int ImgWeight5;

	public int ImgWeight6;

	public int ImgWeight7;

	public int ImgWeight8;

	public int ImgWeight9;

	protected override bool ReadData()
	{
		base.ReadData();
		name = ReadString();
		ImgWeight0 = ReadInt();
		ImgWeight1 = ReadInt();
		ImgWeight2 = ReadInt();
		ImgWeight3 = ReadInt();
		ImgWeight4 = ReadInt();
		ImgWeight5 = ReadInt();
		ImgWeight6 = ReadInt();
		ImgWeight7 = ReadInt();
		ImgWeight8 = ReadInt();
		ImgWeight9 = ReadInt();
		return true;
	}
}
