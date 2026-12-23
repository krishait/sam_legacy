using UnityEngine;

public class DlgHomeAuctionTypeCell : DlgScrollCell
{
	public GameObject unLockWorld_Node;

	public UILabel unLockHomeTypeLabel;

	public GameObject lockWorld_Node;

	public UILabel lockHomeTypeLabel;

	public void SetHomeType(string type, bool isOpen)
	{
		if (isOpen)
		{
			if (unLockWorld_Node != null)
			{
				unLockWorld_Node.gameObject.SetActive(true);
			}
			if (lockWorld_Node != null)
			{
				lockWorld_Node.gameObject.SetActive(false);
			}
			if (unLockHomeTypeLabel != null && type != null)
			{
				unLockHomeTypeLabel.text = type;
			}
		}
		else
		{
			if (unLockWorld_Node != null)
			{
				unLockWorld_Node.gameObject.SetActive(false);
			}
			if (lockWorld_Node != null)
			{
				lockWorld_Node.gameObject.SetActive(true);
			}
			if (lockHomeTypeLabel != null && type != null)
			{
				lockHomeTypeLabel.text = type;
			}
		}
	}
}
