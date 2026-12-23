using UnityEngine;

public class UEHeadDlgPlayerTitle : UEHeadDlgBase
{
	private GameObject Title;

	private UILabel _TitleLabel;

	private UISprite _TileSprite;

	private UETitleInfo info;

	private string mEffectName;

	private UIEffect mUIEffect;

	public UEHeadDlgPlayerTitle(UEHeadDlgMan lableMan)
		: base(lableMan)
	{
		Title = lableMan.CreatePlayerTitle();
		mDlgObj = Title.gameObject;
		if (Title.transform.Find("Label") != null)
		{
			GameObject gameObject = Title.transform.Find("Label").gameObject;
			_TitleLabel = gameObject.GetComponent<UILabel>();
		}
		if (Title.transform.Find("Sprite") != null)
		{
			GameObject gameObject2 = Title.transform.Find("Sprite").gameObject;
			_TileSprite = gameObject2.GetComponent<UISprite>();
		}
	}

	public bool SetTitleID(int id, long playerId)
	{
		info = UETitleMan.Get().getTitleInfo(id);
		if (info == null)
		{
			return false;
		}
		string str = info.name;
		if (UIUtility.ParseText(ref str, "$<title_couples_name", ">", UIUtility.TextType.TITLE_COUPLES_NAME))
		{
			string text = string.Empty;
			UEPlayer player = UEGlobal.GetPlayer(playerId);
			if (player != null)
			{
				text = UEGlobal.GetPlayerName(player.SpouseId, false);
				if (string.IsNullOrEmpty(text))
				{
					if (UEGlobal.IsServerCentral())
					{
						return false;
					}
					UEGlobal.GetPlayerName(player.SpouseId, true);
					text = UEGlobal.GetString("TITLE_SPOUSE_UNKNOW");
				}
			}
			str = string.Format(str, text);
		}
		if (_TileSprite != null && _TitleLabel != null)
		{
			if (info.type == 0)
			{
				if (!string.IsNullOrEmpty(str))
				{
					_TileSprite.active = false;
					_TitleLabel.active = true;
					_TitleLabel.text = UETitleMan.Get().setNameLabelColor(str, info.color);
				}
			}
			else if (info.type == 1)
			{
				if (!string.IsNullOrEmpty(info.imgPath))
				{
					_TileSprite.active = true;
					_TitleLabel.active = false;
					UEUITools.SetSpriteName(_TileSprite, info.imgPath, UEUITools.SpriteSetType.Always);
				}
			}
			else if (info.type == 2 && !string.IsNullOrEmpty(info.imgPath) && !string.IsNullOrEmpty(str))
			{
				_TileSprite.active = true;
				_TitleLabel.active = true;
				UEUITools.SetSpriteName(_TileSprite, info.imgPath, UEUITools.SpriteSetType.Always);
				_TitleLabel.text = UETitleMan.Get().setNameLabelColor(str, info.color);
			}
			_TileSprite.transform.localScale = new Vector2(0.6f, 0.6f);
			_TitleLabel.transform.localScale = new Vector2(0.69f, 0.69f);
		}
		SetTitleEffect();
		return true;
	}

	public bool IsEmpty()
	{
		if (_TitleLabel == null || _TileSprite == null)
		{
			return false;
		}
		return string.IsNullOrEmpty(_TitleLabel.text) && !_TileSprite.active;
	}

	public override void SetColor(Color color)
	{
		if (_TitleLabel != null && _TitleLabel.color != color)
		{
			_TitleLabel.color = color;
		}
	}

	public override void SetAlpha(float alpha)
	{
		if (_TitleLabel != null && _TitleLabel.alpha != alpha)
		{
			_TitleLabel.alpha = alpha;
		}
	}

	public override float GetHeight()
	{
		if (info == null)
		{
			return 0f;
		}
		if (info.type == 0)
		{
			return 40f;
		}
		if (info.type == 1)
		{
			return 45f;
		}
		if (info.type == 2)
		{
			return 45f;
		}
		return 0f;
	}

	public override void clear()
	{
		base.clear();
		if (_TitleLabel != null && _TileSprite != null)
		{
			_TitleLabel.text = string.Empty;
			UEUITools.SetSpriteName(_TileSprite, string.Empty);
		}
	}

	private void SetTitleEffect()
	{
		if (!(_TileSprite != null))
		{
			return;
		}
		if (info != null)
		{
			if (mEffectName != info.GetEffectPath())
			{
				DestoryEffect();
				if (!string.IsNullOrEmpty(info.GetEffectPath()) && UEGlobal.AddUIEffect(info.GetEffectPath(), _TileSprite.transform, AddEffectCallBack))
				{
					mEffectName = info.GetEffectPath();
				}
			}
		}
		else
		{
			DestoryEffect();
		}
	}

	private void DestoryEffect()
	{
		UEMonoTools.DestroyAllChildren(_TileSprite.gameObject, false);
		mEffectName = info.GetEffectPath();
		mUIEffect = null;
	}

	private void AddEffectCallBack(UIEffect effect)
	{
		mUIEffect = effect;
	}
}
