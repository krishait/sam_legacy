using UnityEngine;

public class DlgEquipReinforce : DlgPanel
{
	public DlgGridView _starView;

	public GameObject _centerInfo;

	public UILabel _nameLabel;

	public UILabel _currentReinforceLv;

	public UILabel _nextReinforceLv;

	public DlgGridView _attributeGrid;

	public UILabel _haveNumLabel;

	public UILabel _needNumLabel;

	public DlgButton _buyBtn;

	public UILabel _needMoneyLabel;

	public DlgButton _reinforceBtn;

	public UILabel _probability;

	public string _starSucessEffect;

	public string _nameSucessEffect;

	public Transform _nameEffectNode;

	public DlgButton _itemBtn;

	public UIPlayTween _playTween1;

	public UIPlayTween _playTween2;

	public UIPlayTween _playTween3;

	public UIPlayTween _playTween4;

	public DlgSimpleGridView _equipGridView;

	public DlgInventoryItem _dlgIvtrItem;

	public GameObject _noEquipTip;

	public GameObject NormalCon;

	public GameObject UpperlimitCon;

	private int _curSelectIndex = -1;

	private UEIvtrEquip _curEquipItem;

	private const int MAX_ATTRI_NUM = 3;

	public const int MAX_STAR_NUM = 10;

	private DlgEquipReinforceAttribute[] ReinforceAttris = new DlgEquipReinforceAttribute[3];

	private UISprite[] StarArray = new UISprite[10];

	private Transform[] StarEffectNode = new Transform[10];

	private string[] StarSp = new string[12];

	private bool centerInfoVisible;

	private UEInventory bagPack;

	private UECounter mCounter;

	private bool needTcik;

	private float timeCount;

	private const float detailTime = 0f;

	public override void OnInit()
	{
		base.OnInit();
		mCounter = new UECounter();
		mCounter.period = 500u;
		mCounter.pause = false;
		StarSp[0] = "Common_Star_Green";
		StarSp[1] = "Common_Star_Blue";
		StarSp[2] = "Common_Star_Purple";
		StarSp[3] = "Common_Star_Gold";
		StarSp[4] = "Common_Star_Green1";
		StarSp[5] = "Common_Star_Blue1";
		StarSp[6] = "Common_Star_Purple1";
		StarSp[7] = "Common_Star_Gold1";
		StarSp[8] = "Common_Star_Green2";
		StarSp[9] = "Common_Star_Blue2";
		StarSp[10] = "Common_Star_Purple2";
		StarSp[11] = "Common_Star_Gold2";
		bagPack = UEGlobal.GetHostPack(IVTR_TYPE.IVTR_EQUIP_PACK);
		_playTween2.resetOnPlay = true;
		_playTween3.resetOnPlay = true;
		_attributeGrid.Init(3, CreateAttribute);
		_attributeGrid.UpdateView();
		_starView.Init(10, CreateStar);
		_starView.UpdateView();
		_equipGridView.Init(OnCreateItemCell, OnClickItemCell);
		_reinforceBtn.SetOnClickCallback(ReinforceBtnClick);
		_itemBtn.SetOnClickCallback(ItemBtnClick);
		_buyBtn.SetOnClickCallback(BuyBtnClick);
		_equipGridView.UpdateView(0);
		CheckRedPoint();
	}

	public override void OperateCall(string str)
	{
		base.OperateCall(str);
		int type = int.Parse(str);
		ShowEquipByType(type);
	}

	public void ShowEquipByType(int type)
	{
		_equipGridView.UpdateView(type);
	}

	private void CreateAttribute(DlgGridCell cell, int index)
	{
		if (ReinforceAttris[index] == null)
		{
			ReinforceAttris[index] = new DlgEquipReinforceAttribute();
		}
		ReinforceAttris[index]._attributeCon = cell.gameObject;
		ReinforceAttris[index]._attriBaseLabel = cell.GetCellComponent<UILabel>(0);
		ReinforceAttris[index]._attriAddCurrLabel = cell.GetCellComponent<UILabel>(1);
		ReinforceAttris[index]._attriNextLabel = cell.GetCellComponent<UILabel>(2);
		ReinforceAttris[index].nextLabelPos = ReinforceAttris[index]._attriNextLabel.transform.localPosition;
	}

	private void CreateStar(DlgGridCell cell, int index)
	{
		StarArray[index] = cell.GetComponent<UISprite>();
		StarEffectNode[index] = cell.GetCellComponent<Transform>(0);
	}

	private void OnCreateItemCell(DlgGridCell cell, int index)
	{
		UEIvtrItem uEIvtrItem = null;
		DlgInventoryItem dlgInventoryItem = null;
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		if (hostEquipment == null)
		{
			return;
		}
		uEIvtrItem = hostEquipment.GetItem(index);
		dlgInventoryItem = cell.GetComponent<DlgInventoryItem>();
		if (dlgInventoryItem != null)
		{
			if (uEIvtrItem == null)
			{
				dlgInventoryItem.SetItem(index, DlgInventoryItem.State.Empty);
			}
			else
			{
				dlgInventoryItem.SetItem(index, DlgInventoryItem.State.Occupied, uEIvtrItem);
			}
		}
	}

	private void OnClickItemCell(DlgGridCell item, int index)
	{
		if (_curSelectIndex == index)
		{
			return;
		}
		DlgInventoryItem component = item.GetComponent<DlgInventoryItem>();
		if (component != null)
		{
			if (component.IvtrSlotState == DlgInventoryItem.State.Empty)
			{
				_noEquipTip.SetActive(true);
			}
			else
			{
				_noEquipTip.SetActive(false);
			}
		}
		_curSelectIndex = index;
		UpdateDetailInfo();
	}

	public void UpdateDetailInfo()
	{
		if (_curSelectIndex < 0 || _curSelectIndex >= _equipGridView.GetCellCount())
		{
			if (_centerInfo.activeSelf)
			{
				SetPlayTweenFinish(_playTween1, HideCenterInfo);
				_playTween1.StopAll();
				_playTween1.ResetTween(false);
				_playTween1.Play(false);
			}
			return;
		}
		DlgGridCell cell = _equipGridView.GetCell(_curSelectIndex);
		DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
		if (component == null || component.IvtrItem == null)
		{
			if (_centerInfo.activeSelf)
			{
				SetPlayTweenFinish(_playTween1, HideCenterInfo);
				_playTween1.StopAll();
				_playTween1.ResetTween(false);
				_playTween1.Play(false);
			}
			return;
		}
		_curEquipItem = component.IvtrItem as UEIvtrEquip;
		_starView.UpdateView();
		_nameLabel.color = UEUtility.GetQualityColor32(_curEquipItem.Quality);
		_nameLabel.text = _curEquipItem.Name;
		UpDateStar(_curEquipItem.EquipProp.reinforceLv);
		_currentReinforceLv.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_LV"), _curEquipItem.EquipProp.reinforceLv, _curEquipItem.EquipProp.reinforceMaxLv);
		int num = ((_curEquipItem.EquipProp.reinforceLv + 1 >= _curEquipItem.EquipProp.reinforceMaxLv) ? _curEquipItem.EquipProp.reinforceMaxLv : (_curEquipItem.EquipProp.reinforceLv + 1));
		_nextReinforceLv.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_LV"), num, _curEquipItem.EquipProp.reinforceMaxLv);
		for (int i = 0; i < 3; i++)
		{
			ReinforceAttris[i]._attributeCon.SetActive(false);
		}
		int num2 = 0;
		float reinforceRatioChanged = _curEquipItem.EquipProp.reinforceRatioChanged;
		float nextRefinforceRatioChanged = _curEquipItem.EquipProp.nextRefinforceRatioChanged;
		UEIvtrEquip.ENHANCE_PROPERTY equipProp = _curEquipItem.EquipProp;
		if (equipProp.damageMax > 0 && num2 < 3)
		{
			ReinforceAttris[num2].SetInfo(_curEquipItem, IVTR_BASE_PROP.DMAGE, reinforceRatioChanged, nextRefinforceRatioChanged);
			num2++;
		}
		if (equipProp.defence > 0 && num2 < 3)
		{
			ReinforceAttris[num2].SetInfo(_curEquipItem, IVTR_BASE_PROP.DEFENCE, reinforceRatioChanged, nextRefinforceRatioChanged);
			num2++;
		}
		if (equipProp.hpAdded > 0 && num2 < 3)
		{
			ReinforceAttris[num2].SetInfo(_curEquipItem, IVTR_BASE_PROP.HP, reinforceRatioChanged, nextRefinforceRatioChanged);
			num2++;
		}
		if (equipProp.hit > 0 && num2 < 3)
		{
			ReinforceAttris[num2].SetInfo(_curEquipItem, IVTR_BASE_PROP.HIT, reinforceRatioChanged, nextRefinforceRatioChanged);
			num2++;
		}
		if (equipProp.dodge > 0 && num2 < 3)
		{
			ReinforceAttris[num2].SetInfo(_curEquipItem, IVTR_BASE_PROP.DODGE, reinforceRatioChanged, nextRefinforceRatioChanged);
			num2++;
		}
		UpdateNeed();
		if (!_centerInfo.activeSelf)
		{
			_centerInfo.SetActive(true);
		}
		_playTween1.StopAll();
		_playTween1.onFinished.Clear();
		_playTween1.Play(true);
	}

	private int UpDateStar(int level)
	{
		int num = 0;
		int num2 = level / 10;
		int num3 = level % 10;
		num = ((num3 != 0) ? (num3 - 1) : 9);
		if (num2 >= StarSp.Length || _curEquipItem.EquipProp.nextReinforceRatio == 0f)
		{
			for (int i = 0; i < 10; i++)
			{
				StarArray[i].gameObject.SetActive(true);
				UEUITools.SetSpriteName(StarArray[i], StarSp[StarSp.Length - 1]);
				TweenAlpha component = StarArray[i].gameObject.GetComponent<TweenAlpha>();
				if (component != null)
				{
					component.enabled = false;
					StarArray[i].alpha = 1f;
				}
			}
			return 0;
		}
		for (int j = 0; j < 10; j++)
		{
			TweenAlpha component = StarArray[j].gameObject.GetComponent<TweenAlpha>();
			if (component != null)
			{
				component.enabled = false;
				StarArray[j].alpha = 1f;
			}
			if (j > num3)
			{
				if (num2 == 0)
				{
					StarArray[j].gameObject.SetActive(false);
					continue;
				}
				StarArray[j].gameObject.SetActive(true);
				UEUITools.SetSpriteName(StarArray[j], StarSp[num2 - 1]);
				continue;
			}
			StarArray[j].gameObject.SetActive(true);
			if (component != null && j == num3)
			{
				component.enabled = true;
			}
			UEUITools.SetSpriteName(StarArray[j], StarSp[num2]);
		}
		return num;
	}

	private void UpdateNeed()
	{
		if (_curEquipItem.EquipProp.nextReinforceRatio == 0f)
		{
			if (NormalCon != null)
			{
				NormalCon.SetActive(false);
			}
			if (UpperlimitCon != null)
			{
				UpperlimitCon.SetActive(true);
			}
			return;
		}
		if (NormalCon != null)
		{
			NormalCon.SetActive(true);
		}
		if (UpperlimitCon != null)
		{
			UpperlimitCon.SetActive(false);
		}
		if (_dlgIvtrItem != null)
		{
			_dlgIvtrItem.SetItem(_curEquipItem.EquipProp.reinforceNeedTid);
		}
		int itemTotalNum = bagPack.GetItemTotalNum(_curEquipItem.EquipProp.reinforceNeedTid);
		int reinforceNeedCount = (int)_curEquipItem.EquipProp.reinforceNeedCount;
		int reinforceNeedMoney = (int)_curEquipItem.EquipProp.reinforceNeedMoney;
		if (itemTotalNum >= reinforceNeedCount)
		{
			_buyBtn.gameObject.SetActive(false);
			_needNumLabel.color = Color.green;
		}
		else
		{
			_buyBtn.gameObject.SetActive(true);
			_needNumLabel.color = Color.red;
		}
		_needNumLabel.text = reinforceNeedCount.ToString();
		_needMoneyLabel.text = reinforceNeedMoney.ToString();
		_haveNumLabel.text = itemTotalNum.ToString();
		string text = _probability.text;
		_probability.text = _curEquipItem.EquipProp.reinforceSucRatio * 100f + "%";
		if (text != _probability.text)
		{
			_playTween4.resetOnPlay = true;
			_playTween4.Play(true, true);
		}
	}

	private void ReinforceBtnClick()
	{
		if (_curSelectIndex < 0 || _curSelectIndex >= _equipGridView.GetCellCount())
		{
			return;
		}
		int itemTotalNum = bagPack.GetItemTotalNum(_curEquipItem.EquipProp.reinforceNeedTid);
		int reinforceNeedCount = (int)_curEquipItem.EquipProp.reinforceNeedCount;
		string nameByID = UEGlobal.GetDataMan().GetNameByID(ID_SPACE.ID_SPACE_ESSENCE, _curEquipItem.EquipProp.reinforceNeedTid);
		if (_curEquipItem.EquipProp.reinforceLv >= _curEquipItem.EquipProp.reinforceMaxLv)
		{
			ENHANCE_LEVEL_LIMIT_CONFIG enhanceLevelConfig = UEDataUtil.GetEnhanceLevelConfig();
			if (enhanceLevelConfig == null)
			{
				return;
			}
			int hostPlayerLevel = UEGlobal.GetHostPlayerLevel();
			int num = 0;
			for (int i = 0; i < enhanceLevelConfig.level_limit.Length; i++)
			{
				if (enhanceLevelConfig.level_limit[i] > _curEquipItem.EquipProp.reinforceMaxLv)
				{
					num = i;
					break;
				}
			}
			int playerMaxLevelLimit = UEGlobal.GetPlayerMaxLevelLimit();
			if (num > 0 && num <= playerMaxLevelLimit)
			{
				UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EQUIP_PLAYER_MAXLEVEL"), num));
			}
			else
			{
				UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_MAXLEVEL"));
			}
		}
		else if (reinforceNeedCount > itemTotalNum)
		{
			UEGlobal.ShowNotify(string.Format(UEGlobal.GetString("EQUIP_NOENOUGH_ITEM"), nameByID));
		}
		else
		{
			DlgGridCell cell = _equipGridView.GetCell(_curSelectIndex);
			DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
			if (component != null && component.IvtrItem != null)
			{
				UEC2SCmd.UEGSC2SReinforce((ushort)_curSelectIndex, (int)component.IvtrItem.Tid);
			}
		}
	}

	public void ReinforceSucess(ushort itemIndex)
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_REINFORCE_SUCCESS"), DlgTipMan.MessageType.SUCCES);
		UpdateNeed();
		if (itemIndex != _curSelectIndex || _curEquipItem == null)
		{
			return;
		}
		_currentReinforceLv.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_LV"), _curEquipItem.EquipProp.reinforceLv, _curEquipItem.EquipProp.reinforceMaxLv);
		int num = ((_curEquipItem.EquipProp.reinforceLv + 1 >= _curEquipItem.EquipProp.reinforceMaxLv) ? _curEquipItem.EquipProp.reinforceMaxLv : (_curEquipItem.EquipProp.reinforceLv + 1));
		_nextReinforceLv.text = string.Format(UEGlobal.GetString("EQUIP_REINFORCE_LV"), num, _curEquipItem.EquipProp.reinforceMaxLv);
		for (int i = 0; i < 3; i++)
		{
			ReinforceAttris[i].AddReinforceNum(_curEquipItem, _curEquipItem.EquipProp.reinforceRatioChanged);
			ReinforceAttris[i]._needTick = true;
		}
		SetPlayTweenFinish(_playTween2, SucessTween);
		_playTween2.Play(true);
		int num2 = UpDateStar(_curEquipItem.EquipProp.reinforceLv);
		UEGlobal.AddUIEffect(_starSucessEffect, StarEffectNode[num2]);
		DlgGridCell cell = _equipGridView.GetCell(_curSelectIndex);
		if (cell != null)
		{
			Transform cellComponent = cell.GetCellComponent<Transform>(0);
			if (cellComponent != null)
			{
				UEGlobal.AddUIEffect(_nameSucessEffect, cellComponent);
			}
			DlgInventoryItem component = cell.GetComponent<DlgInventoryItem>();
			component.SetItem(_curEquipItem);
		}
	}

	public void ReinforceFail(ushort itemIndex)
	{
		UEGlobal.ShowNotify(UEGlobal.GetString("EQUIP_REINFORCE_FAIL"));
		UpdateNeed();
		if (itemIndex == _curSelectIndex)
		{
			SetPlayTweenFinish(_playTween3, FailTween);
			_playTween3.Play(true);
			int num = UpDateStar(_curEquipItem.EquipProp.reinforceLv);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null && mCounter.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			CheckRedPoint();
			mCounter.Reset();
		}
		if (!needTcik)
		{
			return;
		}
		timeCount += Time.deltaTime;
		if (timeCount < 0f)
		{
			return;
		}
		needTcik = false;
		for (int i = 0; i < 3; i++)
		{
			if (ReinforceAttris[i]._needTick)
			{
				needTcik = true;
				ReinforceAttris[i].Tick();
			}
		}
	}

	private void SetPlayTweenFinish(UIPlayTween pt, EventDelegate.Callback callBack)
	{
		pt.onFinished.Clear();
		EventDelegate item = new EventDelegate(callBack);
		pt.onFinished.Add(item);
	}

	private void ShowCenterInfo()
	{
		_centerInfo.SetActive(true);
	}

	private void HideCenterInfo()
	{
		_centerInfo.SetActive(false);
	}

	private void SucessTween()
	{
		needTcik = true;
		timeCount = 0f;
		for (int i = 0; i < 3; i++)
		{
			ReinforceAttris[i].SetNextAttribute(_curEquipItem, _curEquipItem.EquipProp.nextRefinforceRatioChanged);
			ReinforceAttris[i].ResetAttriNextLabel();
		}
	}

	private void FailTween()
	{
		for (int i = 0; i < 3; i++)
		{
			ReinforceAttris[i].ResetAttriNextLabel();
		}
	}

	private void ProChangeTween()
	{
	}

	public void ItemBtnClick()
	{
		if (_curEquipItem != null && _curEquipItem.EquipProp.reinforceNeedTid != 0)
		{
			UIUtility.ShowIvtrItemHover(_curEquipItem.EquipProp.reinforceNeedTid);
		}
	}

	public void BuyBtnClick()
	{
		DlgGeneralItemBuy dlgGeneralItemBuy = UEGlobal.GetUIMan().OpenDialog<DlgGeneralItemBuy>();
		if (dlgGeneralItemBuy != null && _curEquipItem.EquipProp.reinforceNeedTid != 0)
		{
			dlgGeneralItemBuy.InitData(_curEquipItem.EquipProp.reinforceNeedTid);
		}
	}

	public void RefreshCostNum()
	{
		int itemTotalNum = bagPack.GetItemTotalNum(_curEquipItem.EquipProp.reinforceNeedTid);
		int reinforceNeedCount = (int)_curEquipItem.EquipProp.reinforceNeedCount;
		int reinforceNeedMoney = (int)_curEquipItem.EquipProp.reinforceNeedMoney;
		if (itemTotalNum >= reinforceNeedCount)
		{
			_buyBtn.gameObject.SetActive(false);
			_needNumLabel.color = Color.green;
		}
		else
		{
			_buyBtn.gameObject.SetActive(true);
			_needNumLabel.color = Color.red;
		}
		_needNumLabel.text = reinforceNeedCount.ToString();
		_needMoneyLabel.text = reinforceNeedMoney.ToString();
		_haveNumLabel.text = itemTotalNum.ToString();
	}

	private void CheckRedPoint()
	{
		if (_equipGridView == null || bagPack == null)
		{
			return;
		}
		UEInventory hostEquipment = UEGlobal.GetHostEquipment();
		int num = ((hostEquipment != null) ? hostEquipment.GetSize() : 0);
		for (int i = 0; i < num && i < 10; i++)
		{
			UEIvtrEquip uEIvtrEquip = hostEquipment.GetItem(i) as UEIvtrEquip;
			DlgGridCell cell = _equipGridView.GetCell(i);
			if (cell != null && uEIvtrEquip != null)
			{
				int itemTotalNum = bagPack.GetItemTotalNum(uEIvtrEquip.EquipProp.reinforceNeedTid);
				int reinforceNeedCount = (int)uEIvtrEquip.EquipProp.reinforceNeedCount;
				bool flag = false;
				if (UEGlobal.GetHostTreasure() != null)
				{
					flag = UEGlobal.GetHostTreasure().CheckMoney(uEIvtrEquip.EquipProp.reinforceNeedMoney);
				}
				if (uEIvtrEquip.EquipProp.reinforceLv < uEIvtrEquip.EquipProp.reinforceMaxLv && reinforceNeedCount <= itemTotalNum && flag)
				{
					cell.ShowRedPoint(true);
				}
				else
				{
					cell.ShowRedPoint(false);
				}
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ReinforceAttris = null;
		StarArray = null;
		StarEffectNode = null;
		StarSp = null;
	}
}
