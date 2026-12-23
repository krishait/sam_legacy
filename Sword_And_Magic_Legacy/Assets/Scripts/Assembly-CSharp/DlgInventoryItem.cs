using UnityEngine;

public class DlgInventoryItem : MonoBehaviour
{
	public enum State
	{
		Occupied = 0,
		Empty = 1,
		Locked = 2
	}

	public UISprite _icon;

	public UISprite _iconBg;

	public UISprite _frame;

	public UISprite _defaultIcon;

	public UISprite _bindLock;

	public UISprite _levelSp;

	public UISprite StarLvSp;

	public UILabel _nameLabel;

	public UILabel _countLabel;

	public UILabel _reinforce;

	public UISprite ReinforceBg;

	public GameObject _freeze;

	public UILabel TotalNumLabel;

	public UEIvtrItem IvtrItem;

	public int PackIndex = -1;

	public GameObject EffectRoot;

	public GameObject OrangeRoot;

	public GameObject PurpleRoot;

	public GameObject NewGetTag;

	public GameObject BetterFPTag;

	public GameObject CanNotPutTag;

	public bool ActiveCountLabelIfOne;

	private UIEffect mEffect;

	private int mLastItemQuality;

	private const string ORANGE_EFFECTPATH = "Effect&UI&Prefabs&UI_Orange_Effect";

	private const string PURPLE_EFFECTPATH = "Effect&UI&Prefabs&UI_Purple_Effect";

	private const string RED_EFFECTPATH = "Effect&UI&Prefabs&UI_Hong_Effect";

	private const string PINK_EFFECTPATH = "Effect&UI&Prefabs&UI_Fen_Effect";

	public GameObject _lock;

	private UIEffectNode mEffectNode;

	public State IvtrSlotState { get; set; }

	private void Start()
	{
		if (EffectRoot != null)
		{
			mEffectNode = EffectRoot.GetComponent<UIEffectNode>();
		}
	}

	public virtual void ShowFakeQuality(int Quality)
	{
		AddQualityEffect(Quality);
		if (_nameLabel != null)
		{
			_nameLabel.color = UEUtility.GetQualityColor32(Quality);
		}
		if (_frame != null)
		{
			_frame.color = UEUtility.GetQualityColor32(Quality);
		}
		if (ReinforceBg != null)
		{
			ReinforceBg.color = UEUtility.GetQualityColor32(Quality);
		}
	}

	public void SetItem(int packIndex, State st, UEIvtrItem item = null)
	{
		PackIndex = packIndex;
		IvtrSlotState = st;
		IvtrItem = item;
		if (_lock != null)
		{
			_lock.SetActive(false);
		}
		switch (st)
		{
		case State.Empty:
			ShowItem(false);
			break;
		case State.Locked:
			ShowItem(false);
			if (_lock != null)
			{
				_lock.SetActive(true);
			}
			break;
		case State.Occupied:
			SetItemContent();
			break;
		}
	}

	public void SetItem(uint tid)
	{
		SetItem(UEDataUtil.GetIvrtInfo(tid));
	}

	public void SetItem(UEIvtrItem item, int count = -1)
	{
		IvtrItem = item;
		if (_lock != null)
		{
			_lock.SetActive(false);
		}
		SetItemContent();
		if (count != -1)
		{
			SetItemCount(count);
		}
	}

	protected virtual void ShowItem(bool isShow)
	{
		if (_bindLock != null)
		{
			_bindLock.gameObject.SetActive(isShow);
		}
		if (_freeze != null)
		{
			_freeze.SetActive(isShow);
		}
		if (_defaultIcon != null)
		{
			_defaultIcon.gameObject.SetActive(!isShow);
		}
		if (_icon != null)
		{
			_icon.gameObject.SetActive(isShow);
		}
		if (_iconBg != null)
		{
			if (isShow)
			{
				_iconBg.alpha = 1f;
			}
			else
			{
				_iconBg.alpha = 0.4f;
			}
		}
		if (_countLabel != null)
		{
			_countLabel.gameObject.SetActive(isShow);
		}
		if (_frame != null)
		{
			_frame.gameObject.SetActive(isShow);
		}
		if (_nameLabel != null)
		{
			_nameLabel.gameObject.SetActive(isShow);
		}
		if (_reinforce != null)
		{
			_reinforce.gameObject.SetActive(isShow);
		}
		if (_levelSp != null)
		{
			_levelSp.gameObject.SetActive(isShow);
		}
		if (StarLvSp != null)
		{
			StarLvSp.gameObject.SetActive(isShow);
		}
		if (TotalNumLabel != null)
		{
			TotalNumLabel.gameObject.SetActive(isShow);
		}
		if (EffectRoot != null)
		{
			EffectRoot.SetActive(isShow);
		}
		if (OrangeRoot != null && !isShow)
		{
			OrangeRoot.SetActive(false);
		}
		if (PurpleRoot != null && !isShow)
		{
			PurpleRoot.SetActive(false);
		}
		if (NewGetTag != null)
		{
			NewGetTag.SetActive(isShow);
		}
		if (BetterFPTag != null)
		{
			BetterFPTag.SetActive(isShow);
		}
		if (CanNotPutTag != null)
		{
			CanNotPutTag.SetActive(isShow);
		}
	}

	public void ReFreshFlag()
	{
		if (BetterFPTag != null)
		{
			if (IvtrItem.IsEquipment())
			{
				bool active = UIUtility.IsEquipBetter((UEIvtrEquip)IvtrItem);
				BetterFPTag.SetActive(active);
			}
			else
			{
				BetterFPTag.SetActive(false);
			}
		}
		if (NewGetTag != null)
		{
			NewGetTag.SetActive(IvtrItem.ShowNewTag);
		}
	}

	protected virtual void SetItemContent()
	{
		if (IvtrItem != null)
		{
			ShowItem(true);
			if (_nameLabel != null)
			{
				_nameLabel.text = IvtrItem.Name;
				UIUtility.AppendDebugID(_nameLabel, IvtrItem.Tid);
				_nameLabel.color = UEUtility.GetQualityColor32(IvtrItem.Quality);
			}
			if (_icon != null)
			{
				UEUITools.SetSpriteName(_icon, IvtrItem.GetIconName());
			}
			ShowFakeQuality(IvtrItem.Quality);
			if (IvtrItem is UEIvtrEquip)
			{
				UEIvtrEquip uEIvtrEquip = IvtrItem as UEIvtrEquip;
				if (OrangeRoot != null)
				{
					if (uEIvtrEquip != null && uEIvtrEquip.Quality == 5 && uEIvtrEquip.ShowSuiteFlag)
					{
						OrangeRoot.SetActive(true);
					}
					else
					{
						OrangeRoot.SetActive(false);
					}
				}
				if (PurpleRoot != null)
				{
					if (uEIvtrEquip != null && uEIvtrEquip.Quality == 4 && uEIvtrEquip.ShowSuiteFlag)
					{
						PurpleRoot.SetActive(true);
					}
					else
					{
						PurpleRoot.SetActive(false);
					}
				}
				if (CanNotPutTag != null)
				{
					if (uEIvtrEquip != null)
					{
						CanNotPutTag.SetActive(!uEIvtrEquip.CanEquipPutOnBase(true));
					}
					else
					{
						CanNotPutTag.SetActive(false);
					}
				}
			}
			else
			{
				if (OrangeRoot != null)
				{
					OrangeRoot.SetActive(false);
				}
				if (PurpleRoot != null)
				{
					PurpleRoot.SetActive(false);
				}
				if (CanNotPutTag != null)
				{
					CanNotPutTag.SetActive(false);
				}
			}
			SetItemCount(IvtrItem.Count);
			if (TotalNumLabel != null)
			{
				TotalNumLabel.text = ((UEGlobal.GetHostPackSet() == null) ? "0" : UEGlobal.GetHostPackSet().GetItemNum(IvtrItem.Tid).ToString());
			}
			if (_bindLock != null)
			{
				_bindLock.gameObject.SetActive(IvtrItem.IsBind());
			}
			UEIvtrEquip uEIvtrEquip2 = IvtrItem as UEIvtrEquip;
			if (uEIvtrEquip2 != null && uEIvtrEquip2.EquipProp.reinforceLv > 0)
			{
				if (_reinforce != null)
				{
					_reinforce.text = "+" + uEIvtrEquip2.EquipProp.reinforceLv;
				}
				if (ReinforceBg != null)
				{
					ReinforceBg.gameObject.SetActive(true);
				}
			}
			else if (IvtrItem is UEIvtrServantEquip)
			{
				if (_reinforce != null)
				{
					_reinforce.text = "+" + (IvtrItem as UEIvtrServantEquip).ReinforceLv;
				}
			}
			else
			{
				if (_reinforce != null)
				{
					_reinforce.text = string.Empty;
				}
				if (ReinforceBg != null)
				{
					ReinforceBg.gameObject.SetActive(false);
				}
			}
			if (_freeze != null)
			{
				_freeze.SetActive(IvtrItem.Frozen);
			}
			if (_levelSp != null)
			{
				uint levelPathId = IvtrItem.GetLevelPathId();
				if (levelPathId != 0)
				{
					UEUITools.SetSpriteName(_levelSp, UIUtility.GetSpNameById(levelPathId));
					_levelSp.gameObject.SetActive(true);
				}
				else
				{
					_levelSp.gameObject.SetActive(false);
				}
			}
			if (StarLvSp != null)
			{
				uint starPathId = IvtrItem.GetStarPathId();
				if (starPathId != 0)
				{
					UEUITools.SetSpriteName(StarLvSp, UIUtility.GetSpNameById(starPathId));
					StarLvSp.gameObject.SetActive(true);
				}
				else
				{
					StarLvSp.gameObject.SetActive(false);
				}
			}
			ReFreshFlag();
		}
		else
		{
			ShowItem(false);
			DestroyQualityEffect();
		}
	}

	public void AddQualityEffect(int quality)
	{
		if (quality != mLastItemQuality)
		{
			DestroyQualityEffect();
			if (mEffect == null && EffectRoot != null)
			{
				mLastItemQuality = quality;
				UEGlobal.AddUIEffect(GetEffectPath(), EffectRoot.transform, AddEffectCallBack);
			}
		}
	}

	private void DestroyQualityEffect()
	{
		if (mEffect != null)
		{
			mEffect.Destory();
			mEffect = null;
		}
	}

	private string GetEffectPath()
	{
		string result = null;
		switch (mLastItemQuality)
		{
		case 4:
			result = "Effect&UI&Prefabs&UI_Purple_Effect";
			break;
		case 5:
			result = "Effect&UI&Prefabs&UI_Orange_Effect";
			break;
		case 6:
			result = "Effect&UI&Prefabs&UI_Hong_Effect";
			break;
		case 7:
			result = "Effect&UI&Prefabs&UI_Fen_Effect";
			break;
		}
		return result;
	}

	private void AddEffectCallBack(UIEffect effect)
	{
		mEffect = effect;
	}

	private void ResetEffectDepth()
	{
		if (mEffectNode != null)
		{
			mEffectNode.ResetRenderQueue();
		}
	}

	private void SetItemCount(int count)
	{
		if (_countLabel != null)
		{
			if (count > 1)
			{
				_countLabel.gameObject.SetActive(true);
				_countLabel.text = count.ToString();
			}
			else if (ActiveCountLabelIfOne)
			{
				_countLabel.gameObject.SetActive(false);
			}
			else
			{
				_countLabel.text = string.Empty;
			}
		}
	}
}
