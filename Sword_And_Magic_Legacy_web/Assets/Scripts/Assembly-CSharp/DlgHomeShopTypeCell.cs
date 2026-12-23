using System.Collections.Generic;
using UnityEngine;

internal class DlgHomeShopTypeCell : DlgScrollCell
{
	public UILabel _typeName;

	private List<uint> furnitureIds;

	private bool IsFromShop;

	private UECounter mCounter = new UECounter();

	public void Init(int SpecialIndex, int Index, List<uint> valuelst, bool isFromShop)
	{
		mCounter.period = 1000u;
		mCounter.Reset();
		if (_typeName != null)
		{
			_typeName.text = UEGlobal.GetString("HOME_FURNITURE_TYPE_" + SpecialIndex + "_" + Index);
		}
		IsFromShop = isFromShop;
		furnitureIds = valuelst;
		Refesh();
	}

	protected override void Tick()
	{
		base.Tick();
		if (mCounter != null)
		{
			int cnt = (int)(Time.deltaTime * 1000f);
			if (mCounter.IncCounter((uint)cnt))
			{
				Refesh();
				mCounter.Reset();
			}
		}
	}

	public void Refesh()
	{
		if (IsFromShop)
		{
			UEHomeLandMan homelandMan = UEGlobal.GetHomelandMan();
			if (homelandMan == null || furnitureIds == null)
			{
				return;
			}
			bool flag = true;
			for (int i = 0; i < furnitureIds.Count; i++)
			{
				if (homelandMan.isFurnitureCanCompose(furnitureIds[i]))
				{
					flag = false;
					ShowRedPoint(!flag);
					return;
				}
			}
			ShowRedPoint(!flag);
			return;
		}
		UEHomeFunitureUpgradeMan homeFunitureUpgradeMan = UEGlobal.GetHomeFunitureUpgradeMan();
		if (homeFunitureUpgradeMan == null || furnitureIds == null)
		{
			return;
		}
		bool flag2 = true;
		for (int j = 0; j < furnitureIds.Count; j++)
		{
			if (homeFunitureUpgradeMan.CanUpgrade(furnitureIds[j]))
			{
				flag2 = false;
				ShowRedPoint(!flag2);
				return;
			}
		}
		ShowRedPoint(!flag2);
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		furnitureIds = null;
	}
}
