using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UEObjectUtil
{
	public class CompareBase
	{
		public bool DoHaveSimpleSort = true;

		public virtual void Prepare()
		{
		}

		public virtual void Sort(object[] array, int startIndex, int length)
		{
		}

		public virtual int Compare(object x, object y)
		{
			return 0;
		}
	}

	public class NPCVisibleCompare : CompareBase
	{
		private UEHostPlayer host;

		private UEHostInteratorMan interman;

		private static List<UENPC> bossList = new List<UENPC>();

		private static List<UENPC> interList = new List<UENPC>();

		private static List<UENPC> taskList = new List<UENPC>();

		private static List<UENPC> otherList = new List<UENPC>();

		public override void Prepare()
		{
			host = UEGlobal.GetHostPlayer();
			interman = UEGlobal.GetHostInteratorMan();
			bossList.Clear();
			interList.Clear();
			taskList.Clear();
			otherList.Clear();
		}

		public override void Sort(object[] array, int startIndex, int length)
		{
			UENPC uENPC = null;
			for (int i = startIndex; i < startIndex + length; i++)
			{
				UENPC uENPC2 = array[i] as UENPC;
				if (uENPC2 == null)
				{
					continue;
				}
				if (uENPC == null && host != null && uENPC2.NID == host.GetSelTarget())
				{
					uENPC = uENPC2;
					continue;
				}
				int num = 0;
				if (uENPC2.IsBoss())
				{
					num = 0;
					for (num = 0; num < bossList.Count && !(uENPC2.DistToHostH < bossList[num].DistToHostH); num++)
					{
					}
					bossList.Insert(num, uENPC2);
				}
				else if (interman != null && interman.IsHostInterator(uENPC2.NID))
				{
					num = 0;
					for (num = 0; num < interList.Count && !(uENPC2.DistToHostH < interList[num].DistToHostH); num++)
					{
					}
					interList.Insert(num, uENPC2);
				}
				else
				{
					num = 0;
					for (num = 0; num < otherList.Count && !(uENPC2.DistToHostH < otherList[num].DistToHostH); num++)
					{
					}
					otherList.Insert(num, uENPC2);
				}
			}
			int num2 = startIndex;
			if (uENPC != null)
			{
				array[num2++] = uENPC;
			}
			if (bossList != null && bossList.Count > 0)
			{
				for (int j = 0; j < bossList.Count; j++)
				{
					array[num2++] = bossList[j];
				}
			}
			if (interList != null && interList.Count > 0)
			{
				for (int k = 0; k < interList.Count; k++)
				{
					array[num2++] = interList[k];
				}
			}
			if (taskList != null && taskList.Count > 0)
			{
				for (int l = 0; l < taskList.Count; l++)
				{
					array[num2++] = taskList[l];
				}
			}
			if (otherList != null && otherList.Count > 0)
			{
				for (int m = 0; m < otherList.Count; m++)
				{
					array[num2++] = otherList[m];
				}
			}
		}

		public override int Compare(object x, object y)
		{
			UENPC uENPC = x as UENPC;
			UENPC uENPC2 = y as UENPC;
			if (uENPC == null || uENPC2 == null)
			{
				if (uENPC != null)
				{
					return -1;
				}
				if (uENPC2 != null)
				{
					return 1;
				}
				return 0;
			}
			if (host != null && host.GetSelTarget() != 0)
			{
				if (uENPC.NID == host.GetSelTarget())
				{
					return -1;
				}
				if (uENPC2.NID == host.GetSelTarget())
				{
					return 1;
				}
			}
			if (uENPC.IsBoss())
			{
				if (!uENPC2.IsBoss())
				{
					return -1;
				}
			}
			else if (uENPC2.IsBoss())
			{
				return 1;
			}
			if (interman != null)
			{
				if (interman.IsHostInterator(uENPC.NID))
				{
					if (!interman.IsHostInterator(uENPC2.NID))
					{
						return -1;
					}
				}
				else if (interman.IsHostInterator(uENPC2.NID))
				{
					return 1;
				}
			}
			float num = uENPC.DistToHostH - uENPC2.DistToHostH;
			if (num == 0f)
			{
				return 0;
			}
			return (num > 0f) ? 1 : (-1);
		}
	}

	public class PlayerVisibleCompare : CompareBase
	{
		private UEHostPlayer host;

		private UEHostInteratorMan interman;

		private static List<UEElsePlayer> teamList = new List<UEElsePlayer>();

		private static List<UEElsePlayer> interList = new List<UEElsePlayer>();

		private static List<UEElsePlayer> otherList = new List<UEElsePlayer>();

		public override void Prepare()
		{
			host = UEGlobal.GetHostPlayer();
			interman = UEGlobal.GetHostInteratorMan();
			teamList.Clear();
			interList.Clear();
			otherList.Clear();
		}

		public override void Sort(object[] array, int startIndex, int length)
		{
			UEElsePlayer uEElsePlayer = null;
			for (int i = startIndex; i < startIndex + length; i++)
			{
				UEElsePlayer uEElsePlayer2 = array[i] as UEElsePlayer;
				if (uEElsePlayer2 == null)
				{
					continue;
				}
				if (uEElsePlayer == null && host != null && uEElsePlayer2.CID == host.GetSelTarget())
				{
					uEElsePlayer = uEElsePlayer2;
					continue;
				}
				int num = 0;
				if (host.Team != null && host.Team.IsContainMember(uEElsePlayer2.CID))
				{
					num = 0;
					for (num = 0; num < teamList.Count && !(uEElsePlayer2.DistToHostH < teamList[num].DistToHostH); num++)
					{
					}
					teamList.Insert(num, uEElsePlayer2);
				}
				else if (interman != null && interman.IsHostInterator(uEElsePlayer2.CID))
				{
					num = 0;
					for (num = 0; num < interList.Count && !(uEElsePlayer2.DistToHostH < interList[num].DistToHostH); num++)
					{
					}
					interList.Insert(num, uEElsePlayer2);
				}
				else
				{
					num = 0;
					for (num = 0; num < otherList.Count && !(uEElsePlayer2.DistToHostH < otherList[num].DistToHostH); num++)
					{
					}
					otherList.Insert(num, uEElsePlayer2);
				}
			}
			int num2 = startIndex;
			if (uEElsePlayer != null)
			{
				array[num2++] = uEElsePlayer;
			}
			if (teamList != null && teamList.Count > 0)
			{
				for (int j = 0; j < teamList.Count; j++)
				{
					array[num2++] = teamList[j];
				}
			}
			if (interList != null && interList.Count > 0)
			{
				for (int k = 0; k < interList.Count; k++)
				{
					array[num2++] = interList[k];
				}
			}
			if (otherList != null && otherList.Count > 0)
			{
				for (int l = 0; l < otherList.Count; l++)
				{
					array[num2++] = otherList[l];
				}
			}
		}

		public override int Compare(object x, object y)
		{
			UEElsePlayer uEElsePlayer = x as UEElsePlayer;
			UEElsePlayer uEElsePlayer2 = y as UEElsePlayer;
			if (uEElsePlayer == null || uEElsePlayer2 == null)
			{
				if (uEElsePlayer != null)
				{
					return 1;
				}
				if (uEElsePlayer2 != null)
				{
					return -1;
				}
				return 0;
			}
			if (host != null)
			{
				if (host.Team != null)
				{
					if (host.Team.IsContainMember(uEElsePlayer.CID))
					{
						if (!host.Team.IsContainMember(uEElsePlayer2.CID))
						{
							return -1;
						}
					}
					else if (host.Team.IsContainMember(uEElsePlayer2.CID))
					{
						return 1;
					}
				}
				if (host.GetSelTarget() != 0)
				{
					if (uEElsePlayer.CID == host.GetSelTarget())
					{
						return -1;
					}
					if (uEElsePlayer2.CID == host.GetSelTarget())
					{
						return 1;
					}
				}
			}
			if (interman != null)
			{
				if (interman.IsHostInterator(uEElsePlayer.CID))
				{
					if (!interman.IsHostInterator(uEElsePlayer2.CID))
					{
						return -1;
					}
				}
				else if (interman.IsHostInterator(uEElsePlayer2.CID))
				{
					return 1;
				}
			}
			float num = uEElsePlayer.DistToHostH - uEElsePlayer2.DistToHostH;
			if (num == 0f)
			{
				return 0;
			}
			return (num > 0f) ? 1 : (-1);
		}
	}

	public class ObjDistanceCompare : CompareBase
	{
		public enum DistanceType
		{
			DISTANCE_TO_HOST = 0,
			DISTANCE_TO_HOST_H = 1,
			DISTANCE_TO_CAM_H = 2
		}

		public DistanceType disType = DistanceType.DISTANCE_TO_HOST_H;

		public ObjDistanceCompare()
		{
			DoHaveSimpleSort = false;
		}

		public override int Compare(object x, object y)
		{
			UEObject uEObject = x as UEObject;
			UEObject uEObject2 = y as UEObject;
			if (uEObject == null || uEObject2 == null)
			{
				if (uEObject != null)
				{
					return 1;
				}
				if (uEObject2 != null)
				{
					return -1;
				}
				return 0;
			}
			float num = 0f;
			switch (disType)
			{
			case DistanceType.DISTANCE_TO_HOST:
				num = uEObject.DistToHost - uEObject2.DistToHost;
				break;
			case DistanceType.DISTANCE_TO_HOST_H:
				num = uEObject.DistToHostH - uEObject2.DistToHostH;
				break;
			case DistanceType.DISTANCE_TO_CAM_H:
				num = uEObject.DistToCameraH - uEObject2.DistToCameraH;
				break;
			}
			if (num == 0f)
			{
				return 0;
			}
			return (num > 0f) ? 1 : (-1);
		}
	}

	public static NPCVisibleCompare npcVisibleComparer = new NPCVisibleCompare();

	public static PlayerVisibleCompare playerVisibleComparer = new PlayerVisibleCompare();

	public static ObjDistanceCompare objDistanceComparer = new ObjDistanceCompare();

	public static void EntityPlayQueueAction(UEActorEntity entity, UEActionParam param, bool queue = false)
	{
		if (entity != null)
		{
			if (queue)
			{
				entity.QueueAction(param);
			}
			else
			{
				entity.PlayAction(param);
			}
		}
	}

	public static Vector3 GetObjPosAsSkillTarget(long idObj)
	{
		UEObject uEObject = UEGlobal.GetObject(idObj);
		if (uEObject == null)
		{
			return UEGlobal.INVALID_POS;
		}
		return (!uEObject.IsHostPlayer()) ? uEObject.GetServerPos() : uEObject.GetPos();
	}

	public static ENEMY_FACTION_CONFIG GetEnemyFactionConfig()
	{
		SPECIAL_ID_CONFIG specialIDConfig = UEDataUtil.GetSpecialIDConfig();
		DATA_TYPE dt;
		if (specialIDConfig != null && specialIDConfig.enemy_faction_conf_id != 0)
		{
			return (ENEMY_FACTION_CONFIG)UEGlobal.GetDataMan().GetData(specialIDConfig.enemy_faction_conf_id, ID_SPACE.ID_SPACE_CONFIG, out dt);
		}
		return null;
	}

	public static void SetMatEffect(List<byte> buffVisuallst, UEObject obj)
	{
		if (obj == null)
		{
			return;
		}
		bool enable = false;
		bool enable2 = false;
		bool enable3 = false;
		bool enable4 = false;
		bool enable5 = false;
		bool enable6 = false;
		for (int i = 0; i < buffVisuallst.Count; i++)
		{
			UEBuffVisual buffVisualById = UEBuffVisualConfig.GetBuffVisualById(buffVisuallst[i]);
			if (buffVisualById != null)
			{
				switch (buffVisualById.shaderType)
				{
				case BuffVisualShaderType.TRANSPARENT:
					enable = true;
					break;
				case BuffVisualShaderType.CHILL:
					enable2 = true;
					break;
				case BuffVisualShaderType.SHIELD:
					enable3 = true;
					break;
				case BuffVisualShaderType.IMMUNE:
					enable4 = true;
					break;
				case BuffVisualShaderType.REFLECT_DAMAGE:
					enable5 = true;
					break;
				case BuffVisualShaderType.BLINK:
					enable6 = true;
					break;
				}
			}
		}
		if (obj is UEPlayer)
		{
			UEPlayer uEPlayer = obj as UEPlayer;
			if (uEPlayer.PlayerEntity != null && uEPlayer.PlayerEntity.IsLoaded())
			{
				uEPlayer.PlayerEntity.Transparent(enable);
				uEPlayer.PlayerEntity.Chill(enable2);
				uEPlayer.PlayerEntity.Shield(enable3);
				uEPlayer.PlayerEntity.Immune(enable4);
				uEPlayer.PlayerEntity.ReflectDamage(enable5);
				uEPlayer.PlayerEntity.Blink(enable6);
			}
			if (uEPlayer.MountEntity != null && uEPlayer.MountEntity.IsLoaded())
			{
				uEPlayer.MountEntity.Transparent(enable);
				uEPlayer.MountEntity.Chill(enable2);
				uEPlayer.MountEntity.Shield(enable3);
				uEPlayer.MountEntity.Immune(enable4);
				uEPlayer.MountEntity.ReflectDamage(enable5);
				uEPlayer.MountEntity.Blink(enable6);
			}
			if (uEPlayer.ChangedEntity != null && uEPlayer.ChangedEntity.IsLoaded())
			{
				uEPlayer.ChangedEntity.Transparent(enable);
				uEPlayer.ChangedEntity.Chill(enable2);
				uEPlayer.ChangedEntity.Shield(enable3);
				uEPlayer.ChangedEntity.Immune(enable4);
				uEPlayer.ChangedEntity.ReflectDamage(enable5);
				uEPlayer.ChangedEntity.Blink(enable6);
			}
			if (uEPlayer.PathMoveEntity != null && uEPlayer.PathMoveEntity.IsLoaded())
			{
				uEPlayer.PathMoveEntity.Transparent(enable);
				uEPlayer.PathMoveEntity.Chill(enable2);
				uEPlayer.PathMoveEntity.Shield(enable3);
				uEPlayer.PathMoveEntity.Immune(enable4);
				uEPlayer.PathMoveEntity.ReflectDamage(enable5);
				uEPlayer.PathMoveEntity.Blink(enable6);
			}
		}
		else
		{
			UEActorEntity activeEntity = obj.GetActiveEntity();
			if (activeEntity != null)
			{
				activeEntity.Transparent(enable);
				activeEntity.Chill(enable2);
				activeEntity.Shield(enable3);
				activeEntity.Immune(enable4);
				activeEntity.ReflectDamage(enable5);
				activeEntity.Blink(enable6);
			}
		}
	}

	public static void QuickSort(object[] array, CompareBase comparer, int startIndex, int length)
	{
		if (array != null && comparer != null && startIndex + length <= array.Length)
		{
			comparer.Prepare();
			if (comparer.DoHaveSimpleSort)
			{
				comparer.Sort(array, startIndex, length);
			}
			else
			{
				DoQuickSort(array, comparer, startIndex, length - 1);
			}
		}
	}

	private static void DoQuickSort(object[] array, CompareBase comparer, int low, int high)
	{
		if (low < high)
		{
			int num = QuickSortUnit(array, comparer, low, high);
			DoQuickSort(array, comparer, low, num - 1);
			DoQuickSort(array, comparer, num + 1, high);
		}
	}

	private static int QuickSortUnit(object[] array, CompareBase comparer, int low, int high)
	{
		object obj = array[low];
		while (low < high)
		{
			while (comparer.Compare(array[high], obj) != -1 && high > low)
			{
				high--;
			}
			array[low] = array[high];
			while (comparer.Compare(array[low], obj) != 1 && high > low)
			{
				low++;
			}
			array[high] = array[low];
		}
		array[low] = obj;
		return high;
	}

	public static void ShowDamageInfo(long idCaster, long idTarget, int damage, UENetDef.GP_DAMAGE_FLAG damageFlag)
	{
		string text = null;
		if (UENetDef.IsPlayerID(idTarget))
		{
			UEPlayer player = UEGlobal.GetPlayer(idTarget);
			if (player != null)
			{
				player.Damaged(idCaster, damage, damageFlag);
				text = player.Name;
			}
		}
		else if (UENetDef.IsNPCID(idTarget))
		{
			UENPC nPC = UEGlobal.GetNPC(idTarget);
			if (nPC != null)
			{
				nPC.Damaged(idCaster, damage, damageFlag);
				text = nPC.Name;
			}
		}
		if (!UENetDef.IsPlayerID(idCaster) || !UENetDef.IsPlayerID(idTarget) || damage <= 0)
		{
			return;
		}
		long hostPlayerID = UEGlobal.GetHostPlayerID();
		if (idCaster == hostPlayerID)
		{
			if (!string.IsNullOrEmpty(text))
			{
				UEGlobal.AddChannelMsgByKey(UENetDef.ChatChannel.FIGHT, "DO_DAMAGE", text, damage);
			}
		}
		else
		{
			if (idTarget != hostPlayerID)
			{
				return;
			}
			UEObject uEObject = UEGlobal.GetObject(idCaster);
			if (uEObject != null)
			{
				string text2 = null;
				if (UENetDef.IsNPCID(idCaster))
				{
					text2 = ((UENPC)uEObject).Name;
				}
				else if (UENetDef.IsPlayerID(idCaster))
				{
					text2 = ((UEPlayer)uEObject).Name;
				}
				if (!string.IsNullOrEmpty(text2))
				{
					UEGlobal.AddChannelMsgByKey(UENetDef.ChatChannel.FIGHT, "BE_DAMAGED", text2, damage);
				}
			}
		}
	}
}
