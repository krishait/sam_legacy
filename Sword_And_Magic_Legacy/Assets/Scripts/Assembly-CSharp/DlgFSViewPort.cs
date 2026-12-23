using UEEngine;
using UENPCDef;
using UnityEngine;

public class DlgFSViewPort : Dlg3DViewPort
{
	public Transform leftModel;

	public Transform rightModel;

	private UEObject modelLeft;

	private UEObject modelRight;

	private bool waitLeftCallBack;

	private bool waitRightCallBack;

	private TALK_PROC.ModelDirType curDirType;

	protected override void OnEnable()
	{
		base.OnEnable();
		DlgRoot.Instance.Reset3DViewCam();
		DlgRoot.Instance.Camera3DViewport.cullingMask = 8705;
		DlgRoot.Instance.Camera3DViewport.orthographic = true;
		DlgRoot.Instance.Camera3DViewport.orthographicSize = 1f;
		DlgRoot.Instance.Camera3DViewport.gameObject.SetActive(true);
		InitViewPort();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		CleanData();
		DlgRoot.Instance.Reset3DViewCam();
		DlgRoot.Instance.Camera3DViewport.gameObject.SetActive(false);
	}

	public override void OnClose()
	{
		base.OnClose();
		CleanData();
	}

	public void LoadModel(int pathID, TALK_PROC.ModelDirType dirType)
	{
		string text = string.Empty;
		if (pathID > 0)
		{
			text = UEGlobal.GetDataMan().GetPathByID((uint)pathID);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
		}
		curDirType = dirType;
		if (dirType == TALK_PROC.ModelDirType.LEFT)
		{
			DoLoadModel(ref modelLeft, pathID, text, dirType);
			if (modelRight != null)
			{
				modelRight.SetGrayEffect(true);
			}
			if (modelLeft != null)
			{
				modelLeft.SetGrayEffect(false);
			}
		}
		else
		{
			DoLoadModel(ref modelRight, pathID, text, dirType);
			if (modelLeft != null)
			{
				modelLeft.SetGrayEffect(true);
			}
			if (modelRight != null)
			{
				modelRight.SetGrayEffect(false);
			}
		}
	}

	private void DoLoadModel(ref UEObject modelPlayer, int pathID, string path, TALK_PROC.ModelDirType dirType)
	{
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
						UEDemoPlayer uEDemoPlayer2 = UEGlobal.GetDemoPlayerMan().GetDemoPlayer(20L);
						if (uEDemoPlayer2 == null || !uEDemoPlayer2.IsResComplete())
						{
							DemoPlayerInfo demoPlayerInfo = new DemoPlayerInfo();
							demoPlayerInfo.pid = 20L;
							demoPlayerInfo.profession = hostPlayer.Profession;
							demoPlayerInfo.gender = hostPlayer.Gender;
							demoPlayerInfo.skinId = hostPlayer.SkinID;
							demoPlayerInfo.weaponId = hostPlayer.Equips[0];
							demoPlayerInfo.effectLvl = hostPlayer.ServerEffectLvl;
							demoPlayerInfo.horcruxId = hostPlayer.HorcruxId;
							if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MISC_FULL_SCREEN))
							{
								uEDemoPlayer2 = UEGlobal.GetDemoPlayerMan().CreateDemoPlayer(demoPlayerInfo);
							}
						}
						if (uEDemoPlayer2 != null)
						{
							uEDemoPlayer2.Visible = false;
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
				else if (uENPC.GetActiveEntity() == null || string.IsNullOrEmpty(uENPC.GetActiveEntity().PathName) || !uENPC.GetActiveEntity().PathName.Equals(path))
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
				if (UEGlobal.CanLoadUIModel(UEConfig.UIModelID.MISC_FULL_SCREEN))
				{
					uENPC2.LoadNPCModel(path, LOADPRIORITY.HIGH, true);
				}
				uENPC2.Visible = false;
				modelPlayer = uENPC2;
			}
		}
		if (!flag)
		{
			return;
		}
		if (dirType == TALK_PROC.ModelDirType.LEFT)
		{
			waitLeftCallBack = true;
			if (modelPlayer != null)
			{
				modelPlayer.ObjTransform.parent = leftModel;
				modelPlayer.ObjTransform.localPosition = Vector3.zero;
				modelPlayer.ObjTransform.localRotation = Quaternion.identity;
				modelPlayer.ObjTransform.localScale = Vector3.one;
			}
		}
		else
		{
			waitRightCallBack = true;
			if (modelPlayer != null)
			{
				modelPlayer.ObjTransform.parent = rightModel;
				modelPlayer.ObjTransform.localPosition = Vector3.zero;
				modelPlayer.ObjTransform.localRotation = Quaternion.identity;
				modelPlayer.ObjTransform.localScale = Vector3.one;
			}
		}
	}

	private void CleanData()
	{
		if (modelLeft != null)
		{
			if (modelLeft is UEDemoPlayer)
			{
				UEDemoPlayer uEDemoPlayer = modelLeft as UEDemoPlayer;
				uEDemoPlayer.ObjTransform.parent = null;
				uEDemoPlayer.Visible = false;
				if (UEGlobal.GetDemoPlayerMan() != null)
				{
					UEGlobal.GetDemoPlayerMan().SetChild(uEDemoPlayer);
				}
			}
			else
			{
				modelLeft.Release();
			}
			modelLeft = null;
		}
		if (modelRight == null)
		{
			return;
		}
		if (modelRight is UEDemoPlayer)
		{
			UEDemoPlayer uEDemoPlayer2 = modelRight as UEDemoPlayer;
			uEDemoPlayer2.ObjTransform.parent = null;
			uEDemoPlayer2.Visible = false;
			if (UEGlobal.GetDemoPlayerMan() != null)
			{
				UEGlobal.GetDemoPlayerMan().SetChild(uEDemoPlayer2);
			}
		}
		else
		{
			modelRight.Release();
		}
		modelRight = null;
	}

	protected override void Tick()
	{
		base.Tick();
		if (modelLeft != null)
		{
			UENPC uENPC = modelLeft as UENPC;
			if (uENPC != null && uENPC.GetActiveEntity() != null)
			{
				uENPC.Tick((uint)(Time.deltaTime * 1000f));
				uENPC.GetActiveEntity().Update();
				if (waitLeftCallBack && uENPC.ResReady)
				{
					if (curDirType == TALK_PROC.ModelDirType.RIGHT)
					{
						uENPC.SetGrayEffect(true);
					}
					uENPC.Visible = true;
					uENPC.PlayAction(NPC_ACTION.ACT_STAND);
					waitLeftCallBack = false;
				}
			}
			else
			{
				UEDemoPlayer uEDemoPlayer = modelLeft as UEDemoPlayer;
				if (uEDemoPlayer != null && uEDemoPlayer.PlayerEntity != null)
				{
					uEDemoPlayer.PlayerEntity.Update();
					if (waitLeftCallBack && uEDemoPlayer.IsResReady(UEMODEL_TYPE.ENTITY))
					{
						if (curDirType == TALK_PROC.ModelDirType.RIGHT)
						{
							uEDemoPlayer.SetGrayEffect(true);
						}
						uEDemoPlayer.Visible = true;
						waitLeftCallBack = false;
					}
				}
			}
		}
		if (modelRight == null)
		{
			return;
		}
		UENPC uENPC2 = modelRight as UENPC;
		if (uENPC2 != null && uENPC2.GetActiveEntity() != null)
		{
			uENPC2.Tick((uint)(Time.deltaTime * 1000f));
			uENPC2.GetActiveEntity().Update();
			if (waitRightCallBack && uENPC2.ResReady)
			{
				if (curDirType == TALK_PROC.ModelDirType.LEFT)
				{
					uENPC2.SetGrayEffect(true);
				}
				uENPC2.Visible = true;
				uENPC2.PlayAction(NPC_ACTION.ACT_STAND);
				waitRightCallBack = false;
			}
			return;
		}
		UEDemoPlayer uEDemoPlayer2 = modelRight as UEDemoPlayer;
		if (uEDemoPlayer2 == null || uEDemoPlayer2.PlayerEntity == null)
		{
			return;
		}
		uEDemoPlayer2.PlayerEntity.Update();
		if (waitRightCallBack && uEDemoPlayer2.IsResReady(UEMODEL_TYPE.ENTITY))
		{
			if (curDirType == TALK_PROC.ModelDirType.LEFT)
			{
				uEDemoPlayer2.SetGrayEffect(true);
			}
			uEDemoPlayer2.Visible = true;
			waitRightCallBack = false;
		}
	}
}
