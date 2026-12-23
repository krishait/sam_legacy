using UnityEngine;

internal class DlgHomeFurnitureCell : DlgScrollCell
{
	public UILabel CmdTidLabel;

	public UISprite furnitureIcon;

	public UILabel furnitureNameLabel;

	public UILabel livableNum;

	public UILabel ownNumLabel;

	public GameObject BuyOneMoreNode;

	public GameObject HaveBuyOneNode;

	public GameObject isUingNode;

	public GameObject CanNotUseNode;

	public GameObject CanUpgradeNode;

	private UECounter mCounter;

	private uint Tid;

	private bool isInShop;

	public void Init(uint dataId, bool isShop)
	{
		mCounter = new UECounter();
		mCounter.period = 1000u;
		mCounter.Reset();
		Tid = dataId;
		isInShop = isShop;
		if (CmdTidLabel != null)
		{
			CmdTidLabel.text = Tid.ToString();
			CmdTidLabel.gameObject.SetActive(UEGlobal.GetConfig().DebugSet.showID);
		}
		Refresh();
	}

	private void Refresh()
	{
		DataMan dataMan = UEGlobal.GetDataMan();
		if (dataMan == null)
		{
			return;
		}
		DATA_TYPE dt;
		FURNITURE_CONFIG fURNITURE_CONFIG = dataMan.GetData(Tid, ID_SPACE.ID_SPACE_CONFIG, out dt) as FURNITURE_CONFIG;
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
		if (fURNITURE_CONFIG == null || homelandMan == null || homelandMan.GetCurrentHouseXML() == null || homeFunitureUpgradeMan == null)
		{
			return;
		}
		if (furnitureIcon != null)
		{
			UEUITools.SetSpriteName(furnitureIcon, UIUtility.GetIconName(fURNITURE_CONFIG.icon_id));
		}
		bool flag = homeFunitureUpgradeMan.CanUpgradeBase(Tid);
		if (BuyOneMoreNode != null && HaveBuyOneNode != null && CanNotUseNode != null && CanUpgradeNode != null)
		{
			if (flag)
			{
				BuyOneMoreNode.SetActive(false);
				HaveBuyOneNode.SetActive(false);
				CanNotUseNode.SetActive(false);
				CanUpgradeNode.SetActive(true);
			}
			else if ((homelandMan.GetCurrentHouseTypeMask() & fURNITURE_CONFIG.home_type) == 0)
			{
				BuyOneMoreNode.SetActive(false);
				HaveBuyOneNode.SetActive(false);
				CanNotUseNode.SetActive(true);
				CanUpgradeNode.SetActive(false);
			}
			else
			{
				CanNotUseNode.SetActive(false);
				CanUpgradeNode.SetActive(false);
				switch (UEHomeFurnitureMan.GetLogicType((UEHomeFurnitureType)fURNITURE_CONFIG.furniture_type))
				{
				case FurnitureLogicType.Normal:
					BuyOneMoreNode.SetActive(true);
					HaveBuyOneNode.SetActive(false);
					break;
				case FurnitureLogicType.SingleFixed:
					if (homelandMan.GetFurnitureNumByTid(Tid)[0] == 0)
					{
						BuyOneMoreNode.SetActive(true);
						HaveBuyOneNode.SetActive(false);
					}
					else
					{
						BuyOneMoreNode.SetActive(false);
						HaveBuyOneNode.SetActive(true);
					}
					break;
				}
			}
		}
		if (furnitureNameLabel != null)
		{
			furnitureNameLabel.text = fURNITURE_CONFIG.name;
		}
		if (livableNum != null)
		{
			livableNum.text = fURNITURE_CONFIG.livable_value.ToString();
		}
		if (ownNumLabel != null && isUingNode != null)
		{
			int[] furnitureNumByTid = homelandMan.GetFurnitureNumByTid(Tid);
			ownNumLabel.text = furnitureNumByTid[1] + "/" + furnitureNumByTid[0];
			ownNumLabel.gameObject.SetActive(furnitureNumByTid[0] > 0 && !flag);
			isUingNode.SetActive(furnitureNumByTid[1] > 0 && !flag);
		}
		if (flag)
		{
			ShowRedPoint(homeFunitureUpgradeMan.CanUpgrade(Tid));
		}
		else if (isInShop)
		{
			ShowRedPoint(homelandMan.isFurnitureCanCompose(Tid));
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null)
		{
			mCounter.IncCounter(UEGlobal.GetTickTime());
			if (mCounter.IsFull())
			{
				Refresh();
				mCounter.Reset();
			}
		}
	}
}
