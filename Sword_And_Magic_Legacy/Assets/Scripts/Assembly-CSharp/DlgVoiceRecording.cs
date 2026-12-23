using UnityEngine;

public class DlgVoiceRecording : DlgPanel
{
	public UISlider _voiceSlider;

	private UECounter _cnt = new UECounter();

	public override void OnInit()
	{
		base.OnInit();
		_cnt.period = 60000u;
		_cnt.Reset();
	}

	protected override void Tick()
	{
		base.Tick();
		_cnt.IncCounter((uint)(Time.deltaTime * 1000f));
		if (_voiceSlider != null)
		{
			_voiceSlider.value = (float)_cnt.counter / (float)_cnt.period;
		}
	}
}
