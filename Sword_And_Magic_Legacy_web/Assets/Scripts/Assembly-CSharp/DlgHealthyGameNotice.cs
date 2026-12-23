using UnityEngine;

public class DlgHealthyGameNotice : DlgPanel
{
	public UITexture _mainTex;

	public float _delayTime;

	public float _openTime = 0.5f;

	public float _waitTime = 4f;

	public float _closeTime = 0.5f;

	public bool isFullScreen;

	private float _startTime;

	private float _playTime;

	private bool _setState;

	public override void OnCreate()
	{
		_startTime = 0f;
		_playTime = 0f;
		_setState = false;
		_mainTex.alpha = 0f;
		Texture mainTexture = _mainTex.mainTexture;
		if (mainTexture != null && isFullScreen)
		{
			float num = (float)Screen.width / (float)mainTexture.width;
			float num2 = (float)Screen.height / (float)mainTexture.height;
			float num3 = ((!(num < num2)) ? num2 : num);
			float num4 = 1f;
			if (UIRoot.list != null && UIRoot.list.Count > 0)
			{
				num4 = UIRoot.list[0].pixelSizeAdjustment;
			}
			_mainTex.SetDimensions((int)((float)mainTexture.width * num3 * num4), (int)((float)mainTexture.height * num3 * num4));
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (_delayTime > 0f && _startTime < _delayTime)
		{
			_startTime += Time.deltaTime;
			return;
		}
		float alpha = 0f;
		_playTime += Time.deltaTime;
		if (_playTime <= _openTime)
		{
			alpha = _playTime / _openTime;
		}
		else if (_playTime > _openTime && _playTime <= _openTime + _waitTime)
		{
			alpha = 1f;
		}
		else if (_playTime > _openTime + _waitTime && _playTime <= _openTime + _waitTime + _closeTime)
		{
			alpha = 1f - (_playTime - (_openTime + _waitTime)) / _closeTime;
		}
		else if (!_setState)
		{
			alpha = 0f;
			UEMainFrame.Get().SetClientState(UEMainFrame.CLIENT_STATE.UPDATE);
			UEMainFrame.SetUpResolution();
			_setState = true;
			Object.Destroy(base.gameObject);
		}
		if (_mainTex != null)
		{
			_mainTex.alpha = alpha;
		}
	}
}
