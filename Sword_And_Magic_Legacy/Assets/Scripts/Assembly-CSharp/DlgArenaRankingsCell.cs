using GNET.Common;
using GNET.Rpcdata;
using UnityEngine;

public class DlgArenaRankingsCell : DlgScrollCell
{
	public UILabel _rank;

	public UISprite _profSp;

	public UILabel _name;

	public UILabel _gender;

	public UILabel _lv;

	public UILabel _vipLv;

	public UILabel _fightPower;

	public GameObject _bg1;

	public GameObject _bg2;

	public void Init(TopItem data, int rank, int index)
	{
		ResetUI();
		if (data == null)
		{
			return;
		}
		if (index % 2 == 0)
		{
			if (_bg1 != null)
			{
				_bg1.SetActive(true);
			}
			if (_bg2 != null)
			{
				_bg2.SetActive(true);
			}
		}
		else
		{
			if (_bg1 != null)
			{
				_bg1.SetActive(false);
			}
			if (_bg2 != null)
			{
				_bg2.SetActive(true);
			}
		}
		if (_rank != null)
		{
			_rank.text = rank.ToString();
		}
		PvpLadderBrief pvpLadderBrief = new PvpLadderBrief();
		OctetsStream octetsStream = OctetsStream.wrap(new Octets(data.extdata));
		if (octetsStream == null || octetsStream.size() <= 0)
		{
			return;
		}
		pvpLadderBrief.unmarshal(octetsStream);
		if (UENetDef.IsNPCID(data.roleid))
		{
			DATA_TYPE dt;
			MONSTER_CONFIG mONSTER_CONFIG = UEGlobal.GetDataMan().GetData((uint)data.roleid, ID_SPACE.ID_SPACE_CONFIG, out dt) as MONSTER_CONFIG;
			if (mONSTER_CONFIG != null && _name != null)
			{
				_name.text = mONSTER_CONFIG.name;
			}
		}
		else if (_name != null)
		{
			_name.text = UEDataUtil.UnmarshalString(data.name);
		}
		if (_profSp != null)
		{
			UEUITools.SetSpriteName(_profSp, UEPlayerUtil.GetProfIcon(data.prof));
			_profSp.alpha = 1f;
		}
		if (_gender != null)
		{
			_gender.text = ((pvpLadderBrief.gender != 0) ? UEGlobal.GetString("GENDER_FEMALE") : UEGlobal.GetString("GENDER_MALE"));
		}
		if (_lv != null)
		{
			_lv.text = pvpLadderBrief.level.ToString();
		}
		if (_vipLv != null)
		{
			_vipLv.text = data.vip_level.ToString();
		}
		if (_fightPower != null)
		{
			_fightPower.text = pvpLadderBrief.fight_value.ToString();
		}
	}

	private void ResetUI()
	{
		if (_rank != null)
		{
			_rank.text = string.Empty;
		}
		if (_profSp != null)
		{
			_profSp.alpha = 0f;
		}
		if (_name != null)
		{
			_name.text = string.Empty;
		}
		if (_gender != null)
		{
			_gender.text = string.Empty;
		}
		if (_lv != null)
		{
			_lv.text = string.Empty;
		}
		if (_vipLv != null)
		{
			_vipLv.text = string.Empty;
		}
		if (_fightPower != null)
		{
			_fightPower.text = string.Empty;
		}
	}
}
