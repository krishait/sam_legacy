using UEEngine;
using UnityEngine;

public class DlgElementPowerShow : DlgChild
{
	public UISprite[] powerLevels;

	public GameObject[] tweenRoots;

	public GameObject[] effectRoots;

	public Transform powerLevelMaxTrans;

	public Transform[] powerBtns;

	public string effectPath;

	private Object _buffLevelMaxEffect;

	private bool _isBuffLevelMaxEffectCallBack;

	private bool _isBtnEffectCallBack;

	private int _level;

	private bool _isInitOver;

	private GameObject[] powerBtnEffects;

	private bool _isBtnEffectShow;

	private string _spriteName;

	private string _spriteDisName;

	private UIEffect[] powerEffects;

	private void SetActive(bool yesOrNo)
	{
		base.gameObject.SetActive(yesOrNo);
	}

	public override void OnInit()
	{
		base.OnInit();
		UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
		if (hostPlayer != null && UEGlobal.GetHostPlayer().Profession > 0)
		{
			InitResData(UEGlobal.GetHostPlayer().Profession, UEGlobal.GetHostPlayer().Branch);
		}
		SetActive(false);
		if (powerLevels != null)
		{
			powerEffects = new UIEffect[powerLevels.Length];
		}
	}

	public void InitResData(int profession, int branch)
	{
		OnDestroy();
		_isInitOver = true;
		string levelMaxEffectPath = null;
		string btnEffectPath = null;
		UEBuffLevelShowConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UEBuffLevelShowConfig>(UEXmlConfigMan.ConfigType.BuffLevelShow);
		config.GetResPathByProfession(profession, branch, ref _spriteName, ref levelMaxEffectPath, ref btnEffectPath);
		if (!string.IsNullOrEmpty(_spriteName))
		{
			_spriteDisName = _spriteName + "_Disable";
			for (int i = 0; i < powerLevels.Length; i++)
			{
				UEUITools.SetSpriteName(powerLevels[i], _spriteDisName);
			}
		}
	}

	public void UpdateShowData(int level)
	{
		if (!_isInitOver)
		{
			return;
		}
		if (level < 0)
		{
			level = 0;
		}
		if (level > 0)
		{
			SetActive(true);
		}
		else
		{
			SetActive(false);
		}
		for (int i = 0; i < powerLevels.Length; i++)
		{
			if (i < level)
			{
				UEUITools.SetSpriteName(powerLevels[i], _spriteName);
			}
			else
			{
				UEUITools.SetSpriteName(powerLevels[i], _spriteDisName);
				tweenRoots[i].SetActive(false);
			}
			if (i >= _level && i < level)
			{
				tweenRoots[i].SetActive(true);
				UEUITools.PlayTween(powerLevels[i].transform.parent.gameObject, 40);
			}
		}
		_level = level;
		if (_level == powerLevels.Length && !string.IsNullOrEmpty(effectPath))
		{
			for (int j = 0; j < effectRoots.Length; j++)
			{
				if (powerEffects[j] != null)
				{
					powerEffects[j].SetVisible(true);
					continue;
				}
				for (int k = 0; k < effectRoots[j].transform.childCount; k++)
				{
					Object.Destroy(effectRoots[j].transform.GetChild(k).gameObject);
				}
				UEGlobal.AddUIEffect(effectPath, effectRoots[j].transform, AddEffectCallBack);
			}
			return;
		}
		for (int l = 0; l < effectRoots.Length; l++)
		{
			if (powerEffects[l] != null)
			{
				powerEffects[l].SetVisible(false);
			}
		}
	}

	private void AddEffectCallBack(UIEffect effect)
	{
		if (effect == null)
		{
			return;
		}
		for (int i = 0; i < effectRoots.Length; i++)
		{
			if (effectRoots[i].transform == effect.Bind)
			{
				if (powerEffects[i] == null)
				{
					powerEffects[i] = effect;
				}
				else
				{
					effect.Destory();
				}
				break;
			}
		}
	}

	public void UpdateBtnEffectShow(bool isBtnEffectShow, bool initCallBack = false)
	{
		if (initCallBack || _isBtnEffectShow != isBtnEffectShow)
		{
			_isBtnEffectShow = isBtnEffectShow;
			if (isBtnEffectShow && _buffLevelMaxEffect != null)
			{
				GameObject gameObject = UEMonoTools.Instantiate(_buffLevelMaxEffect) as GameObject;
				gameObject.transform.position = powerLevelMaxTrans.position;
				gameObject.transform.localScale = Vector3.one;
				gameObject.transform.localRotation = Quaternion.identity;
				UEGameObjectUtil.SetLayer(gameObject, powerLevelMaxTrans.gameObject.layer);
			}
		}
	}

	private void BuffLevelMaxLoadCallBack(string path, object res)
	{
		_buffLevelMaxEffect = res as Object;
		_isBuffLevelMaxEffectCallBack = true;
	}

	private void BtnLoadCallBack(string path, object res)
	{
	}

	protected override void OnDestroy()
	{
		if (!_isBuffLevelMaxEffectCallBack || !_isBtnEffectCallBack)
		{
			string levelEffectPath = null;
			string levelMaxEffectPath = null;
			string btnEffectPath = null;
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null && UEGlobal.GetHostPlayer().Profession > 0)
			{
				UEBuffLevelShowConfig config = UEGlobal.GetXmlConfigMan().GetConfig<UEBuffLevelShowConfig>(UEXmlConfigMan.ConfigType.BuffLevelShow);
				config.GetResPathByProfession(UEGlobal.GetHostPlayer().Profession, UEGlobal.GetHostPlayer().Branch, ref levelEffectPath, ref levelMaxEffectPath, ref btnEffectPath);
				if (!string.IsNullOrEmpty(levelMaxEffectPath) && !_isBuffLevelMaxEffectCallBack)
				{
					UEUITools.ReleaseAsset(levelMaxEffectPath, BuffLevelMaxLoadCallBack);
				}
				if (!string.IsNullOrEmpty(btnEffectPath) && !_isBtnEffectCallBack)
				{
					UEUITools.ReleaseAsset(btnEffectPath, BtnLoadCallBack);
				}
			}
		}
		if (powerEffects == null)
		{
			return;
		}
		for (int i = 0; i < powerEffects.Length; i++)
		{
			if (powerEffects[i] != null)
			{
				powerEffects[i].Destory();
				powerEffects[i] = null;
			}
		}
	}

	protected override void Tick()
	{
		if (powerBtnEffects != null && powerBtnEffects.Length == powerBtns.Length)
		{
			for (int i = 0; i < powerBtnEffects.Length; i++)
			{
				powerBtnEffects[i].transform.position = powerBtns[i].transform.position;
			}
		}
	}
}
