using System;
using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHeadDlgManPool
{
	public class ObjHeadRef
	{
		public UEObject obj;

		public Transform parent;

		public Action onShowAllCallBack;

		public void Release()
		{
			obj = null;
			onShowAllCallBack = null;
		}
	}

	private static UEHeadDlgManPool pool;

	private List<UEHeadDlgMan> mHeadDlgManList = new List<UEHeadDlgMan>();

	private const int VIS_MAX_COUNT = 256;

	private object[] npcKeysArray = new object[256];

	private UECounter _tickCnt = new UECounter();

	private Dictionary<UEObject, ObjHeadRef> mObjHeadRefDic = new Dictionary<UEObject, ObjHeadRef>();

	private List<ObjHeadRef> mElsePlayerList = new List<ObjHeadRef>();

	private List<ObjHeadRef> mFollowingList = new List<ObjHeadRef>();

	private List<ObjHeadRef> mNeedShowObjHeadList = new List<ObjHeadRef>();

	private UEHeadDlgManPool()
	{
		_tickCnt.period = 800u;
		_tickCnt.Reset();
	}

	public static UEHeadDlgManPool GetInstance()
	{
		if (pool == null)
		{
			pool = new UEHeadDlgManPool();
		}
		return pool;
	}

	public void SetObjHeadRef(UEObject obj, Transform parent, Action showAllCallBack)
	{
		if (mObjHeadRefDic.ContainsKey(obj))
		{
			ObjHeadRef objHeadRef = mObjHeadRefDic[obj];
			objHeadRef.parent = parent;
			objHeadRef.onShowAllCallBack = showAllCallBack;
		}
		else
		{
			ObjHeadRef objHeadRef2 = new ObjHeadRef();
			objHeadRef2.obj = obj;
			objHeadRef2.parent = parent;
			objHeadRef2.onShowAllCallBack = showAllCallBack;
			mObjHeadRefDic.Add(obj, objHeadRef2);
		}
	}

	public void ReleaseObjHeadRef(UEObject obj)
	{
		if (mObjHeadRefDic.ContainsKey(obj))
		{
			ObjHeadRef objHeadRef = mObjHeadRefDic[obj];
			objHeadRef.Release();
			mObjHeadRefDic.Remove(obj);
		}
	}

	public UEHeadDlgMan CreateHeadDlgMan(UEObject obj)
	{
		for (int i = 0; i < mHeadDlgManList.Count; i++)
		{
			if (!mHeadDlgManList[i].isUsed)
			{
				mHeadDlgManList[i].InitInstance(obj);
				return mHeadDlgManList[i];
			}
		}
		GameObject prefab = UEUITools.GetPrefab("Interface&Dialog&3DText&UEHeadDlgMan");
		if (prefab == null)
		{
			UELogMan.LogError("cannot find ui path : UEHeadDlgMan");
			return null;
		}
		GameObject gameObject = UEMonoTools.CreateChild(null, prefab);
		NGUITools.SetLayer(gameObject, 11);
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		UEHeadDlgMan component = gameObject.GetComponent<UEHeadDlgMan>();
		mHeadDlgManList.Add(component);
		component.InitInstance(obj);
		return component;
	}

	public void Release()
	{
		for (int i = 0; i < mHeadDlgManList.Count; i++)
		{
			if (mHeadDlgManList[i] != null)
			{
				mHeadDlgManList[i].Destroy();
				mHeadDlgManList[i] = null;
			}
		}
		mHeadDlgManList.Clear();
		mObjHeadRefDic.Clear();
		mElsePlayerList.Clear();
		mFollowingList.Clear();
		mNeedShowObjHeadList.Clear();
		npcKeysArray = null;
		if (UEHeadDlgMan.Root != null)
		{
			UEMonoTools.Destroy(UEHeadDlgMan.Root.gameObject);
			UEHeadDlgMan.Root = null;
		}
		pool = null;
	}

	public void OnLoadNewLevel()
	{
		for (int num = mHeadDlgManList.Count - 1; num >= 0; num--)
		{
			if (mHeadDlgManList[num] != null && !mHeadDlgManList[num].isUsed)
			{
				mHeadDlgManList[num].Destroy();
				mHeadDlgManList[num] = null;
				mHeadDlgManList.RemoveAt(num);
			}
		}
	}

	public void Tick(uint delTime)
	{
		if (!_tickCnt.IncCounter(delTime))
		{
			return;
		}
		mNeedShowObjHeadList.Clear();
		mElsePlayerList.Clear();
		mFollowingList.Clear();
		int num = 0;
		if (mObjHeadRefDic != null)
		{
			Dictionary<UEObject, ObjHeadRef>.Enumerator enumerator = mObjHeadRefDic.GetEnumerator();
			while (enumerator.MoveNext())
			{
				UEObject key = enumerator.Current.Key;
				ObjHeadRef value = enumerator.Current.Value;
				if (key == null)
				{
					continue;
				}
				if (key.IsHostPlayer())
				{
					mNeedShowObjHeadList.Add(value);
					continue;
				}
				if (key.IsElsePlayer())
				{
					mElsePlayerList.Add(value);
					continue;
				}
				if (key.IsMonsterNPC())
				{
					if (num < 256)
					{
						npcKeysArray[num++] = key;
					}
					else
					{
						key.ReleaseHeadDlgMan();
					}
					continue;
				}
				if (key.IsSubObj())
				{
					key.ReleaseHeadDlgMan();
					continue;
				}
				UEDemoPlayer uEDemoPlayer = key as UEDemoPlayer;
				UEFollowing uEFollowing = key as UEFollowing;
				if (uEDemoPlayer != null)
				{
					uEDemoPlayer.ReleaseHeadDlgMan();
				}
				else if (uEFollowing != null)
				{
					mFollowingList.Add(value);
				}
				else
				{
					mNeedShowObjHeadList.Add(value);
				}
			}
		}
		for (int i = 0; i < mElsePlayerList.Count; i++)
		{
			UEElsePlayer uEElsePlayer = mElsePlayerList[i].obj as UEElsePlayer;
			if (uEElsePlayer != null)
			{
				bool flag = true;
				if (uEElsePlayer.PlayerMan != null && uEElsePlayer.PlayerMan.masterWorld != null && uEElsePlayer.PlayerMan.masterWorld.InstInfo != null && !uEElsePlayer.PlayerMan.masterWorld.InstInfo.showPlayerName)
				{
					flag = false;
				}
				if (uEElsePlayer.DoHaveState(17179869184uL))
				{
					flag = false;
				}
				if (flag)
				{
					mNeedShowObjHeadList.Add(mElsePlayerList[i]);
				}
				else
				{
					uEElsePlayer.ReleaseHeadDlgMan();
				}
			}
		}
		int num2 = 0;
		UEObjectUtil.objDistanceComparer.disType = UEObjectUtil.ObjDistanceCompare.DistanceType.DISTANCE_TO_HOST_H;
		UEObjectUtil.QuickSort(npcKeysArray, UEObjectUtil.objDistanceComparer, 0, num);
		for (int j = 0; j < num; j++)
		{
			UENPC uENPC = npcKeysArray[j] as UENPC;
			if (uENPC != null)
			{
				bool flag2 = true;
				if (uENPC.DoHaveState(2251799813685248uL) || uENPC.DoHaveState(17179869184uL) || uENPC.IsDiappearing() || (uENPC.MonDataConf != null && uENPC.MonDataConf.show_name == 0))
				{
					flag2 = false;
				}
				if (!flag2)
				{
					uENPC.ReleaseHeadDlgMan();
				}
				else if (num2 < UEGlobal.GetConfig().SysSet.NpcNameMaxNum)
				{
					num2++;
					mNeedShowObjHeadList.Add(mObjHeadRefDic[uENPC]);
				}
				else
				{
					uENPC.ReleaseHeadDlgMan();
				}
			}
		}
		for (int k = 0; k < mFollowingList.Count; k++)
		{
			UEFollowing uEFollowing2 = mFollowingList[k].obj as UEFollowing;
			if (uEFollowing2 != null)
			{
				if (uEFollowing2.Visible)
				{
					mNeedShowObjHeadList.Add(mFollowingList[k]);
				}
				else
				{
					uEFollowing2.ReleaseHeadDlgMan();
				}
			}
		}
		for (int l = 0; l < mNeedShowObjHeadList.Count; l++)
		{
			UEObject obj = mNeedShowObjHeadList[l].obj;
			if (obj != null)
			{
				if (obj.HeadDlgMan == null)
				{
					obj.HeadDlgMan = CreateHeadDlgMan(obj);
					obj.HeadDlgMan.SetScale(0.5f);
					obj.HeadDlgMan.SetOriColor(Color.cyan);
				}
				obj.HeadDlgMan.SetHangPoint(mNeedShowObjHeadList[l].parent);
				obj.HeadDlgMan.SetOnShowAllCallback(mNeedShowObjHeadList[l].onShowAllCallBack);
				obj.HeadDlgMan.ShowAll(true);
			}
		}
	}
}
