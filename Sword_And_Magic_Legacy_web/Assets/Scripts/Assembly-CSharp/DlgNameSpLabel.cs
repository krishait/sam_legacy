using System.Collections.Generic;
using UnityEngine;

public class DlgNameSpLabel : MonoBehaviour
{
	public UILabel _nameLabel;

	public UISprite _MilitaryTitleSprite;

	public UISprite _UISprite;

	public float _space;

	private List<UISprite> LeftSpList = new List<UISprite>();

	private List<UISprite> RightSpList = new List<UISprite>();

	private void Awake()
	{
		_UISprite.gameObject.SetActive(false);
	}

	private void OnEnable()
	{
		_MilitaryTitleSprite.gameObject.SetActive(false);
	}

	public void SetName(string str)
	{
		if (!_nameLabel.text.Equals(str) && str != null)
		{
			_nameLabel.text = str;
			_nameLabel.AssumeNaturalSize();
			ResetPosition();
		}
	}

	private void ResetPosition()
	{
		if (_MilitaryTitleSprite.gameObject.activeSelf)
		{
			float num = (float)_MilitaryTitleSprite.width * _MilitaryTitleSprite.transform.localScale.x + (float)_nameLabel.width * _nameLabel.transform.localScale.x;
			Vector3 localPosition = _MilitaryTitleSprite.transform.localPosition;
			localPosition.x = (0f - num) * 0.5f + (float)_MilitaryTitleSprite.width * _MilitaryTitleSprite.transform.localScale.x * 0.5f;
			_MilitaryTitleSprite.transform.localPosition = localPosition;
			localPosition = _nameLabel.transform.localPosition;
			localPosition.x = num * 0.5f - (float)_nameLabel.width * _nameLabel.transform.localScale.x * 0.5f;
			_nameLabel.transform.localPosition = localPosition;
		}
		RestLeftPostion();
		RestRightPostion();
	}

	public void SetMilitaryTitle(string spName)
	{
		UEUITools.SetSpriteName(_MilitaryTitleSprite, spName);
		ResetPosition();
	}

	public void SetMilitaryTitleShow(bool isShow)
	{
		if (_MilitaryTitleSprite.gameObject.activeSelf != isShow)
		{
			_MilitaryTitleSprite.gameObject.SetActive(isShow);
			ResetPosition();
		}
	}

	public UISprite AddLeftSp(string spName, UIAtlas atlas = null)
	{
		UISprite uISprite = CreateSp(spName, atlas);
		LeftSpList.Add(uISprite);
		Vector3 spEndPos = GetSpEndPos(true, LeftSpList.Count - 2);
		spEndPos.x -= _space;
		spEndPos.x -= (float)uISprite.width * 0.5f;
		uISprite.transform.localPosition = spEndPos;
		return uISprite;
	}

	public UISprite AddRightSp(string spName, UIAtlas atlas = null)
	{
		UISprite uISprite = CreateSp(spName, atlas);
		RightSpList.Add(uISprite);
		Vector3 spEndPos = GetSpEndPos(false, RightSpList.Count - 2);
		spEndPos.x += _space;
		spEndPos.x += (float)uISprite.width * 0.5f;
		uISprite.transform.localPosition = spEndPos;
		return uISprite;
	}

	public void RemoveSp(UISprite sp)
	{
		if (LeftSpList.Remove(sp))
		{
			RestLeftPostion();
		}
		if (RightSpList.Remove(sp))
		{
			RestRightPostion();
		}
		if (sp != null)
		{
			UEMonoTools.Destroy(sp.gameObject);
		}
	}

	public void Clear()
	{
		for (int num = LeftSpList.Count - 1; num >= 0; num--)
		{
			UEMonoTools.Destroy(LeftSpList[num]);
		}
		for (int num2 = RightSpList.Count - 1; num2 >= 0; num2--)
		{
			UEMonoTools.Destroy(RightSpList[num2]);
		}
		LeftSpList.Clear();
		RightSpList.Clear();
	}

	private void RestLeftPostion()
	{
		Transform transform = ((!_MilitaryTitleSprite.gameObject.activeSelf) ? _nameLabel.transform : _MilitaryTitleSprite.transform);
		int num = ((!_MilitaryTitleSprite.gameObject.activeSelf) ? _nameLabel.width : _MilitaryTitleSprite.width);
		float num2 = transform.localPosition.x - (float)num * 0.5f * transform.localScale.x;
		Vector3 localPosition = new Vector3
		{
			x = transform.localPosition.x,
			y = transform.localPosition.y,
			z = transform.localPosition.z
		};
		for (int i = 0; i < LeftSpList.Count; i++)
		{
			if (i > 0)
			{
				num2 -= (float)LeftSpList[i - 1].width * 0.5f;
			}
			num2 -= _space;
			num2 = (localPosition.x = num2 - (float)LeftSpList[i].width * 0.5f);
			LeftSpList[i].transform.localPosition = localPosition;
		}
	}

	private void RestRightPostion()
	{
		Transform transform = _nameLabel.transform;
		int width = _nameLabel.width;
		float num = transform.localPosition.x + (float)width * 0.5f * transform.localScale.x;
		Vector3 localPosition = new Vector3
		{
			x = transform.localPosition.x,
			y = transform.localPosition.y,
			z = transform.localPosition.z
		};
		for (int i = 0; i < RightSpList.Count; i++)
		{
			if (i > 0)
			{
				num += (float)RightSpList[i - 1].width * 0.5f;
			}
			num += _space;
			num = (localPosition.x = num + (float)RightSpList[i].width * 0.5f);
			RightSpList[i].transform.localPosition = localPosition;
		}
	}

	private Vector3 GetSpEndPos(bool isLeft, int index)
	{
		Transform transform = null;
		int num = 0;
		if (isLeft)
		{
			transform = ((!_MilitaryTitleSprite.gameObject.activeSelf) ? _nameLabel.transform : _MilitaryTitleSprite.transform);
			num = ((!_MilitaryTitleSprite.gameObject.activeSelf) ? _nameLabel.width : _MilitaryTitleSprite.width);
		}
		else
		{
			transform = _nameLabel.transform;
			num = _nameLabel.width;
		}
		float num2 = 1f;
		Vector3 localPosition = transform.localPosition;
		List<UISprite> list;
		if (isLeft)
		{
			list = LeftSpList;
			localPosition.x -= (float)num * 0.5f * transform.localScale.x;
			num2 = -1f;
		}
		else
		{
			list = RightSpList;
			localPosition.x += (float)num * 0.5f * transform.localScale.x;
			num2 = 1f;
		}
		if (index < 0 || index >= list.Count)
		{
			return localPosition;
		}
		localPosition.x = list[index].transform.localPosition.x;
		localPosition.x += (float)list[index].width * 0.5f * num2;
		return localPosition;
	}

	private UISprite CreateSp(string spName, UIAtlas atlas = null)
	{
		UISprite uISprite = null;
		GameObject gameObject = UEMonoTools.CreateChild(base.gameObject, _UISprite.gameObject);
		gameObject.transform.localScale = _UISprite.transform.localScale;
		gameObject.SetActive(true);
		uISprite = gameObject.GetComponent<UISprite>();
		if (atlas != null)
		{
			uISprite.atlas = atlas;
		}
		uISprite.spriteName = spName;
		UEUITools.SnapSprite(uISprite, true);
		return uISprite;
	}

	private void OnDestroy()
	{
		LeftSpList = null;
		RightSpList = null;
	}
}
