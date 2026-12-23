using System.Collections.Generic;
using UnityEngine;

internal class DlgFurnitureMsg : DlgPanel
{
	public class FurnitureHangMsg
	{
		public int HangId;

		public DlgButton button;
	}

	public DlgButton _DemoButton;

	public int MaxCount;

	public const int TweenId = 1;

	public Dictionary<int, FurnitureHangMsg> AddButtonMsgDic = new Dictionary<int, FurnitureHangMsg>();

	private UIResPool mResPool;

	private UECounter mCount = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		if (_DemoButton != null && _DemoButton.transform != null && _DemoButton.transform.parent != null && _DemoButton.transform.parent.gameObject != null)
		{
			mResPool = new UIResPool(_DemoButton.transform.parent.gameObject, _DemoButton.gameObject, MaxCount);
		}
		mCount.period = 1000u;
		mCount.Reset();
	}

	public DlgButton GetButtonRes()
	{
		if (mResPool != null)
		{
			GameObject res = mResPool.GetRes();
			if (res != null)
			{
				res.transform.localScale = new Vector3(1f, 1f, 1f);
				res.transform.localRotation = default(Quaternion);
				return res.GetComponent<DlgButton>();
			}
		}
		return null;
	}

	public void CreateFurnitureHangMsg(int furnitureIndex, int hangIndex, Vector3 buttonWorldPos, DlgButton.ButtonDelegate _mbtnCallBack, object obj = null)
	{
		if (UEGlobal.GetCamera() == null || mResPool == null)
		{
			return;
		}
		Vector3 position = UEGlobal.GetCamera().Camera.WorldToScreenPoint(buttonWorldPos);
		position.z = 0f;
		Vector3 position2 = UICamera.currentCamera.ScreenToWorldPoint(position);
		if (AddButtonMsgDic.ContainsKey(furnitureIndex) && AddButtonMsgDic[furnitureIndex] != null)
		{
			if (AddButtonMsgDic[furnitureIndex].HangId == hangIndex)
			{
				AddButtonMsgDic[furnitureIndex].button.transform.position = position2;
				return;
			}
			if (AddButtonMsgDic[furnitureIndex].button != null)
			{
				mResPool.ReleaseRes(AddButtonMsgDic[furnitureIndex].button.gameObject);
			}
			FurnitureHangMsg furnitureHangMsg = new FurnitureHangMsg();
			furnitureHangMsg.HangId = hangIndex;
			furnitureHangMsg.button = GetButtonRes();
			if (furnitureHangMsg.button != null)
			{
				UEUITools.ResetTween(furnitureHangMsg.button, 1, true);
				UEUITools.PlayTween(furnitureHangMsg.button, 1);
				furnitureHangMsg.button.SetOnClickCallback(_mbtnCallBack);
				furnitureHangMsg.button.transform.position = position2;
			}
			AddButtonMsgDic[furnitureIndex] = furnitureHangMsg;
		}
		else
		{
			FurnitureHangMsg furnitureHangMsg2 = new FurnitureHangMsg();
			furnitureHangMsg2.HangId = hangIndex;
			furnitureHangMsg2.button = GetButtonRes();
			if (furnitureHangMsg2.button != null)
			{
				UEUITools.ResetTween(furnitureHangMsg2.button, 1, true);
				UEUITools.PlayTween(furnitureHangMsg2.button, 1);
				furnitureHangMsg2.button.SetOnClickCallback(_mbtnCallBack);
				furnitureHangMsg2.button.transform.position = position2;
			}
			AddButtonMsgDic.Add(furnitureIndex, furnitureHangMsg2);
		}
	}

	public void DeleteFurnitureHangMsg(int furnitureIndex)
	{
		if (mResPool != null && AddButtonMsgDic.ContainsKey(furnitureIndex) && AddButtonMsgDic[furnitureIndex] != null)
		{
			if (AddButtonMsgDic[furnitureIndex].button != null)
			{
				mResPool.ReleaseRes(AddButtonMsgDic[furnitureIndex].button.gameObject);
			}
			AddButtonMsgDic.Remove(furnitureIndex);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCount == null || !mCount.IncCounter(UEGlobal.GetTickTime()))
		{
			return;
		}
		List<int> list = new List<int>();
		UEHomeFurnitureMan furnitureMan = UEGlobal.GetFurnitureMan();
		if (furnitureMan != null && AddButtonMsgDic != null)
		{
			Dictionary<int, FurnitureHangMsg>.Enumerator enumerator = AddButtonMsgDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEHomeFurnitureObjBase furnitureObj = furnitureMan.GetFurnitureObj(enumerator.Current.Key);
				if (furnitureObj == null)
				{
					DeleteFurnitureHangMsg(enumerator.Current.Key);
					list.Add(enumerator.Current.Key);
				}
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			AddButtonMsgDic.Remove(list[i]);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (mResPool != null)
		{
			mResPool.ReleasePool();
			mResPool = null;
		}
		AddButtonMsgDic = null;
	}
}
