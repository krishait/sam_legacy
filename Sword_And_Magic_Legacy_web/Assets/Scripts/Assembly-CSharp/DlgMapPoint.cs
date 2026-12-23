using UnityEngine;

public class DlgMapPoint : DlgBase
{
	public UISprite _pointSp;

	public UILabel _nameLabel;

	public UILabel InfoLable;

	public long roleId;

	public bool isFill;

	private Vector3 mWorldPos;

	public void Clear()
	{
		roleId = 0L;
		isFill = false;
		base.gameObject.SetActive(false);
		if (InfoLable != null)
		{
			InfoLable.gameObject.SetActive(false);
		}
	}

	public void SetName(string str)
	{
		if (_nameLabel != null)
		{
			_nameLabel.text = str;
		}
	}

	public void SetInfo(string str)
	{
		if (InfoLable != null)
		{
			if (string.IsNullOrEmpty(str))
			{
				InfoLable.gameObject.SetActive(false);
				return;
			}
			InfoLable.gameObject.SetActive(true);
			InfoLable.text = str;
		}
	}

	public void SetSpriteName(string path)
	{
		UEUITools.SetSpriteName(_pointSp, path);
	}

	public Vector3 GetWorldPos()
	{
		return mWorldPos;
	}

	public void SetWorldPos(Vector3 pos)
	{
		mWorldPos = pos;
	}
}
