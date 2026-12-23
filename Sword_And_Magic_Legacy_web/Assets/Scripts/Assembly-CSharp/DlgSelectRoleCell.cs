using GNET.Rpcdata;
using UnityEngine;

public class DlgSelectRoleCell : DlgCreateRoleCell
{
	public const int ROLE_DELETE_TIME = 604800;

	public sbyte Status;

	public long ID;

	public UILabel _lv;

	public UILabel _deleteTime;

	public GameObject[] _noRoleObjs;

	public GameObject[] _roleObjs;

	public GameObject[] _recoverObjs;

	public NetRoleInfo RoleInfo;

	private UECounter mCntUpdateTime = new UECounter();

	public void Init(NetRoleInfo roleInfo)
	{
		RoleInfo = roleInfo;
		if (_noRoleObjs != null)
		{
			for (int i = 0; i < _noRoleObjs.Length; i++)
			{
				if (_noRoleObjs[i] != null)
				{
					_noRoleObjs[i].SetActive(roleInfo == null);
				}
			}
		}
		if (_roleObjs != null)
		{
			for (int j = 0; j < _roleObjs.Length; j++)
			{
				if (_roleObjs[j] != null)
				{
					_roleObjs[j].SetActive(roleInfo != null);
				}
			}
		}
		if (roleInfo == null)
		{
			return;
		}
		Status = roleInfo.status;
		ID = roleInfo.id;
		if (_roleName != null)
		{
			if (roleInfo.rename_time > 0)
			{
				_roleName.text = roleInfo.name.getString("UNICODE");
			}
			else
			{
				_roleName.text = UEGlobal.GetString("ROLE_DEFAULT_NAME");
			}
		}
		if (_lv != null)
		{
			_lv.text = roleInfo.level.ToString();
		}
		SetProf(roleInfo.prof, roleInfo.gender);
		for (int k = 0; k < _recoverObjs.Length; k++)
		{
			if (_recoverObjs[k] != null)
			{
				_recoverObjs[k].SetActive(!IsStatusNormal());
			}
		}
		mCntUpdateTime.period = 1000u;
		mCntUpdateTime.Reset();
		UpdateDeleteTime();
	}

	private void UpdateDeleteTime()
	{
		if (_deleteTime == null || RoleInfo == null)
		{
			return;
		}
		if (!UELogin.RoleStatus.IsStatusDeleting(RoleInfo.status))
		{
			_deleteTime.gameObject.SetActive(false);
			return;
		}
		int deleteRemainTime = GetDeleteRemainTime(RoleInfo.delete_time);
		if (deleteRemainTime > 0)
		{
			_deleteTime.gameObject.SetActive(true);
			_deleteTime.text = UIUtility.FormatCounterTime(deleteRemainTime, 60);
		}
		else
		{
			_deleteTime.gameObject.SetActive(false);
		}
	}

	protected override void Tick()
	{
		base.Tick();
		mCntUpdateTime.IncCounter(UEGlobal.GetGame().TickTime);
		if (mCntUpdateTime.IsFull())
		{
			UpdateDeleteTime();
			mCntUpdateTime.Reset();
		}
	}

	public int GetDeleteRemainTime(int deleteTime)
	{
		int num = deleteTime + 604800 - UEGlobal.GetGame().GetCurServStampTime();
		return (num > 0) ? num : 0;
	}

	public bool IsStatusNormal()
	{
		if (UELogin.RoleStatus.IsStatusNormal(RoleInfo.status))
		{
			return true;
		}
		return false;
	}

	public override void OnClickCell()
	{
		if (RoleInfo == null)
		{
			UELogin.Get().SetLoginState(4);
		}
		else
		{
			base.ParentView.SelectCell(base.Index);
		}
	}
}
