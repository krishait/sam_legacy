public class EquipAdvanceProp
{
	public int stars;

	public float ratio_init;

	public float ratio_pervious;

	public float ratio_present;

	public int RefineId;

	public int openLevel;

	public bool isCanOpen;

	public EquipAdvanceProp()
	{
		DefaultValue();
	}

	public void DefaultValue()
	{
		stars = 0;
		ratio_init = 0f;
		ratio_pervious = 0f;
		ratio_present = 0f;
		RefineId = 0;
		openLevel = 0;
		isCanOpen = false;
	}
}
