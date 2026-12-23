using System.Collections.Generic;
using UnityEngine;

public class DlgMapHomePosition : DlgPanel
{
	public DlgGridView _scrollview;

	public UILabel name_label;

	public GameObject _mapContainer;

	public UITexture _mapTexture;

	public GameObject _mapPointRoot;

	public DlgMapPoint _pointInstance;

	public GameObject _mapCheck;

	private UEMapInfo mapInfo;

	private List<DlgMapPoint> mConfigList = new List<DlgMapPoint>();

	private List<DlgMapPoint> mTransList = new List<DlgMapPoint>();

	private string mMapImgBase = "Interface&Atlas&Textures&Texture_Map&";

	private string mMapImgPath;

	private float mScale;

	private const int scrollListCount = 2;

	public void InitInfo(int instance_id, int house_id)
	{
		if (_pointInstance != null)
		{
			_pointInstance.gameObject.SetActive(false);
		}
		_mapContainer.SetActive(true);
		UEInstance insanceConf = UEGlobal.GetInsanceConf();
		InstanceInfo instanceInfo = ((insanceConf == null) ? null : insanceConf.GetInstanceInfo(instance_id));
		if (instanceInfo == null || instanceInfo.mapPath == null)
		{
			return;
		}
		if (name_label != null)
		{
			name_label.text = instanceInfo.Name;
		}
		SetScale(instanceInfo.coordinaterLD, instanceInfo.coordinaterRU, instanceInfo.coordinaterLU, instanceInfo.mapWidth, instanceInfo.mapHeight);
		mMapImgPath = mMapImgBase + instanceInfo.mapPath;
		UEGlobal.GetUIAsset(mMapImgPath, MapTextureLoaded);
		mScale = instanceInfo.mapScale;
		mConfigList.Clear();
		if (instanceInfo.mapPointList != null)
		{
			for (int i = 0; i < instanceInfo.mapPointList.Count; i++)
			{
				if (instanceInfo.mapPointList[i] != null)
				{
					int homeTid = instanceInfo.mapPointList[i].homeTid;
					DATA_TYPE dt;
					HOME_CONFIG hOME_CONFIG = UEGlobal.GetDataMan().GetData((uint)homeTid, ID_SPACE.ID_SPACE_CONFIG, out dt) as HOME_CONFIG;
					if (hOME_CONFIG != null)
					{
						DlgMapPoint dlgMapPoint = GetDlgMapPoint();
						dlgMapPoint.transform.parent = _mapPointRoot.transform;
						dlgMapPoint.isFill = true;
						dlgMapPoint.transform.localPosition = mapInfo.GetMapLocalPosByWorldPos(instanceInfo.mapPointList[i].pos);
						dlgMapPoint.SetName(instanceInfo.mapPointList[i].name);
						dlgMapPoint.SetSpriteName(instanceInfo.mapPointList[i].imgPath);
						dlgMapPoint.SetWorldPos(instanceInfo.mapPointList[i].pos);
						dlgMapPoint.roleId = instanceInfo.mapPointList[i].homeTid;
						mConfigList.Add(dlgMapPoint);
					}
				}
			}
		}
		mTransList.Clear();
		if (instanceInfo.transPointList != null)
		{
			for (int j = 0; j < instanceInfo.transPointList.Count; j++)
			{
				if (instanceInfo.transPointList[j] != null)
				{
					DlgMapPoint dlgMapPoint2 = GetDlgMapPoint();
					dlgMapPoint2.transform.parent = _mapPointRoot.transform;
					dlgMapPoint2.isFill = true;
					dlgMapPoint2.transform.localPosition = mapInfo.GetMapLocalPosByWorldPos(instanceInfo.transPointList[j].pos);
					dlgMapPoint2.SetName(null);
					dlgMapPoint2.SetSpriteName("map_trans_ico");
					dlgMapPoint2.SetWorldPos(instanceInfo.transPointList[j].pos);
					dlgMapPoint2.roleId = instanceInfo.transPointList[j].id;
					mTransList.Add(dlgMapPoint2);
				}
			}
		}
		_mapContainer.SetActive(true);
		if (_scrollview != null)
		{
			_scrollview.Init(2, OnCellCreate);
			_scrollview.UpdateView();
		}
		SetCheckPosition(house_id);
	}

	private void SetCheckPosition(int id)
	{
		_mapCheck.gameObject.SetActive(false);
		if (_mapCheck == null || mConfigList == null || mConfigList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < mConfigList.Count; i++)
		{
			if (mConfigList[i] != null && mConfigList[i].roleId == id)
			{
				_mapCheck.gameObject.SetActive(true);
				_mapCheck.transform.localPosition = mConfigList[i].transform.localPosition;
				break;
			}
		}
	}

	private void MapTextureLoaded(string str, object obj)
	{
		if (obj != null)
		{
			_mapTexture.mainTexture = obj as Texture;
			UEUITools.SnapTexure(_mapTexture);
		}
	}

	private DlgMapPoint GetDlgMapPoint()
	{
		GameObject gameObject = UEMonoTools.CreateChild(_mapPointRoot, _pointInstance.gameObject);
		if (gameObject != null)
		{
			gameObject.SetActive(true);
			DlgMapPoint component = gameObject.GetComponent<DlgMapPoint>();
			gameObject.transform.parent = _mapPointRoot.transform;
			return component;
		}
		return null;
	}

	public void SetScale(Vector3 LD, Vector3 RU, Vector3 LU, float width, float height)
	{
		if (mapInfo == null)
		{
			mapInfo = new UEMapInfo();
		}
		mapInfo.init(LD, RU, LU, width, height);
	}

	private void OnCellCreate(DlgGridCell cell, int index)
	{
		switch (index)
		{
		case 0:
		{
			UILabel cellComponent3 = cell.GetCellComponent<UILabel>(0);
			if (cellComponent3 != null)
			{
				cellComponent3.text = UEGlobal.GetString("HOME_TRANSFER_POINT");
			}
			UISprite cellComponent4 = cell.GetCellComponent<UISprite>(1);
			if (cellComponent4 != null)
			{
				cellComponent4.spriteName = "map_trans_ico";
			}
			break;
		}
		case 1:
			if (index == 1)
			{
				UILabel cellComponent = cell.GetCellComponent<UILabel>(0);
				if (cellComponent != null)
				{
					cellComponent.text = UEGlobal.GetString("HOME_HOUSE");
				}
				UISprite cellComponent2 = cell.GetCellComponent<UISprite>(1);
				if (cellComponent2 != null)
				{
					cellComponent2.spriteName = "map_home1_ico";
				}
			}
			break;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		_mapTexture.mainTexture = null;
		UEUITools.ReleaseAsset(mMapImgPath, MapTextureLoaded);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		mConfigList = null;
		mTransList = null;
	}
}
