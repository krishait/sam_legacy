using UnityEngine;

public class DlgWingQuenchingMaterialCell : MonoBehaviour
{
	public UISprite QuenchingMaterial_Icon;

	public UISprite QuenchingTweenMaterial_Icon;

	public GameObject QuenchingMaterialOperationBtns_Node;

	public DlgButton FastBuyMaterial_Btn;

	public DlgButton IncreaseMaterial_Btn;

	public DlgButton ReduceMaterial_Btn;

	public GameObject SelectedEffect_Node;

	public UILabel QuenchingMaterialNum_Label;

	public void ShowOperationBtns(bool isShow)
	{
		if (!(QuenchingMaterialOperationBtns_Node == null) && isShow && QuenchingMaterialOperationBtns_Node != null)
		{
			QuenchingMaterialOperationBtns_Node.gameObject.SetActive(true);
		}
	}
}
