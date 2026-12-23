using UnityEngine;

public class UEHeadDlgHomeBillboard : UEHeadDlgBase
{
	private GameObject Billboard;

	private UILabel _BillboardLabel;

	private UISprite _BillboardSprite;

	private UILabel _BillboardNameLabel;

	private UEGSS2CSyncHouseInfo.house_info minfo;

	public UEHeadDlgHomeBillboard(UEHeadDlgMan lableMan)
		: base(lableMan)
	{
		Billboard = lableMan.CreateHomeLandBillboard();
		mDlgObj = Billboard.gameObject;
		if (Billboard.transform.Find("Label") != null)
		{
			GameObject gameObject = Billboard.transform.Find("Label").gameObject;
			_BillboardLabel = gameObject.GetComponent<UILabel>();
		}
		if (Billboard.transform.Find("Sprite") != null)
		{
			GameObject gameObject2 = Billboard.transform.Find("Sprite").gameObject;
			_BillboardSprite = gameObject2.GetComponent<UISprite>();
		}
		if (Billboard.transform.Find("Name") != null)
		{
			GameObject gameObject3 = Billboard.transform.Find("Name").gameObject;
			_BillboardNameLabel = gameObject3.GetComponent<UILabel>();
		}
	}

	public bool SetBillBoard(int index, HOME_CONFIG config)
	{
		UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
		if (homelandMan == null)
		{
			return false;
		}
		minfo = homelandMan.GetHouseInfo(index);
		if (minfo == null)
		{
			return false;
		}
		if (_BillboardNameLabel != null && UEGlobal.GetDataMan() != null)
		{
			_BillboardNameLabel.text = UEGlobal.GetDataMan().GetTextByID((uint)config.house_id_name);
		}
		switch ((UEHouseState)minfo.statu)
		{
		case UEHouseState.NO_ONE_AUCTION:
			if (_BillboardLabel != null)
			{
				_BillboardLabel.text = UEGlobal.GetString("HOMELAND_OUTSIDE_NO_AUCTION");
			}
			if (_BillboardSprite != null)
			{
				_BillboardSprite.gameObject.SetActive(false);
			}
			break;
		case UEHouseState.AUCTION:
			if (_BillboardLabel != null)
			{
				_BillboardLabel.text = UEGlobal.GetString("HOMELAND_OUTSIDE_IN_AUCTION");
			}
			if (_BillboardSprite != null)
			{
				_BillboardSprite.gameObject.SetActive(false);
				UEUITools.SetSpriteName(_BillboardSprite, string.Empty, UEUITools.SpriteSetType.Always);
			}
			break;
		case UEHouseState.HAVE_AUCTION:
		{
			if (_BillboardLabel != null)
			{
				_BillboardLabel.text = minfo.owner_name;
			}
			string vipIconName = UEHostVip.GetVipIconName(minfo.vip_level);
			if (_BillboardSprite != null)
			{
				_BillboardSprite.gameObject.SetActive(minfo.vip_level > 0);
				UEUITools.SetSpriteName(_BillboardSprite, vipIconName, UEUITools.SpriteSetType.Always);
			}
			break;
		}
		}
		return true;
	}

	public bool IsEmpty()
	{
		if (_BillboardLabel != null && _BillboardSprite != null)
		{
			return string.IsNullOrEmpty(_BillboardLabel.text) && !_BillboardSprite.active;
		}
		return false;
	}

	public override void SetColor(Color color)
	{
		if (_BillboardLabel != null && _BillboardLabel.color != color)
		{
			_BillboardLabel.color = color;
		}
	}

	public override void SetAlpha(float alpha)
	{
		if (_BillboardLabel != null && _BillboardLabel.alpha != alpha)
		{
			_BillboardLabel.alpha = alpha;
		}
	}

	public override float GetHeight()
	{
		if (minfo == null)
		{
			return 0f;
		}
		switch ((UEHouseState)minfo.statu)
		{
		case UEHouseState.NO_ONE_AUCTION:
			return 10f;
		case UEHouseState.AUCTION:
			return 10f;
		case UEHouseState.HAVE_AUCTION:
			return 25f;
		default:
			return 0f;
		}
	}

	public override void clear()
	{
		base.clear();
		_BillboardLabel.text = string.Empty;
	}
}
