using System.Collections.Generic;
using UEEngine;
using UENPCDef;
using UnityEngine;

public class DlgNormalDialog : DlgPanel
{
	public List<string> emotionNames;

	public UITexture texture;

	public DlgBgRichLabel content;

	public Transform leftDir;

	public Transform rightDir;

	public Camera picCam;

	public UIPlayTween onShowAni;

	public UILabel speakerName;

	public DlgButton contentBtn;

	private UEObject modelPlayer;

	private RenderTexture portraitTex;

	private bool waitLeftCallBack;

	private bool waitRightCallBack;

	private TALK_PROC curDialogTemplate;

	public override void OnInit()
	{
		base.OnInit();
		modelPlayer = null;
		EnsurePortraitRT();
		speakerName.text = string.Empty;
		contentBtn.SetOnClickCallback(OnClickDialog);
		SetInvisible(false);
	}

	private void EnsurePortraitRT()
	{
		if (portraitTex == null)
		{
			portraitTex = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
			portraitTex.name = "DlgNormalDialog tex";
		}
		if (picCam != null)
		{
			picCam.allowHDR = false;
			picCam.allowMSAA = false;
			picCam.clearFlags = CameraClearFlags.SolidColor;
			// Claude: the portrait RT uses inverted alpha (UE/UI/UI_Portrait shows 1 - a); character shaders write a = 0,
			// so the cleared background must have a = 1 to stay transparent.
			picCam.backgroundColor = new Color(0f, 0f, 0f, 1f);
			picCam.targetTexture = portraitTex;
			picCam.enabled = true;
			// Claude: the dialog panel re-applies its UI layer (16) to all children when shown, so the model
			// ends up on layer 16, not 17. The original prefab camera renders both layers (16 | 17).
			picCam.cullingMask = (1 << 16) | (1 << 17);
		}
		if (texture != null)
		{
			Shader portraitShader = UIShaderFinder.Find("UE/UI/UI_Portrait") ?? Shader.Find("UE/UI/UI_Portrait");
			if (portraitShader != null && portraitShader.isSupported)
			{
				texture.shader = portraitShader;
			}
			texture.mainTexture = portraitTex;
		}
	}

	public void SetInvisible(bool isVisible)
	{
		if (isVisible == IsShow())
		{
			return;
		}
		Show(isVisible);
		if (isVisible)
		{
			onShowAni.Play(true);
			return;
		}
		if (modelPlayer != null)
		{
			modelPlayer.Release();
		}
		modelPlayer = null;
	}

	protected override void Tick()
	{
		base.Tick();
		if (modelPlayer == null)
		{
			return;
		}
		UENPC uENPC = modelPlayer as UENPC;
		if (uENPC != null && uENPC.GetActiveEntity() != null)
		{
			uENPC.Tick((uint)(Time.deltaTime * 1000f));
			uENPC.GetActiveEntity().Update();
			bool flag = false;
			if ((waitLeftCallBack || waitRightCallBack) && uENPC.ResReady)
			{
				flag = true;
			}
			if (flag)
			{
				GameObject gameObject = null;
				gameObject = ((!waitLeftCallBack) ? rightDir.gameObject : leftDir.gameObject);
				UEMonoTools.SetChildIdentity(gameObject, uENPC.ObjTransform.gameObject);
				LoadedCallBack(uENPC.GetActiveEntity());
				uENPC.PlayAction(NPC_ACTION.ACT_STAND);
				waitLeftCallBack = false;
				waitRightCallBack = false;
			}
			return;
		}
		UEDemoPlayer uEDemoPlayer = modelPlayer as UEDemoPlayer;
		if (uEDemoPlayer != null && uEDemoPlayer.PlayerEntity != null)
		{
			uEDemoPlayer.PlayerEntity.Update();
			bool flag2 = false;
			if ((waitLeftCallBack || waitRightCallBack) && uEDemoPlayer.IsResReady(UEMODEL_TYPE.SKIN))
			{
				flag2 = true;
			}
			if (flag2)
			{
				GameObject gameObject2 = null;
				gameObject2 = ((!waitLeftCallBack) ? rightDir.gameObject : leftDir.gameObject);
				UEMonoTools.SetChildIdentity(gameObject2, uEDemoPlayer.ObjTransform.gameObject);
				LoadedCallBack(uEDemoPlayer.PlayerEntity);
				waitLeftCallBack = false;
				waitRightCallBack = false;
			}
		}
	}

	public void ShowDialog(TALK_PROC dialog)
	{
		EnsurePortraitRT();
		if (dialog != null)
		{
			LoadModel(dialog.modelID, dialog.modelDir);
			if (content != null)
			{
				string text = UIUtility.ParseText(UEGlobal.GetDataMan().GetTalkTextByID(dialog.text));
				string text2 = ChangeToRichText(text);
				content.SetText(text2);
			}
			speakerName.text = UIUtility.ParseText(UEGlobal.GetDataMan().GetTalkTextByID(dialog.text_name));
			curDialogTemplate = dialog;
		}
	}

	private void LoadModel(int pathID, TALK_PROC.ModelDirType dirType)
	{
		string value = string.Empty;
		if (pathID > 0)
		{
			value = UEGlobal.GetDataMan().GetPathByID((uint)pathID);
			if (string.IsNullOrEmpty(value))
			{
				return;
			}
		}
		bool flag = false;
		if (pathID == -1)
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
							demoPlayerInfo.horcruxId = hostPlayer.HorcruxId;
							if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MISC_NORMAL_DIALOG))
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
		else if (pathID > 0)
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
					if (string.IsNullOrEmpty(uENPC.GetActiveEntity().PathName) || !uENPC.GetActiveEntity().PathName.Equals(value))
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
				if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MISC_NORMAL_DIALOG))
				{
					uENPC2.LoadNPCModel(value, LOADPRIORITY.HIGH, true);
					uENPC2.Visible = true;
					uENPC2.GetActiveEntity().Layer = 16;
				}
				modelPlayer = uENPC2;
			}
		}
		if (dirType == TALK_PROC.ModelDirType.LEFT)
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

	private void LoadedCallBack(UEActorEntity actorEntity)
	{
		if (actorEntity != null)
		{
			actorEntity.Visible = true;
			actorEntity.Layer = 17;
			actorEntity.SetRenderLayer(17);
			Transform modelTransform = actorEntity.GetModelTransform("HH_tou");
			if (modelTransform != null)
			{
				Vector3 position = modelTransform.position;
				position.z -= 2f;
				picCam.transform.position = position;
			}
		}
	}

	public override void Close()
	{
		base.Close();
		if (modelPlayer != null)
		{
			if (modelPlayer is UEDemoPlayer)
			{
				UEDemoPlayer uEDemoPlayer = modelPlayer as UEDemoPlayer;
				uEDemoPlayer.ObjTransform.parent = null;
				uEDemoPlayer.Visible = false;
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
		if (portraitTex != null)
		{
			portraitTex.DiscardContents();
			portraitTex.Release();
			Object.Destroy(portraitTex);
			portraitTex = null;
		}
		DlgTeamMate dialog = UEGlobal.GetUIMan().GetDialog<DlgTeamMate>();
		if (dialog != null)
		{
			dialog.Show();
		}
	}

	private void OnClickDialog()
	{
		UEDialogMan dialogMan = UEGlobal.GetDialogMan();
		if (dialogMan != null && curDialogTemplate != null)
		{
			dialogMan.ClickDialog(curDialogTemplate.id_talk);
		}
	}

	private string ChangeToRichText(string text)
	{
		string text2 = text;
		if (emotionNames != null)
		{
			for (int i = 0; i < emotionNames.Count; i++)
			{
				if (!string.IsNullOrEmpty(emotionNames[i]))
				{
					string text3 = GetText(emotionNames[i]);
					if (!string.IsNullOrEmpty(text3) && text2.Contains(text3))
					{
						string linkText = GetLinkText(emotionNames[i]);
						text2 = text2.Replace(text3, linkText);
					}
				}
			}
		}
		return text2;
	}

	private string GetText(string inputstr)
	{
		if (inputstr != null)
		{
			return string.Format("[{0}]", inputstr);
		}
		return null;
	}

	private string GetLinkText(string inputstr)
	{
		return "*#img=" + inputstr + "#*";
	}
}
