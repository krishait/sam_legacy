using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEHostNoticeArrowMan
{
	public enum ArrowType
	{
		TARGET = 0,
		ENEMY = 1,
		ENEMY_BOSS = 2,
		TEAM_MEMBER = 3
	}

	public class NoticeArrow
	{
		public DlgNoticeArrowCell _noticeCellUI;

		public UEObject _obj;

		public void Show()
		{
			if (_obj != null && _noticeCellUI != null)
			{
				_noticeCellUI.Show();
			}
		}

		public void Hide()
		{
			if (_noticeCellUI != null)
			{
				_noticeCellUI.Hide();
			}
			_obj = null;
		}

		public void Destroy()
		{
			if (_noticeCellUI != null)
			{
				UEMonoTools.Destroy(_noticeCellUI.gameObject);
			}
			_obj = null;
		}
	}

	private DlgNoticeArrow _arrowPanel;

	private GameObject _arrowTargetUIObj;

	private GameObject _arrowEnmeyUIObj;

	private GameObject _arrowTeamUIObj;

	private GameObject _arrowEnmeyBossUIObj;

	private NoticeArrow _targetNoticeArrow = new NoticeArrow();

	private List<NoticeArrow> _enemyArrow = new List<NoticeArrow>();

	private List<NoticeArrow> _enemyBossArrow = new List<NoticeArrow>();

	private List<NoticeArrow> _teamMemberArrow = new List<NoticeArrow>();

	private UEHostPlayer mHostPlayer;

	private List<UENPC> tempEnemyList = new List<UENPC>();

	private List<UENPC> tempEnemyBossList = new List<UENPC>();

	private List<NoticeArrow> deleteArrowList = new List<NoticeArrow>();

	public void Init(UEHostPlayer host)
	{
		mHostPlayer = host;
		_arrowPanel = UEGlobal.GetUIMan().OpenDialog<DlgNoticeArrow>();
		_arrowTargetUIObj = _arrowPanel._targetArrow;
		_arrowTargetUIObj.SetActive(false);
		_arrowEnmeyUIObj = _arrowPanel._enemyArrow;
		_arrowEnmeyUIObj.SetActive(false);
		_arrowTeamUIObj = _arrowPanel._teamMemArrow;
		_arrowTeamUIObj.SetActive(false);
		_arrowEnmeyBossUIObj = _arrowPanel._enemyBossArrow;
		_arrowEnmeyBossUIObj.SetActive(false);
	}

	public void Tick()
	{
		if (mHostPlayer == null)
		{
			return;
		}
		UEObject uEObject = UEGlobal.GetObject(mHostPlayer.GetSelTarget());
		if (uEObject != null && !uEObject.IsInViewFrustum())
		{
			_targetNoticeArrow._obj = uEObject;
		}
		else
		{
			_targetNoticeArrow.Hide();
		}
		for (int i = 0; i < _enemyArrow.Count; i++)
		{
			_enemyArrow[i].Hide();
		}
		for (int j = 0; j < _teamMemberArrow.Count; j++)
		{
			_teamMemberArrow[j].Hide();
		}
		tempEnemyList.Clear();
		tempEnemyBossList.Clear();
		deleteArrowList.Clear();
		if (UEGlobal.GetNPCMan() != null)
		{
			Dictionary<long, UENPC> npcDict = UEGlobal.GetNPCMan().GetNpcDict();
			if (npcDict != null)
			{
				Dictionary<long, UENPC>.Enumerator enumerator = npcDict.GetEnumerator();
				while (enumerator.MoveNext())
				{
					UENPC value = enumerator.Current.Value;
					if (value != null && !value.IsDead() && value.NID != mHostPlayer.GetSelTarget() && value.CanSelect() && value.GetSelTarget() == mHostPlayer.CID && mHostPlayer.IsEnemyNPC(value) && !value.IsInViewFrustum())
					{
						if (value.IsBoss())
						{
							tempEnemyBossList.Add(value);
						}
						else if (tempEnemyList.Count < 5)
						{
							tempEnemyList.Add(value);
						}
					}
				}
				if (tempEnemyBossList.Count > 0)
				{
					for (int k = 0; k < tempEnemyBossList.Count; k++)
					{
						if (k >= _enemyBossArrow.Count)
						{
							NoticeArrow noticeArrow = new NoticeArrow();
							noticeArrow._obj = tempEnemyBossList[k];
							_enemyBossArrow.Add(noticeArrow);
						}
						else
						{
							_enemyBossArrow[k]._obj = tempEnemyBossList[k];
						}
					}
				}
				else
				{
					for (int l = 0; l < _enemyBossArrow.Count; l++)
					{
						_enemyBossArrow[l]._obj = null;
					}
				}
				if (tempEnemyList.Count > 0)
				{
					for (int m = 0; m < tempEnemyList.Count; m++)
					{
						if (m >= _enemyArrow.Count)
						{
							NoticeArrow noticeArrow2 = new NoticeArrow();
							noticeArrow2._obj = tempEnemyList[m];
							_enemyArrow.Add(noticeArrow2);
						}
						else
						{
							_enemyArrow[m]._obj = tempEnemyList[m];
						}
					}
				}
				else
				{
					for (int n = 0; n < _enemyArrow.Count; n++)
					{
						_enemyArrow[n]._obj = null;
					}
				}
			}
		}
		int num = 3;
		int num2 = 0;
		for (int num3 = 0; num3 < _enemyBossArrow.Count; num3++)
		{
			if (_enemyBossArrow[num3]._obj == null)
			{
				_enemyBossArrow[num3].Destroy();
				deleteArrowList.Add(_enemyBossArrow[num3]);
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
		for (int num4 = 0; num4 < deleteArrowList.Count; num4++)
		{
			_enemyBossArrow.Remove(deleteArrowList[num4]);
		}
		num2 = 0;
		deleteArrowList.Clear();
		for (int num5 = 0; num5 < _enemyArrow.Count; num5++)
		{
			if (_enemyArrow[num5]._obj == null)
			{
				_enemyArrow[num5].Destroy();
				deleteArrowList.Add(_enemyArrow[num5]);
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
		for (int num6 = 0; num6 < deleteArrowList.Count; num6++)
		{
			_enemyArrow.Remove(deleteArrowList[num6]);
		}
		if (mHostPlayer.Team != null && mHostPlayer.Team.memberList != null)
		{
			if (mHostPlayer.Team.memberList.Count > 0)
			{
				for (int num7 = 0; num7 < mHostPlayer.Team.memberList.Count; num7++)
				{
					if (mHostPlayer.Team.memberList[num7].roleid == UEGlobal.GetHostPlayerID() && mHostPlayer.Team.memberList[num7].roleid != mHostPlayer.GetSelTarget())
					{
						continue;
					}
					UEObject uEObject2 = UEGlobal.GetObject(mHostPlayer.Team.memberList[num7].roleid);
					if (uEObject2 != null && !uEObject2.IsInViewFrustum())
					{
						if (num7 >= _teamMemberArrow.Count)
						{
							NoticeArrow noticeArrow3 = new NoticeArrow();
							noticeArrow3._obj = uEObject2;
							_teamMemberArrow.Add(noticeArrow3);
						}
						else
						{
							_teamMemberArrow[num7]._obj = uEObject2;
						}
					}
				}
			}
			else
			{
				for (int num8 = 0; num8 < _teamMemberArrow.Count; num8++)
				{
					_teamMemberArrow[num8]._obj = null;
				}
			}
		}
		num2 = 0;
		deleteArrowList.Clear();
		for (int num9 = 0; num9 < _teamMemberArrow.Count; num9++)
		{
			if (_teamMemberArrow[num9]._obj == null)
			{
				_teamMemberArrow[num9].Destroy();
				deleteArrowList.Add(_teamMemberArrow[num9]);
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
		for (int num10 = 0; num10 < deleteArrowList.Count; num10++)
		{
			_teamMemberArrow.Remove(deleteArrowList[num10]);
		}
		UpdateNoticeArrow(_targetNoticeArrow, ArrowType.TARGET);
		for (int num11 = 0; num11 < _enemyArrow.Count; num11++)
		{
			UpdateNoticeArrow(_enemyArrow[num11], ArrowType.ENEMY);
		}
		for (int num12 = 0; num12 < _enemyBossArrow.Count; num12++)
		{
			UpdateNoticeArrow(_enemyBossArrow[num12], ArrowType.ENEMY_BOSS);
		}
		for (int num13 = 0; num13 < _teamMemberArrow.Count; num13++)
		{
			UpdateNoticeArrow(_teamMemberArrow[num13], ArrowType.TEAM_MEMBER);
		}
	}

	private DlgNoticeArrowCell CreateNewNoticeArrrow(ArrowType type)
	{
		GameObject gameObject = null;
		switch (type)
		{
		case ArrowType.TARGET:
			gameObject = _arrowTargetUIObj;
			break;
		case ArrowType.ENEMY:
			gameObject = _arrowEnmeyUIObj;
			break;
		case ArrowType.ENEMY_BOSS:
			gameObject = _arrowEnmeyBossUIObj;
			break;
		case ArrowType.TEAM_MEMBER:
			gameObject = _arrowTeamUIObj;
			break;
		}
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = UEMonoTools.Instantiate(gameObject) as GameObject;
		if (gameObject2 == null)
		{
			return null;
		}
		gameObject2.transform.parent = _arrowPanel._anchorRoot;
		gameObject2.transform.localScale = Vector3.one;
		return gameObject2.GetComponent<DlgNoticeArrowCell>();
	}

	private void UpdateNoticeArrow(NoticeArrow arrow, ArrowType arrowType)
	{
		if (arrow._obj == null)
		{
			arrow.Hide();
		}
		else if (arrow._noticeCellUI == null)
		{
			arrow._noticeCellUI = CreateNewNoticeArrrow(arrowType);
			if (arrow._noticeCellUI != null)
			{
				SetNoticeArrowRotAndPos(arrow, arrowType);
			}
		}
		else
		{
			SetNoticeArrowRotAndPos(arrow, arrowType);
		}
	}

	private void SetNoticeArrowRotAndPos(NoticeArrow arrow, ArrowType type)
	{
		if (arrow._obj == null)
		{
			arrow.Hide();
		}
		else
		{
			if (arrow._noticeCellUI == null)
			{
				return;
			}
			Camera camera = UEEngineRoot.UECamera.Camera;
			if (camera != null)
			{
				Vector3 vector = camera.WorldToScreenPoint(arrow._obj.GetPos());
				if (vector.z < 0f)
				{
					vector.x *= -1f;
					vector.y *= -1f;
				}
				vector.z = 0f;
				float num = (float)Screen.height * 0.4f;
				Vector3 vector2 = new Vector3((float)Screen.width / 2f, (float)Screen.height / 2f, 0f);
				Vector3 vector3 = vector - vector2;
				vector3.Normalize();
				vector = vector3 * num;
				float num2 = Vector3.Angle(Vector3.up, vector3);
				if (vector3.x > 0f)
				{
					num2 *= -1f;
				}
				float num3 = 1f;
				if (UIRoot.list != null && UIRoot.list.Count > 0)
				{
					num3 = UIRoot.list[0].pixelSizeAdjustment;
				}
				vector.x *= num3;
				vector.y *= num3;
				arrow._noticeCellUI.transform.localPosition = vector;
				Resolution[] resolutions = Screen.resolutions;
				Quaternion identity = Quaternion.identity;
				identity.eulerAngles = new Vector3(0f, 0f, num2);
				arrow._noticeCellUI.transform.localRotation = identity;
				arrow.Show();
				arrow._noticeCellUI.Show();
			}
			else
			{
				arrow.Hide();
			}
		}
	}

	public void Release()
	{
		if (_enemyArrow != null)
		{
			for (int i = 0; i < _enemyArrow.Count; i++)
			{
				if (_enemyArrow[i] != null && _enemyArrow[i]._noticeCellUI != null)
				{
					Object.Destroy(_enemyArrow[i]._noticeCellUI.gameObject);
				}
			}
			_enemyArrow.Clear();
		}
		if (_enemyBossArrow != null)
		{
			for (int j = 0; j < _enemyBossArrow.Count; j++)
			{
				if (_enemyBossArrow[j] != null && _enemyBossArrow[j]._noticeCellUI != null)
				{
					Object.Destroy(_enemyBossArrow[j]._noticeCellUI.gameObject);
				}
			}
			_enemyBossArrow.Clear();
		}
		if (_teamMemberArrow == null)
		{
			return;
		}
		for (int k = 0; k < _teamMemberArrow.Count; k++)
		{
			if (_teamMemberArrow[k] != null && _teamMemberArrow[k]._noticeCellUI != null)
			{
				Object.Destroy(_teamMemberArrow[k]._noticeCellUI.gameObject);
			}
		}
		_teamMemberArrow.Clear();
	}
}
