using UEEngine;
using UnityEngine;

public class UEHostMove
{
	public struct MoveStamp
	{
		public Vector3 pos;

		public Vector3 faceDir;

		public Vector3 pushDir;

		public float speed;

		public uint coolTime;

		public int jumpCnt;

		public void Reset()
		{
			pos = Vector3.zero;
			faceDir = Vector3.forward;
			pushDir = Vector3.forward;
			speed = 0f;
			coolTime = 0u;
			jumpCnt = 0;
		}
	}

	private UEHostPlayer mHostPlayer;

	private Vector3 mBlockMove;

	private uint mMoveTime;

	private uint mMoveCmdInter;

	private uint mLastCnt;

	private MoveStamp mMoveStamp;

	private BrushTraceInfo mMeetWallBrushTrace = new BrushTraceInfo();

	public Vector3 LastPos { get; set; }

	public Vector3 LastSevPos { get; set; }

	public bool StartMove { get; set; }

	public bool MoveBlocked { get; set; }

	public float AverageSpeedH { get; set; }

	public bool SlideLock { get; set; }

	public UEHostMove(UEHostPlayer hp)
	{
		mHostPlayer = hp;
		mMoveStamp = default(MoveStamp);
		ResetMove();
	}

	public void Tick(uint deltime)
	{
		if (mHostPlayer != null)
		{
			UEMathUtil.ClampFloor(ref mLastCnt, 1u);
			Vector3 vec = mHostPlayer.GetPos() - LastPos;
			AverageSpeedH = UEMathUtil.MagnitudeH(vec) * 1000f / (float)mLastCnt;
			LastPos = mHostPlayer.GetPos();
			mLastCnt = deltime;
			if (mMoveStamp.coolTime > deltime)
			{
				mMoveStamp.coolTime -= deltime;
			}
			else
			{
				mMoveStamp.coolTime = 0u;
			}
		}
	}

	public bool MeetSlope(Vector3 moveDirH, ref float maxSpeedV)
	{
		Vector3 tPNormal = mHostPlayer.MoveCD.TPNormal;
		UEMathUtil.ClampFloor(ref tPNormal.y, 0.01f);
		tPNormal.Normalize();
		float num = UEMathUtil.MagnitudeH(tPNormal);
		float num2 = num / tPNormal.y;
		float val = mHostPlayer.GetMoveSpeed() * num2 * 0.96f;
		UEMathUtil.ClampFloor(ref val, mHostPlayer.GetMoveSpeed() * 1.732f);
		maxSpeedV = Mathf.Min(val, 19.5f);
		tPNormal.y = 0f;
		tPNormal.Normalize();
		if (Vector3.Dot(moveDirH, tPNormal) <= -0.85f)
		{
			return true;
		}
		return false;
	}

	public bool TestVShapeTerrain()
	{
		return false;
	}

	public void TestUnderfootTerrain()
	{
	}

	public Vector3 GroundMove(Vector3 dirH, float speedH, uint time, float speedV = 0f)
	{
		Vector3 vector = dirH;
		if (Mathf.Abs(vector.y) > 2E-05f)
		{
			vector.y = 0f;
			vector.Normalize();
		}
		if (speedH < 0f)
		{
			vector = -dirH;
			speedH = 0f - speedH;
		}
		HostMoveCD moveCD = mHostPlayer.MoveCD;
		moveCD.Center = mHostPlayer.PlayerAABB.Center;
		moveCD.VelDirH = dirH;
		moveCD.Speed = speedH;
		moveCD.TimeSec = (float)time * 0.001f;
		moveCD.ClipVel.y += speedV;
		UECollision.HostGroundMove(moveCD);
		if (moveCD.OnSurface && moveCD.TPNormal.sqrMagnitude > 2E-05f)
		{
			mHostPlayer.GroundNormal = moveCD.TPNormal;
		}
		else
		{
			mHostPlayer.GroundNormal = Vector3.up;
		}
		Vector3 result = moveCD.Center - moveCD.Extents.y * Vector3.up;
		mMoveTime += time;
		MoveBlocked = moveCD.Blocked;
		mMeetWallBrushTrace.Init(mHostPlayer.PlayerAABB.Center + Vector3.up * 0.5f, dirH, mHostPlayer.PlayerAABB.Extents, 4u);
		if (UECollision.AABBCollideWithBrush(mMeetWallBrushTrace) && (mMeetWallBrushTrace.HitFlags & 0x10) != 0 && mMeetWallBrushTrace.ClipPlane != null)
		{
			Vector3 porjectPos = mMeetWallBrushTrace.ClipPlane.GetPorjectPos(mHostPlayer.PlayerAABB.Center);
			mHostPlayer.PlayMeetWallEffect(true, porjectPos, mMeetWallBrushTrace.ClipPlane.Normal);
		}
		else
		{
			mHostPlayer.PlayMeetWallEffect(false, Vector3.zero, Vector3.up);
		}
		return result;
	}

	public bool FlashMoveToPos(Vector3 dstPos, float touchDist, ref Vector3 newPos)
	{
		return false;
	}

	public bool FlashMoveOnDir(Vector3 dir, float dist, ref Vector3 newPos)
	{
		return false;
	}

	public void UpdateMoveStamp(Vector3 pos, Vector3 pushdir, bool manual, bool stop, bool pathmove = false, SPECIAL_MOVE spmove = SPECIAL_MOVE.SPECIAL_PM_NONE)
	{
		bool flag = false;
		bool flag2 = false;
		UEHostPlayer.UEMoveInfo moveInfo = mHostPlayer.MoveInfo;
		if (moveInfo.TrigJump || stop)
		{
			flag = true;
		}
		else if (mMoveStamp.jumpCnt > 0 && moveInfo.JumpCnt == 0)
		{
			flag2 = true;
			flag = true;
		}
		if (!flag && mMoveStamp.coolTime != 0)
		{
			return;
		}
		if (!flag && mMoveTime >= mMoveCmdInter)
		{
			flag = true;
			mMoveCmdInter *= 2u;
			UEMathUtil.ClampRoof(ref mMoveCmdInter, 500u);
		}
		if (flag)
		{
			mMoveTime = (uint)Mathf.Max(5f, mMoveTime);
			mMoveStamp.pos = pos;
			mMoveStamp.faceDir = mHostPlayer.GetDir();
			mMoveStamp.pushDir = pushdir;
			mMoveStamp.jumpCnt = moveInfo.JumpCnt;
			mMoveStamp.speed = UEMathUtil.MagnitudeH(LastSevPos - mMoveStamp.pos) / ((float)mMoveTime * 0.001f);
			ushort num = (ushort)(moveInfo.TrigJump ? 1 : 0);
			num = (ushort)(num | (flag2 ? 4 : 0));
			num = (ushort)(num | ((mMoveStamp.jumpCnt > 0) ? 2 : 0));
			num = (ushort)(num | (stop ? 32 : 0));
			num = (ushort)(num | (pathmove ? 128 : 0));
			num = (ushort)(num | (manual ? 1024 : 0));
			if (!stop && !StartMove)
			{
				num |= 0x10;
				StartMove = true;
			}
			if (pathmove)
			{
				UENetDef.MOVE_FLAG.SetSpecialMove(ref num, spmove);
			}
			UEC2SCmd.CmdPlayerMove(mMoveStamp.pos, mMoveStamp.faceDir, mMoveTime, mMoveStamp.speed, num);
			LastSevPos = mMoveStamp.pos;
			mMoveStamp.coolTime = 0u;
			mMoveTime = 0u;
		}
		if (stop)
		{
			ResetMove();
		}
	}

	public void OnHostTransport(Vector3 pos, Vector3 dir)
	{
		LastPos = pos;
		LastSevPos = pos;
		mMoveTime = 0u;
		mMoveStamp.Reset();
	}

	public void ResetMove()
	{
		StartMove = false;
		mMoveCmdInter = 100u;
		mMoveTime = 0u;
		mBlockMove = Vector3.zero;
	}

	public void AddMoveTime(uint deltime)
	{
		mMoveTime += deltime;
	}
}
