using UEEngine;
using UENPCDef;
using UnityEngine;

public class DlgHelpHint : DlgPanel
{
	public Transform _center;

	public Transform[] _cornerLoad;

	public GameObject[] _corner;

	public GameObject[] _cornerTween;

	public GameObject[] _arrowHint;

	public UILabel[] _arrowHelpContent;

	public UITexture[] _texture;

	public UILabel[] _portriaitHelpContent;

	public Transform _left;

	public Transform _right;

	public Transform _portraitHintLeft;

	public Transform _portriatHintRight;

	public Camera _picCam;

	public UILabel[] _speakerName;

	private bool mIsAlignToImg;

	private float mCornerScale;

	private UISprite mArrowSprite;

	private bool mPrepareForward;

	private bool mPrepareBackward;

	private UEObject modelPlayer;

	private RenderTexture portraitTex;

	private bool waitLeftCallBack;

	private bool waitRightCallBack;

	private bool mLoaded;

	private int mArrowHintType;

	private Vector2 mCenter;

	public bool IsPlaying;

	public Transform DlgRoot { get; set; }

	public Vector3[] AlignCorners { get; set; }

	public Transform ObjToAlign { get; set; }

	public Transform DlgToAlign { get; set; }

	public int HintType { get; set; }

	public string HintText { get; set; }

	public int FrameType { get; set; }

	public float TweenDelte { get; set; }

	public int ModelID { get; set; }

	public int ModelNameID { get; set; }

	public int AudioID { get; set; }

	public DlgHelpHint()
	{
		HintType = 0;
		HintText = string.Empty;
		mIsAlignToImg = true;
		TweenDelte = 100f;
		mCornerScale = 1f;
		IsPlaying = false;
		mPrepareForward = false;
		mArrowHintType = 4;
	}

	public override void OnInit()
	{
		base.OnInit();
		Hide();
		DlgRoot = base.transform.parent;
		modelPlayer = null;
		portraitTex = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
		portraitTex.name = "DlgHelpHint tex";
		if (_picCam != null)
		{
			_picCam.allowHDR = false;
			_picCam.allowMSAA = false;
			_picCam.clearFlags = CameraClearFlags.SolidColor;
			_picCam.backgroundColor = new Color(0f, 0f, 0f, 0f);
			_picCam.targetTexture = portraitTex;
			_picCam.enabled = true;
			_picCam.cullingMask = 1 << 17;
			_picCam.Render();
		}
		Shader hintPortraitShader = UIShaderFinder.Find("UE/UI/UI_Portrait") ?? Shader.Find("UE/UI/UI_Portrait");
		if (_texture != null)
		{
			for (int i = 0; i < _texture.Length; i++)
			{
				if (_texture[i] != null)
				{
					if (hintPortraitShader != null && hintPortraitShader.isSupported)
					{
						_texture[i].shader = hintPortraitShader;
					}
					_texture[i].mainTexture = portraitTex;
				}
			}
		}
		_speakerName[0].text = string.Empty;
		_speakerName[1].text = string.Empty;
		waitLeftCallBack = false;
		waitRightCallBack = false;
		mLoaded = false;
		UEUITools.ResetTween(base.gameObject, 1, true);
	}

	public override void Hide()
	{
		base.Hide();
		base.gameObject.SetActive(false);
	}

	public override bool Show()
	{
		base.gameObject.SetActive(true);
		return base.Show();
	}

	public override void OnClose()
	{
		base.OnClose();
		if (portraitTex != null)
		{
			portraitTex.DiscardContents();
			portraitTex.Release();
			Object.Destroy(portraitTex);
			portraitTex = null;
		}
		if (modelPlayer == null)
		{
			return;
		}
		if (modelPlayer is UEDemoPlayer)
		{
			UEDemoPlayer uEDemoPlayer = modelPlayer as UEDemoPlayer;
			uEDemoPlayer.ObjTransform.parent = null;
			uEDemoPlayer.Visible = false;
			uEDemoPlayer.ObjTransform.localScale = Vector3.one;
			if (UEGlobal.GetDemoPlayerMan() != null)
			{
				UEGlobal.GetDemoPlayerMan().SetChild(uEDemoPlayer);
			}
		}
		else
		{
			modelPlayer.Release();
		}
		modelPlayer = null;
	}

	public float ClipBorder(float first, float second, bool bigger)
	{
		if (bigger)
		{
			return (!(first >= second)) ? second : first;
		}
		return (!(first <= second)) ? second : first;
	}

	public bool AlignToImage(Transform trans)
	{
		mIsAlignToImg = true;
		ObjToAlign = trans;
		if (ObjToAlign == null || !ObjToAlign.gameObject.activeSelf)
		{
			return false;
		}
		UIWidget component = ObjToAlign.GetComponent<UIWidget>();
		if (component != null)
		{
			float num = 99999f;
			float num2 = -99999f;
			float num3 = 99999f;
			float num4 = -99999f;
			for (int i = 0; i < 4; i++)
			{
				if (component.worldCorners[i].x < num)
				{
					num = component.worldCorners[i].x;
				}
				else if (component.worldCorners[i].x > num2)
				{
					num2 = component.worldCorners[i].x;
				}
				if (component.worldCorners[i].y < num3)
				{
					num3 = component.worldCorners[i].y;
				}
				else if (component.worldCorners[i].y > num4)
				{
					num4 = component.worldCorners[i].y;
				}
			}
			if (AlignCorners == null)
			{
				AlignCorners = new Vector3[4];
			}
			AlignCorners[0].x = num;
			AlignCorners[0].y = num3;
			AlignCorners[1].x = num;
			AlignCorners[1].y = num4;
			AlignCorners[2].x = num2;
			AlignCorners[2].y = num4;
			AlignCorners[3].x = num2;
			AlignCorners[3].y = num3;
			mArrowSprite = _corner[0].GetComponent<UISprite>();
			if (mArrowSprite != null)
			{
				mCornerScale = Mathf.Min(component.width / mArrowSprite.width, component.height / mArrowSprite.height);
				UEMathUtil.Clamp(ref mCornerScale, 0f, 1f);
				return true;
			}
			UELogMan.LogError(UEUITools.GetHierarchy(_corner[0].gameObject) + " is not a UISprite !");
			return false;
		}
		UELogMan.LogError(UEUITools.GetHierarchy(trans.gameObject) + " is not a UIWidget !");
		return false;
	}

	public bool AlignToRect(Transform dlgTrans, int[] rect)
	{
		mIsAlignToImg = false;
		DlgToAlign = dlgTrans;
		if (DlgToAlign != null && !DlgToAlign.gameObject.activeSelf)
		{
			return false;
		}
		if (AlignCorners == null)
		{
			AlignCorners = new Vector3[4];
		}
		AlignCorners[0].x = rect[0];
		AlignCorners[0].y = rect[3];
		AlignCorners[1].x = rect[0];
		AlignCorners[1].y = rect[1];
		AlignCorners[2].x = rect[2];
		AlignCorners[2].y = rect[1];
		AlignCorners[3].x = rect[2];
		AlignCorners[3].y = rect[3];
		mArrowSprite = _corner[0].GetComponent<UISprite>();
		if (mArrowSprite != null)
		{
			float num = rect[2] - rect[0];
			float num2 = rect[3] - rect[1];
			mCornerScale = Mathf.Min(num / (float)mArrowSprite.width, num2 / (float)mArrowSprite.height);
			UEMathUtil.Clamp(ref mCornerScale, 0f, 1f);
			return true;
		}
		UELogMan.LogError(UEUITools.GetHierarchy(_corner[0].gameObject) + " is not a UISprite !");
		return false;
	}

	public void ShowInfo()
	{
		Show();
		for (int i = 0; i < _corner.Length; i++)
		{
			_corner[i].transform.localScale = new Vector3(mCornerScale, mCornerScale, mCornerScale);
		}
		_cornerLoad[0].position = AlignCorners[0];
		_cornerLoad[1].position = AlignCorners[1];
		_cornerLoad[2].position = AlignCorners[3];
		_cornerLoad[3].position = AlignCorners[2];
		mCenter = new Vector2((_cornerLoad[0].localPosition.x + _cornerLoad[2].localPosition.x) / 2f, (_cornerLoad[0].localPosition.y + _cornerLoad[2].localPosition.y) / 2f);
		_portraitHintLeft.gameObject.SetActive(false);
		_portriatHintRight.gameObject.SetActive(false);
		for (int j = 0; j < _arrowHint.Length; j++)
		{
			_arrowHint[j].SetActive(false);
		}
		switch (HintType)
		{
		case 0:
			ShowArrowHint();
			break;
		case 1:
			ShowPortraitHint();
			break;
		case 9:
			mArrowHintType = 4;
			break;
		}
		UpdateArrowsAndFrame();
	}

	public void SetFrameTweens()
	{
		TweenPosition component = _corner[0].GetComponent<TweenPosition>();
		TweenPosition component2 = _corner[1].GetComponent<TweenPosition>();
		TweenPosition component3 = _corner[2].GetComponent<TweenPosition>();
		TweenPosition component4 = _corner[3].GetComponent<TweenPosition>();
		component.to = new Vector3(0f, 0f, 0f);
		component2.to = new Vector3(0f, 0f, 0f);
		component3.to = new Vector3(0f, 0f, 0f);
		component4.to = new Vector3(0f, 0f, 0f);
		component.from = new Vector3(0f - TweenDelte, 0f - TweenDelte, 0f);
		component2.from = new Vector3(0f - TweenDelte, TweenDelte, 0f);
		component3.from = new Vector3(TweenDelte, 0f - TweenDelte, 0f);
		component4.from = new Vector3(TweenDelte, TweenDelte, 0f);
	}

	public void ShowArrowHint()
	{
		if (mCenter.x < _center.localPosition.x)
		{
			if (mCenter.y < _center.localPosition.y)
			{
				mArrowHintType = 3;
			}
			else
			{
				mArrowHintType = 2;
			}
		}
		else if (mCenter.y < _center.localPosition.y)
		{
			mArrowHintType = 1;
		}
		else
		{
			mArrowHintType = 0;
		}
	}

	public void ShowPortraitHint()
	{
		string empty = string.Empty;
		empty = ((ModelID >= 0) ? UIUtility.ParseText(UEGlobal.GetDataMan().GetTalkTextByID((uint)ModelNameID)) : UEGlobal.GetHostPlayerName());
		if (mCenter.x > _center.localPosition.x)
		{
			_portraitHintLeft.gameObject.SetActive(true);
			_portriatHintRight.gameObject.SetActive(false);
			LoadModel(ModelID, true);
			_portriaitHelpContent[0].text = HintText;
			_speakerName[0].text = empty;
		}
		else
		{
			_portraitHintLeft.gameObject.SetActive(false);
			_portriatHintRight.gameObject.SetActive(true);
			LoadModel(ModelID, false);
			_portriaitHelpContent[1].text = HintText;
			_speakerName[1].text = empty;
		}
		mArrowHintType = 4;
	}

	public void UpdateArrowsAndFrame()
	{
		switch (mArrowHintType)
		{
		case 0:
			_arrowHint[0].SetActive(true);
			_arrowHelpContent[0].text = HintText;
			break;
		case 1:
			_arrowHint[1].SetActive(true);
			_arrowHelpContent[1].text = HintText;
			break;
		case 2:
			_arrowHint[2].SetActive(true);
			_arrowHelpContent[2].text = HintText;
			break;
		case 3:
			_arrowHint[3].SetActive(true);
			_arrowHelpContent[3].text = HintText;
			break;
		}
		switch (FrameType)
		{
		case 0:
			_corner[0].SetActive(true);
			_corner[1].SetActive(true);
			_corner[2].SetActive(true);
			_corner[3].SetActive(true);
			_cornerTween[0].SetActive(true);
			_cornerTween[1].SetActive(true);
			_cornerTween[2].SetActive(true);
			_cornerTween[3].SetActive(true);
			break;
		case 1:
			_corner[0].SetActive(false);
			_corner[1].SetActive(true);
			_corner[2].SetActive(true);
			_corner[3].SetActive(false);
			_cornerTween[0].SetActive(false);
			_cornerTween[1].SetActive(true);
			_cornerTween[2].SetActive(true);
			_cornerTween[3].SetActive(false);
			break;
		case 2:
			_corner[0].SetActive(true);
			_corner[1].SetActive(false);
			_corner[2].SetActive(false);
			_corner[3].SetActive(true);
			_cornerTween[0].SetActive(true);
			_cornerTween[1].SetActive(false);
			_cornerTween[2].SetActive(false);
			_cornerTween[3].SetActive(true);
			break;
		case 3:
			_corner[0].SetActive(false);
			_corner[1].SetActive(false);
			_corner[2].SetActive(false);
			_corner[3].SetActive(false);
			_cornerTween[0].SetActive(false);
			_cornerTween[1].SetActive(false);
			_cornerTween[2].SetActive(false);
			_cornerTween[3].SetActive(false);
			break;
		case 4:
		{
			_corner[0].SetActive(false);
			_corner[1].SetActive(false);
			_corner[2].SetActive(false);
			_corner[3].SetActive(false);
			_cornerTween[0].SetActive(false);
			_cornerTween[1].SetActive(false);
			_cornerTween[2].SetActive(false);
			_cornerTween[3].SetActive(false);
			DlgButton component = ObjToAlign.GetComponent<DlgButton>();
			if (component != null)
			{
				component.ShowSurroundEffect(true);
			}
			break;
		}
		}
	}

	private void LoadModel(int modelID, bool modelAtLeft)
	{
		string text = string.Empty;
		if (modelID > 0)
		{
			text = UEGlobal.GetDataMan().GetPathByID((uint)modelID);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
		}
		bool flag = false;
		if (modelID == -1)
		{
			UEHostPlayer hostPlayer = UEGlobal.GetHostPlayer();
			if (hostPlayer != null)
			{
				if (modelPlayer == null)
				{
					flag = true;
				}
				else
				{
					UEDemoPlayer uEDemoPlayer = modelPlayer as UEDemoPlayer;
					if (uEDemoPlayer == null)
					{
						flag = true;
					}
				}
				if (flag)
				{
					if (modelPlayer != null)
					{
						modelPlayer.Release();
						modelPlayer = null;
					}
					if (UEGlobal.GetDemoPlayerMan() != null)
					{
						UEDemoPlayer uEDemoPlayer2 = UEGlobal.GetDemoPlayerMan().GetDemoPlayer(21L);
						if (uEDemoPlayer2 == null || !uEDemoPlayer2.IsResComplete())
						{
							DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
							demoPlayerInfo.pid = 21L;
							demoPlayerInfo.profession = hostPlayer.Profession;
							demoPlayerInfo.gender = hostPlayer.Gender;
							demoPlayerInfo.skinId = hostPlayer.SkinID;
							demoPlayerInfo.weaponId = hostPlayer.Equips[0];
							demoPlayerInfo.effectLvl = hostPlayer.ServerEffectLvl;
							demoPlayerInfo.horcruxId = hostPlayer.HorcruxId;
							if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.PLAYER_HELP_HINT))
							{
								uEDemoPlayer2 = UEGlobal.GetDemoPlayerMan().CreateDemoPlayer(demoPlayerInfo);
							}
						}
						if (uEDemoPlayer2 != null)
						{
							uEDemoPlayer2.Visible = true;
							if (uEDemoPlayer2.PlayerEntity != null)
							{
								uEDemoPlayer2.PlayerEntity.Layer = 16;
							}
							modelPlayer = uEDemoPlayer2;
						}
					}
				}
			}
		}
		else if (modelID > 0)
		{
			if (modelPlayer == null)
			{
				flag = true;
			}
			else
			{
				UENPC uENPC = modelPlayer as UENPC;
				if (uENPC == null)
				{
					flag = true;
				}
				else if (uENPC.GetActiveEntity() != null)
				{
					if (uENPC.GetActiveEntity().PathName != text)
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				if (modelPlayer != null)
				{
					if (modelPlayer is UEDemoPlayer)
					{
						UEDemoPlayer uEDemoPlayer3 = modelPlayer as UEDemoPlayer;
						uEDemoPlayer3.ObjTransform.parent = null;
						uEDemoPlayer3.Visible = false;
						if (UEGlobal.GetDemoPlayerMan() != null)
						{
							UEGlobal.GetDemoPlayerMan().SetChild(uEDemoPlayer3);
						}
					}
					else
					{
						modelPlayer.Release();
					}
					modelPlayer = null;
				}
				UENPC uENPC2 = new UENPC(null);
				if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.PLAYER_HELP_HINT))
				{
					uENPC2.LoadNPCModel(text);
					uENPC2.GetActiveEntity().Layer = 16;
				}
				modelPlayer = uENPC2;
			}
		}
		if (modelAtLeft)
		{
			waitLeftCallBack = true;
			waitRightCallBack = false;
		}
		else
		{
			waitRightCallBack = true;
			waitLeftCallBack = false;
		}
	}

	protected override void Tick()
	{
		base.Tick();
		if (modelPlayer != null && !mLoaded)
		{
			UENPC uENPC = modelPlayer as UENPC;
			bool flag = false;
			if (uENPC != null && uENPC.GetActiveEntity() != null)
			{
				uENPC.GetActiveEntity().Update();
				if ((waitLeftCallBack || waitRightCallBack) && uENPC.ResReady)
				{
					flag = true;
				}
				if (flag)
				{
					GameObject gameObject = null;
					gameObject = ((!waitLeftCallBack) ? _right.gameObject : _left.gameObject);
					UEMonoTools.SetChildIdentity(gameObject, uENPC.ObjTransform.gameObject);
					LoadedCallBack(uENPC.GetActiveEntity());
					uENPC.PlayAction(NPC_ACTION.ACT_STAND);
					waitRightCallBack = false;
				}
				return;
			}
			UEDemoPlayer uEDemoPlayer = modelPlayer as UEDemoPlayer;
			if (uEDemoPlayer != null && uEDemoPlayer.PlayerEntity != null)
			{
				uEDemoPlayer.PlayerEntity.Update();
				if ((waitLeftCallBack || waitRightCallBack) && uEDemoPlayer.IsResReady(UEMODEL_TYPE.SKIN))
				{
					flag = true;
				}
				if (flag)
				{
					GameObject gameObject2 = null;
					gameObject2 = ((!waitLeftCallBack) ? _right.gameObject : _left.gameObject);
					UEMonoTools.SetChildIdentity(gameObject2, uEDemoPlayer.ObjTransform.gameObject);
					LoadedCallBack(uEDemoPlayer.PlayerEntity);
					waitLeftCallBack = false;
					waitRightCallBack = false;
				}
			}
			return;
		}
		UEDemoPlayer uEDemoPlayer2 = modelPlayer as UEDemoPlayer;
		if (uEDemoPlayer2 != null && uEDemoPlayer2.PlayerEntity != null)
		{
			uEDemoPlayer2.PlayerEntity.Update();
			bool flag2 = false;
			if ((waitLeftCallBack || waitRightCallBack) && uEDemoPlayer2.IsResReady(UEMODEL_TYPE.SKIN))
			{
				flag2 = true;
			}
			if (flag2)
			{
				GameObject gameObject3 = null;
				gameObject3 = ((!waitLeftCallBack) ? _right.gameObject : _left.gameObject);
				UEMonoTools.SetChildIdentity(gameObject3, uEDemoPlayer2.ObjTransform.gameObject);
				LoadedCallBack(uEDemoPlayer2.PlayerEntity);
				waitLeftCallBack = false;
				waitRightCallBack = false;
				flag2 = false;
				mLoaded = true;
			}
		}
	}

	private void LoadedCallBack(UEActorEntity actorEntity)
	{
		if (actorEntity != null)
		{
			actorEntity.Visible = true;
			actorEntity.Layer = 17;
			actorEntity.SetRenderLayer(17);
			if (actorEntity.GameObject != null)
			{
				actorEntity.GameObject.SetActive(true);
			}
			Transform modelTransform = actorEntity.GetModelTransform("HH_tou");
			if (modelTransform != null)
			{
				Vector3 position = modelTransform.position;
				position.z -= 2f;
				_picCam.transform.position = position;
			}
		}
	}
}
