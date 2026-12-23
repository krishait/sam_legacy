using System.Collections.Generic;
using UnityEngine;

public class UIAtlasTempData : MonoBehaviour
{
	public List<UISpriteData> spriteList;

	public void CopyFromAtlas(UIAtlas uiAtlas)
	{
		spriteList = new List<UISpriteData>();
		for (int i = 0; i < uiAtlas.spriteList.Count; i++)
		{
			UISpriteData uISpriteData = new UISpriteData();
			uISpriteData.CopyFrom(uiAtlas.spriteList[i]);
			spriteList.Add(uISpriteData);
		}
	}

	public void CopyBorderToAtlas(UIAtlas uiAtlas)
	{
		for (int i = 0; i < spriteList.Count; i++)
		{
			UISpriteData sprite = uiAtlas.GetSprite(spriteList[i].name);
			if (sprite != null)
			{
				sprite.CopyBorderFrom(spriteList[i]);
			}
		}
	}
}
