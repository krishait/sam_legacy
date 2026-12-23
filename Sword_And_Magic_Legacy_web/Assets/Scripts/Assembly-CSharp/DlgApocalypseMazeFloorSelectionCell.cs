using UnityEngine;

public class DlgApocalypseMazeFloorSelectionCell : DlgScrollCell
{
	public UILabel floor_Label;

	public UITexture floor_bg_Widget;

	public UIWidget floor_lock_Widget;

	public string texturePath;

	private Color[] mColorSelections;

	public override void OnInit()
	{
		base.OnInit();
		LoadTexture();
	}

	public void LoadTexture()
	{
		if (!string.IsNullOrEmpty(texturePath))
		{
			UEGlobal.GetUIAsset(texturePath, OnTextureLoaded);
		}
	}

	private void OnTextureLoaded(string str, object obj)
	{
		Texture texture = obj as Texture;
		if (floor_bg_Widget != null && texture != null)
		{
			floor_bg_Widget.mainTexture = texture;
			floor_bg_Widget.RemoveFromPanel();
			floor_bg_Widget.MarkAsChanged();
		}
	}

	private void OnTextureLoaded2(string str, object obj)
	{
		Texture texture = obj as Texture;
		if (floor_bg_Widget != null && texture != null)
		{
			floor_bg_Widget.mainTexture = texture;
		}
	}

	public void SetFloorNumber(string floorName, bool isLock, Color[] floorColors)
	{
		mColorSelections = floorColors;
		if (isLock)
		{
			if (floor_Label != null)
			{
				floor_Label.text = string.Empty;
			}
			if (floor_lock_Widget != null)
			{
				floor_lock_Widget.gameObject.SetActive(true);
			}
			if (floor_bg_Widget != null)
			{
				if (mColorSelections != null && mColorSelections.Length > 1)
				{
					floor_bg_Widget.color = mColorSelections[1];
				}
				else
				{
					float num = 0f;
					floor_bg_Widget.color = new Color(num, num, num, 1f);
				}
			}
			SetEnable(false, false);
			return;
		}
		if (floor_Label != null)
		{
			floor_Label.text = floorName;
		}
		if (floor_lock_Widget != null)
		{
			floor_lock_Widget.gameObject.SetActive(false);
		}
		if (floor_bg_Widget != null)
		{
			if (mColorSelections != null && mColorSelections.Length > 0)
			{
				floor_bg_Widget.color = mColorSelections[0];
			}
			else
			{
				floor_bg_Widget.color = Color.white;
			}
		}
		SetEnable(true, false);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (floor_bg_Widget != null)
		{
			floor_bg_Widget.mainTexture = null;
		}
		if (!string.IsNullOrEmpty(texturePath))
		{
			UEUITools.ReleaseAsset(texturePath, OnTextureLoaded2);
		}
	}
}
