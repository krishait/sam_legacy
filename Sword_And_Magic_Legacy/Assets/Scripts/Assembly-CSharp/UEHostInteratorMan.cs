using System.Collections.Generic;

public class UEHostInteratorMan
{
	private Dictionary<long, UEHostInterator> mDictInterator = new Dictionary<long, UEHostInterator>();

	private List<long> mLstRemove = new List<long>();

	public void Clear()
	{
		mDictInterator.Clear();
	}

	public UEHostInterator GetInterator(long id)
	{
		UEHostInterator value;
		mDictInterator.TryGetValue(id, out value);
		return value;
	}

	public void AddInterator(long id, INTERACT_TYPE type, bool duel = false)
	{
		UEHostInterator interator = GetInterator(id);
		if (interator != null)
		{
			interator.InteractType = type;
			interator.ResetCnt();
		}
		else
		{
			interator = new UEHostInterator(id, type, duel);
			mDictInterator.Add(id, interator);
		}
	}

	public bool IsHostInterator(long id)
	{
		return GetInterator(id) != null;
	}

	public void Tick(uint deltime)
	{
		mLstRemove.Clear();
		Dictionary<long, UEHostInterator>.Enumerator enumerator = mDictInterator.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.Value != null)
			{
				enumerator.Current.Value.Tick(deltime);
				if (enumerator.Current.Value.LeftCnt <= 0)
				{
					mLstRemove.Add(enumerator.Current.Value.ObjID);
				}
			}
		}
		for (int i = 0; i < mLstRemove.Count; i++)
		{
			mDictInterator.Remove(mLstRemove[i]);
		}
	}

	public bool IsInPVPInteraction()
	{
		Dictionary<long, UEHostInterator>.Enumerator enumerator = mDictInterator.GetEnumerator();
		while (enumerator.MoveNext())
		{
			UEHostInterator value = enumerator.Current.Value;
			if (value != null && UENetDef.IsPlayerID(value.ObjID) && !value.IsDuel && (value.InteractType == INTERACT_TYPE.HOST_ATTACK || value.InteractType == INTERACT_TYPE.ATTACK_HOST))
			{
				return true;
			}
		}
		return false;
	}
}
