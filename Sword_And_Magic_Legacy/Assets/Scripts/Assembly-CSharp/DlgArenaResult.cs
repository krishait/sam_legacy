using UnityEngine;

public class DlgArenaResult : DlgPanel
{
	public GameObject _winRoot;

	public GameObject _loseRoot;

	public UILabel _arenaLabel;

	public UILabel _towerLabel;

	public int _winAniGroup;

	public int _loseAniGroup;

	public int _showTime_milisec = 3000;

	private UECounter _cnt = new UECounter();

	public void Init(bool isWin, UEDungeon.DUNGEON_TYPE type = UEDungeon.DUNGEON_TYPE.ARENA3V3)
	{
		_cnt.period = (uint)_showTime_milisec;
		_cnt.Reset();
		if (isWin)
		{
			_winRoot.SetActive(true);
			_loseRoot.SetActive(false);
			UEUITools.PlayTween(_winRoot, _winAniGroup);
			return;
		}
		_loseRoot.SetActive(true);
		_winRoot.SetActive(false);
		switch (type)
		{
		case UEDungeon.DUNGEON_TYPE.ARENA3V3:
			if (_arenaLabel != null)
			{
				_arenaLabel.gameObject.SetActive(true);
			}
			if (_towerLabel != null)
			{
				_towerLabel.gameObject.SetActive(false);
			}
			break;
		case UEDungeon.DUNGEON_TYPE.TOWER:
			if (_arenaLabel != null)
			{
				_arenaLabel.gameObject.SetActive(false);
			}
			if (_towerLabel != null)
			{
				_towerLabel.gameObject.SetActive(true);
			}
			break;
		}
		UEUITools.PlayTween(_loseRoot, _loseAniGroup);
	}

	protected override void Tick()
	{
		base.Tick();
		if (_cnt.IncCounter((uint)(Time.deltaTime * 1000f)))
		{
			Close();
		}
	}
}
