using UnityEngine;

internal class DlgFurnitureExit : DlgPanel
{
	public DlgButton leaveFurnitureBtn;

	public GameObject AddVital;

	public int AddVitalTweenID = 2;

	public override void OnInit()
	{
		base.OnInit();
		if (leaveFurnitureBtn != null)
		{
			leaveFurnitureBtn.SetOnClickCallback(leaveFurnitureBtnOnclick);
		}
		if (AddVital != null)
		{
			AddVital.SetActive(false);
		}
	}

	public void SetEventType(FURNITURE_CONFIG.InteractEvent eventType)
	{
	}

	public void PlayAddVitalAction()
	{
		if (AddVital != null)
		{
			AddVital.SetActive(true);
		}
		UEUITools.ResetTween(this, AddVitalTweenID, true);
		UEUITools.PlayTween(this, AddVitalTweenID);
	}

	public void leaveFurnitureBtnOnclick()
	{
		UEC2SCmd.HomeInteractionEnd();
	}
}
