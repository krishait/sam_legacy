using System;
using UnityEngine;

public class DlgGemSlotGroups : MonoBehaviour
{
	[Serializable]
	public class Slots
	{
		public GameObject Root;

		public Transform EffectRoot;

		public string EffectPath;

		private int OpenGuid = 28;

		private int CloseTweenGuid = 24;

		private bool isOpen;

		public void Show(bool isShow)
		{
			if (Root != null)
			{
				Root.SetActive(isShow);
			}
		}

		public void SetSate(bool open, bool playTween)
		{
			int num = 0;
			num = ((!open) ? CloseTweenGuid : OpenGuid);
			if (playTween)
			{
				UEUITools.PlayTween(Root, num);
				if (!isOpen && open && EffectRoot != null && !string.IsNullOrEmpty(EffectPath))
				{
					UEGlobal.AddUIEffect(EffectPath, EffectRoot);
				}
			}
			else
			{
				UEUITools.ResetTween(Root, num, false, true);
			}
			isOpen = open;
		}
	}

	public Slots[] slots;

	public void Show(bool isShow)
	{
		base.gameObject.SetActive(isShow);
	}

	public void SetSlotNum(int num, bool playTween)
	{
		if (slots == null)
		{
			return;
		}
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i] != null)
			{
				slots[i].SetSate(i < num, playTween);
			}
		}
	}

	public void SetShowNum(int num)
	{
		if (slots == null)
		{
			return;
		}
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i] != null)
			{
				slots[i].Show(i < num);
			}
		}
	}
}
