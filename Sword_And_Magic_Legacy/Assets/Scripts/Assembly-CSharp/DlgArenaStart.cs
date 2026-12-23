using UnityEngine;

public class DlgArenaStart : DlgPanel
{
	public int _time_send_milisec = 3000;

	public int _time_close_milisec = 4000;

	public UILabel _hostName;

	public UILabel _enemyName;

	public UISprite _hostProfIcon;

	public UISprite _enemyProfIcon;

	private UECounter _sendCnt = new UECounter();

	private UECounter _closeCnt = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		_sendCnt.period = (uint)_time_send_milisec;
		_sendCnt.Reset();
		_closeCnt.period = (uint)((_time_close_milisec <= _time_send_milisec) ? _time_send_milisec : _time_close_milisec);
		_closeCnt.Reset();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null)
		{
			if (_hostName != null)
			{
				_hostName.text = hostPlayer.Name;
			}
			if (_hostProfIcon != null)
			{
				UEUITools.SetSpriteName(_hostProfIcon, UEPlayerUtil.GetHeadIcon(hostPlayer.Profession, hostPlayer.Gender));
			}
		}
		if (DlgArenaOffLine._lastChoosedEnemyInfo != null)
		{
			if (_enemyName != null)
			{
				_enemyName.text = DlgArenaOffLine._lastChoosedEnemyInfo.name;
			}
			if (_enemyProfIcon != null)
			{
				UEUITools.SetSpriteName(_enemyProfIcon, UEPlayerUtil.GetHeadIcon(DlgArenaOffLine._lastChoosedEnemyInfo.prof, DlgArenaOffLine._lastChoosedEnemyInfo.gender));
			}
		}
	}

	protected override void Tick()
	{
		base.Tick();
		uint cnt = (uint)(Time.deltaTime * 1000f);
		if (!_sendCnt.IsFull() && _sendCnt.IncCounter(cnt))
		{
			UEC2SCmd.CmdPlayerEnterPvPCombat();
		}
		if (_closeCnt.IncCounter(cnt))
		{
			Close();
		}
	}
}
