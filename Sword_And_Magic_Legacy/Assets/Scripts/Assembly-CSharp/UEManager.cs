using UEEngine;
using UnityEngine;

public class UEManager
{
	public class MAN_TYPE
	{
		public const int MAN_INVALID = -1;

		public const int MAN_PLAYER = 0;

		public const int MAN_NPC = 1;

		public const int MAN_MATTER = 2;

		public const int MAN_SUBOBJ = 3;

		public const int MAN_WEDDINGCAR = 4;

		public const int MAN_HOMELAND_OBJ = 5;

		public const int MAN_FURNITURE_OBJ = 6;

		public const int MAN_MAID = 7;

		public const int MAN_COUNT = 8;

		public static uint GetTypeMask(int type)
		{
			return (type > -1 && type < 8) ? ((uint)(1 << type)) : 0u;
		}
	}

	public UEWorld masterWorld { get; private set; }

	public int idManger { get; set; }

	public GameObject ManObj { get; set; }

	public UEManager()
	{
		idManger = -1;
	}

	public UEManager(UEWorld world)
	{
		masterWorld = world;
	}

	public virtual void Tick(uint deltime)
	{
	}

	public virtual bool OnEnterWorld(UEWorld uEWorld)
	{
		return true;
	}

	public virtual bool OnLeaveWorld()
	{
		if (null != ManObj)
		{
			UEMonoTools.Destroy(ManObj);
			ManObj = null;
		}
		return true;
	}

	public virtual void OnLoadCenterChanged()
	{
	}

	public virtual bool RayTrace(UERayTrace pTraceInfo)
	{
		return false;
	}

	public virtual bool BrushTrace(BrushTraceInfo info)
	{
		return false;
	}
}
