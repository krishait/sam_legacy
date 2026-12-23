using System.Collections.Generic;
using UEEngine;
using UnityEngine;

public class UECollision
{
	public const float TRACE_STEP_HEIGHT = 3f;

	public const float MOVE_STEP_HEIGHT = 0.5f;

	public const float STAY_SLOP_MIN_Y = 0.707f;

	public const float AIR_MAX_SPEED = 4f;

	public const float CLIMB_SPEED_RATIO = 0.2f;

	public static readonly float DTP_LIMIT = Mathf.Cos(UEMathUtil.DegreeToRadian(105f));

	public const float DIST_EPSILON = 0.0001f;

	public const float SQR_DIST_EPSILON = 1E-08f;

	public const float VELOCITY_EPSILON = 0.0001f;

	public const float NORMAL_EPSILON = 0.01f;

	public const float FRACTION_EPSILON = 0.001f;

	public const int MAX_TRY_MOVE = 2;

	public const float CAMERA_SIZE = 0.2f;

	public static bool MoveLog = false;

	private static UERayTrace mRayTraceInfo = new UERayTrace();

	private static EnvTraceInfo mEnvTraceInfo = new EnvTraceInfo();

	private static GroundTraceInfo mGndTraceInfo = new GroundTraceInfo();

	private static BrushTraceInfo mBrushTraceInfo = new BrushTraceInfo();

	private static MoveTraceInfo mMoveTraceInfo = new MoveTraceInfo();

	private static Vector3[] mFaceVertLst = null;

	private static List<int> mFaceIdxLst = new List<int>();

	private static Vector3[] mFaceVert = new Vector3[3];

	private static Vector3 mCamExt = new Vector3(0.2f, 0.2f, 0.2f);

	private static Vector3[] planenormals;

	private static bool RetrieveSupportPlane(GroundTraceInfo gtrc)
	{
		mEnvTraceInfo.Extent = gtrc.Extent;
		mEnvTraceInfo.Start = gtrc.Start;
		mEnvTraceInfo.Delta.Set(0f, 0f - gtrc.DeltaY, 0f);
		mEnvTraceInfo.TerStart = gtrc.Start;
		mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
		mEnvTraceInfo.CheckFlag = 4u;
		bool flag = CollideWithEnv(mEnvTraceInfo);
		if (MoveLog)
		{
			UELogMan.LogMsg("RetrieveSupportPlane  collide: " + flag + " start:" + mEnvTraceInfo.Start.ToString("G") + " Delta:" + mEnvTraceInfo.Delta.ToString("G") + " Fraction:" + mEnvTraceInfo.Fraction.ToString("G"));
		}
		if (mEnvTraceInfo.StartSolid)
		{
			return false;
		}
		gtrc.Support = false;
		if (flag)
		{
			gtrc.Support = true;
			gtrc.End = mEnvTraceInfo.Start + mEnvTraceInfo.Delta * mEnvTraceInfo.Fraction;
			gtrc.HitNormal = mEnvTraceInfo.HitNormal;
		}
		return true;
	}

	private static void Accelerate(Vector3 wishdir, float wishspeed, float accel, float t, ref Vector3 vel)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		num3 = Vector3.Dot(vel, wishdir);
		num = wishspeed - num3;
		if (num <= 0f)
		{
			vel = wishdir * wishspeed;
			return;
		}
		num2 = accel * t * wishspeed;
		if (num2 > num)
		{
			num2 = num;
		}
		vel = wishdir * (num3 + num2);
	}

	private static void AirAccelerate(Vector3 wishdir, float wishspeed, float accel, float t, ref Vector3 vel)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		num4 = wishspeed;
		if (num4 > 4f)
		{
			num4 = 4f;
		}
		num3 = Vector3.Dot(vel, wishdir);
		num = num4 - num3;
		if (!(num <= 0f))
		{
			num2 = accel * wishspeed * t;
			if (num2 > num)
			{
				num2 = num;
			}
			vel.x = wishdir.x * (num3 + num2);
			vel.z = wishdir.z * (num3 + num2);
		}
	}

	private static void ClipVelocity(Vector3 velin, Vector3 normal, float bounce, float wishspeedh, ref Vector3 velout)
	{
		float num = 0.001f;
		float num2 = 0f;
		UEMathUtil.Clamp(ref bounce, 1f, 1.5f);
		Vector3 vec = velin;
		float num3 = UEMathUtil.Normalize(ref vec);
		float num4 = Vector3.Dot(vec, normal);
		if (num4 > -1E-05f && num4 < num)
		{
			velout = velin;
			return;
		}
		velout = velin - normal * num4 * num3;
		num2 = Mathf.Abs(num4) * (bounce - 1f) * num3;
		UEMathUtil.ClampFloor(ref num2, num);
		velout += num2 * normal;
	}

	private static void TrySlideMove(MoveTraceInfo mv)
	{
		if (planenormals == null)
		{
			planenormals = new Vector3[3];
		}
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector3 velout = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		Vector3 zero4 = Vector3.zero;
		float num = 0f;
		float num2 = 0f;
		int num3 = 0;
		mEnvTraceInfo.Extent = mv.Extent;
		zero = mv.Velocity;
		zero2 = mv.Velocity;
		zero3 = mv.Start;
		num = mv.TimeSec;
		if (MoveLog)
		{
			Vector3 vector = zero;
			vector.Normalize();
			UELogMan.LogMsg("TrySlideMove  OriVel:" + zero.ToString("G") + " OriVelDir:" + vector.ToString("G"));
		}
		for (int i = 0; i < 2; i++)
		{
			mv.End = mv.Start;
			zero4 = mv.Velocity * num;
			if (MoveLog)
			{
				UELogMan.LogMsg("Try " + i + " start:" + mv.Start.ToString("G") + " delta:" + zero4.ToString("G"));
			}
			if (zero4.sqrMagnitude < 1E-08f)
			{
				if (MoveLog)
				{
					UELogMan.LogMsg("Try " + i + " small delta break");
				}
				break;
			}
			mEnvTraceInfo.Start = mv.Start;
			mEnvTraceInfo.Delta = zero4;
			mEnvTraceInfo.TerStart = mv.Start;
			mEnvTraceInfo.TerStart.y -= mv.Extent.y;
			mEnvTraceInfo.CheckFlag = 4u;
			bool flag = CollideWithEnv(mEnvTraceInfo);
			if (mEnvTraceInfo.StartSolid)
			{
				mv.End = zero3;
				mv.Velocity = Vector3.zero;
				if (MoveLog)
				{
					UELogMan.LogMsg("Try " + i + " start solid return");
				}
				return;
			}
			num2 += mEnvTraceInfo.Fraction;
			num -= num * mEnvTraceInfo.Fraction;
			mv.Start += mEnvTraceInfo.Delta * mEnvTraceInfo.Fraction;
			mv.End = mv.Start;
			if (MoveLog)
			{
				Vector3 vector2 = mEnvTraceInfo.Delta * mEnvTraceInfo.Fraction;
				Vector3 vec = vector2;
				float num4 = UEMathUtil.Normalize(ref vec);
				UELogMan.LogMsg("Try " + i + " result end:" + mv.End.ToString("G") + " fraction:" + mEnvTraceInfo.Fraction.ToString("G") + " deldis:" + num4.ToString("G") + " delpos:" + vector2.ToString("G") + " deldir:" + vec.ToString("G"));
			}
			if (mEnvTraceInfo.Fraction > 0.001f)
			{
				velout = mv.Velocity;
				num3 = 0;
			}
			if (mEnvTraceInfo.Fraction > 0.999f)
			{
				break;
			}
			planenormals[num3] = mEnvTraceInfo.HitNormal;
			num3++;
			if (num3 == 1 && mv.TPNormal.y < mv.Slope)
			{
				if (MoveLog)
				{
					UELogMan.LogMsg("Try " + i + " into 1plane branch");
				}
				if (planenormals[0].y > mv.Slope)
				{
					ClipVelocity(zero2, planenormals[0], 1f, mv.WishSpd, ref velout);
				}
				else
				{
					Vector3 velin = zero2;
					velin.x *= 0.2f;
					velin.z *= 0.2f;
					ClipVelocity(velin, planenormals[0], 1f, mv.WishSpd, ref velout);
				}
				mv.Velocity = velout;
				zero2 = velout;
				continue;
			}
			int num5 = 0;
			for (num5 = 0; num5 < num3; num5++)
			{
				ClipVelocity(zero2, planenormals[num5], 1f, mv.WishSpd, ref mv.Velocity);
				int num6 = 0;
				for (num6 = 0; num6 < num3 && (num6 == num5 || !(Vector3.Dot(planenormals[num6], mv.Velocity) < 0f)); num6++)
				{
				}
				if (num6 == num3)
				{
					break;
				}
			}
			if (MoveLog)
			{
				UELogMan.LogMsg("Try " + i + " into other branch curvel:" + zero2.ToString("G") + " newvel:" + mv.Velocity.ToString("G"));
			}
			if (num5 != num3)
			{
				zero2 = mv.Velocity;
			}
			else
			{
				if (num3 != 2)
				{
					mv.Velocity = Vector3.zero;
					if (MoveLog)
					{
						UELogMan.LogMsg("Try " + i + " break try at numplanes!=2");
					}
					break;
				}
				Vector3 vector3 = Vector3.Cross(planenormals[0], planenormals[1]);
				float num7 = Vector3.Dot(vector3, mv.Velocity);
				mv.Velocity = vector3 * num7;
				if (MoveLog)
				{
					UELogMan.LogMsg("Try " + i + " when numplanes==2 newvel:" + mv.Velocity.ToString("G"));
				}
			}
			Vector3 velocity = mv.Velocity;
			velocity.Normalize();
			Vector3 rhs = zero;
			rhs.Normalize();
			float num8 = Vector3.Dot(velocity, rhs);
			if (num8 <= DTP_LIMIT)
			{
				mv.Velocity = Vector3.zero;
				if (MoveLog)
				{
					UELogMan.LogMsg("Try " + i + " break at dtp<limit");
				}
				break;
			}
		}
		if (num2 <= 0.001f)
		{
			mv.Velocity = Vector3.zero;
			if (MoveLog)
			{
				UELogMan.LogMsg("clear vel when all fraction==0");
			}
		}
	}

	private static void StepUpMove(MoveTraceInfo mv)
	{
		Vector3 start = mv.Start;
		mEnvTraceInfo.Extent = mv.Extent;
		mEnvTraceInfo.Start = mv.Start;
		mEnvTraceInfo.TerStart = mEnvTraceInfo.Start;
		mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
		mEnvTraceInfo.Delta = Vector3.up * mv.StepHeight;
		mEnvTraceInfo.CheckFlag = 4u;
		CollideWithEnv(mEnvTraceInfo);
		if (mEnvTraceInfo.StartSolid)
		{
			mv.End = start;
			if (MoveLog)
			{
				UELogMan.LogMsg("StepUpMove up start solid");
			}
			return;
		}
		Vector3 vector = mEnvTraceInfo.Delta * mEnvTraceInfo.Fraction;
		Vector3 vector2 = (mv.Start += vector);
		TrySlideMove(mv);
		if (MoveLog)
		{
			UELogMan.LogMsg("StepUpMove after forward move: End:" + mv.End.ToString("G") + " Dist:" + (mv.End - vector2).magnitude.ToString("G") + " Vel:" + mv.Velocity.ToString("G"));
		}
		mEnvTraceInfo.Start = mv.End;
		mEnvTraceInfo.Delta = -1f * vector;
		mEnvTraceInfo.TerStart = mEnvTraceInfo.Start;
		mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
		mEnvTraceInfo.CheckFlag = 4u;
		bool flag = CollideWithEnv(mEnvTraceInfo);
		if (mEnvTraceInfo.StartSolid)
		{
			mv.End = start;
			UELogMan.LogMsg("trace down move: StartSolid  origin:" + start.ToString("G") + " Start:" + mEnvTraceInfo.Start.ToString("G"));
			if (MoveLog)
			{
				UELogMan.LogMsg("StepUpMove down start solid");
			}
			return;
		}
		mv.End += mEnvTraceInfo.Delta * mEnvTraceInfo.Fraction;
		if (flag && mEnvTraceInfo.HitNormal.y < mv.Slope)
		{
			mv.End = start;
			if (MoveLog)
			{
				UELogMan.LogMsg("StepUpMove dest pos cannot stay, back to origin");
			}
		}
	}

	private static void WalkMove(MoveTraceInfo mv)
	{
		Vector3 wishDir = mv.WishDir;
		wishDir.y = 0f;
		float wishSpd = mv.WishSpd;
		mv.Velocity.y = 0f;
		Accelerate(wishDir, wishSpd, mv.Accel, mv.TimeSec, ref mv.Velocity);
		mv.Velocity.y = 0f;
		mv.AbsVelocity = mv.Velocity;
		if (mv.Velocity.sqrMagnitude < 0.0001f)
		{
			mv.Velocity = Vector3.zero;
			mv.End = mv.Start;
			if (MoveLog)
			{
				UELogMan.LogMsg("WalkMove too small vel");
			}
		}
		else
		{
			StepUpMove(mv);
		}
	}

	private static void JumpFallMove(MoveTraceInfo mv)
	{
		Vector3 wishDir = mv.WishDir;
		float wishSpd = mv.WishSpd;
		AirAccelerate(wishDir, wishSpd, mv.Accel, mv.TimeSec, ref mv.Velocity);
		mv.AbsVelocity = mv.Velocity;
		TrySlideMove(mv);
	}

	private static bool CheckLowSteepSlope(MoveTraceInfo mv, Vector3 start, Vector3 slopnormal)
	{
		mEnvTraceInfo.Extent = mv.Extent;
		mv.Start = (mEnvTraceInfo.Start = start);
		mEnvTraceInfo.Delta = Vector3.up * mv.StepHeight;
		mEnvTraceInfo.TerStart = mEnvTraceInfo.Start;
		mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
		mEnvTraceInfo.CheckFlag = 4u;
		if (!CollideWithEnv(mEnvTraceInfo))
		{
			mv.Start += mEnvTraceInfo.Delta;
		}
		else
		{
			mv.Start += mEnvTraceInfo.Delta * mEnvTraceInfo.Fraction;
		}
		slopnormal.y = 0f;
		slopnormal = -slopnormal;
		slopnormal.Normalize();
		slopnormal *= mv.StepHeight + 0.1f;
		mEnvTraceInfo.Start = mv.Start;
		mEnvTraceInfo.Delta = slopnormal;
		mEnvTraceInfo.TerStart = mv.Start;
		mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
		mEnvTraceInfo.CheckFlag = 4u;
		if (!CollideWithEnv(mEnvTraceInfo))
		{
			mv.AbsVelocity.y = 0f;
			mv.AbsVelocity.Normalize();
			mv.AbsVelocity *= mv.StepHeight + 0.1f;
			mEnvTraceInfo.Start = mv.Start;
			mEnvTraceInfo.Delta = mv.AbsVelocity;
			mEnvTraceInfo.TerStart = mv.Start;
			mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
			mEnvTraceInfo.CheckFlag = 4u;
			if (!CollideWithEnv(mEnvTraceInfo))
			{
				mv.Start += mEnvTraceInfo.Delta;
				mEnvTraceInfo.Start = mv.Start;
				mEnvTraceInfo.Delta = Vector3.down * mv.StepHeight;
				mEnvTraceInfo.TerStart = mv.Start;
				mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
				mEnvTraceInfo.CheckFlag = 4u;
				if (!CollideWithEnv(mEnvTraceInfo))
				{
					return true;
				}
				return !(mEnvTraceInfo.HitNormal.y < mv.Slope) || !(mv.AbsVelocity.x * mEnvTraceInfo.HitNormal.x + mv.AbsVelocity.z * mEnvTraceInfo.HitNormal.z < 0f);
			}
			return !(mEnvTraceInfo.HitNormal.y < mv.Slope);
		}
		if (mEnvTraceInfo.HitNormal.y < mv.Slope)
		{
			return false;
		}
		mv.AbsVelocity.y = 0f;
		mv.AbsVelocity.Normalize();
		mv.AbsVelocity *= mv.StepHeight + 0.1f;
		mEnvTraceInfo.Start = mv.Start;
		mEnvTraceInfo.Delta = mv.AbsVelocity;
		mEnvTraceInfo.TerStart = mv.Start;
		mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
		mEnvTraceInfo.CheckFlag = 4u;
		if (!CollideWithEnv(mEnvTraceInfo))
		{
			mv.Start += mEnvTraceInfo.Delta;
			mEnvTraceInfo.Start = mv.Start;
			mEnvTraceInfo.Delta = Vector3.down * mv.StepHeight;
			mEnvTraceInfo.TerStart = mv.Start;
			mEnvTraceInfo.TerStart.y -= mEnvTraceInfo.Extent.y;
			mEnvTraceInfo.CheckFlag = 4u;
			if (!CollideWithEnv(mEnvTraceInfo))
			{
				return true;
			}
			return !(mEnvTraceInfo.HitNormal.y < mv.Slope) || !(mv.AbsVelocity.x * mEnvTraceInfo.HitNormal.x + mv.AbsVelocity.z * mEnvTraceInfo.HitNormal.z < 0f);
		}
		return !(mEnvTraceInfo.HitNormal.y < mv.Slope);
	}

	public static void FullGroundMove(MoveTraceInfo mv)
	{
		string text = null;
		if (MoveLog)
		{
			text = string.Format("mv.Start = new Vector3({0}f, {1}f, {2}f);\nmv.WishDir = new Vector3({3}f, {4}f, {5}f);\nmv.TimeSec = {6}f;\nmv.Velocity = new Vector3({7}f, {8}f, {9}f);\nmv.TPNormal = new Vector3({10}f, {11}f, {12}f);\n", mv.Start.x.ToString("G"), mv.Start.y.ToString("G"), mv.Start.z.ToString("G"), mv.WishDir.x.ToString("G"), mv.WishDir.y.ToString("G"), mv.WishDir.z.ToString("G"), mv.TimeSec.ToString("G"), mv.Velocity.x.ToString("G"), mv.Velocity.y.ToString("G"), mv.Velocity.z.ToString("G"), mv.TPNormal.x.ToString("G"), mv.TPNormal.y.ToString("G"), mv.TPNormal.z.ToString("G"));
			UELogMan.LogMsg(text);
		}
		Vector3 start = mv.Start;
		Vector3 velocity = mv.Velocity;
		if (mv.TPNormal.y > mv.Slope)
		{
			mv.Velocity.y = 0f;
		}
		else
		{
			mv.Velocity.y -= mv.Gravity * mv.TimeSec * 0.5f;
		}
		UEMathUtil.ClampFloor(ref mv.Velocity.y, mv.MaxFallSpd);
		if (MoveLog)
		{
			UELogMan.LogMsg("FullGroundMove:  start: " + mv.Start.ToString("G") + " orivel: " + velocity.ToString("G") + " usevel: " + mv.Velocity.ToString("G"));
		}
		if (mv.TPNormal.y > mv.Slope)
		{
			if (MoveLog)
			{
				UELogMan.LogMsg("Do WalkMove --------------------------------------------");
			}
			WalkMove(mv);
		}
		else
		{
			if (MoveLog)
			{
				UELogMan.LogMsg("Do JumpFallMove --------------------------------------------");
			}
			JumpFallMove(mv);
		}
		if (velocity.y > 1f)
		{
			mv.TPNormal = Vector3.zero;
		}
		else
		{
			mGndTraceInfo.Start = mv.End;
			mGndTraceInfo.Extent = mv.Extent;
			mGndTraceInfo.DeltaY = 0.08f;
			if (!RetrieveSupportPlane(mGndTraceInfo))
			{
				mv.End = start;
				mv.Velocity = velocity;
				if (mv.TPNormal.y < mv.Slope)
				{
					mv.TPNormal = Vector3.up;
				}
				if (MoveLog)
				{
					UELogMan.LogMsg("RetrieveSupportPlane Fail");
				}
				return;
			}
			if (mGndTraceInfo.Support)
			{
				mv.End = mGndTraceInfo.End;
				mv.TPNormal = mGndTraceInfo.HitNormal;
				if (MoveLog)
				{
					UELogMan.LogMsg("RetrieveSupportPlane Can Support");
				}
			}
			else
			{
				mv.TPNormal = Vector3.zero;
				if (MoveLog)
				{
					UELogMan.LogMsg("RetrieveSupportPlane Cannot Support");
				}
			}
		}
		if (mv.TPNormal.y > mv.Slope)
		{
			mv.Velocity.y = 0f;
		}
		else
		{
			mv.Velocity.y -= mv.Gravity * mv.TimeSec * 0.5f;
		}
		if (MoveLog)
		{
			text = string.Format("mv.End = {0}", mv.End.ToString("G"));
			UELogMan.LogMsg(text);
		}
	}

	public static void HostGroundMove(HostMoveCD move)
	{
		mMoveTraceInfo.Start = move.Center;
		mMoveTraceInfo.Extent = move.Extents;
		mMoveTraceInfo.TPNormal = move.TPNormal;
		mMoveTraceInfo.Slope = move.SlopeThresh;
		mMoveTraceInfo.TimeSec = move.TimeSec;
		mMoveTraceInfo.WishDir = move.VelDirH;
		mMoveTraceInfo.WishSpd = move.Speed;
		mMoveTraceInfo.Accel = 10f;
		mMoveTraceInfo.Velocity = move.ClipVel;
		mMoveTraceInfo.MaxFallSpd = -50f;
		mMoveTraceInfo.Gravity = move.Gravity;
		mMoveTraceInfo.StepHeight = move.StepHeight;
		FullGroundMove(mMoveTraceInfo);
		move.ClipVel = mMoveTraceInfo.Velocity;
		move.MoveDist = UEMathUtil.Magnitude(mMoveTraceInfo.End - move.Center);
		move.Blocked = move.MoveDist < 0.0001f;
		move.Center = mMoveTraceInfo.End;
		move.TPNormal = mMoveTraceInfo.TPNormal;
		move.ActualVel = mMoveTraceInfo.AbsVelocity;
		move.CanStay = move.TPNormal.y >= move.SlopeThresh;
		move.OnSurface = move.TPNormal.sqrMagnitude > 0.0001f;
		if (move.Blocked)
		{
			move.ClipVel = Vector3.zero;
		}
	}

	public static float VertRayTraceEnvHeight(Vector3 start)
	{
		start.y += 3f;
		Vector3 hitPos;
		Vector3 hitNormal;
		if (VertRayTrace(start, 1000f, out hitPos, out hitNormal))
		{
			return hitPos.y;
		}
		return start.y - 3f;
	}

	public static void ObjectGroundMove(ObjectMoveCD move)
	{
		float num = move.TimeSec * move.Velocity;
		Vector3 vector = num * move.Dir;
		Vector3 pos = move.Pos;
		pos.y += 0.5f;
		move.Pos = vector + pos;
		move.Normal = Vector3.up;
		if (move.TraceGnd)
		{
			Vector3 pos2 = move.Pos;
			pos2.y += 3f;
			Vector3 hitPos;
			Vector3 hitNormal;
			if (VertRayTrace(pos2, 1000f, out hitPos, out hitNormal))
			{
				move.Pos = hitPos;
				move.Pos.y += 0.5f;
				move.Normal = hitNormal;
			}
		}
		move.Pos.y -= 0.5f;
	}

	public static bool RayTrace(Vector3 start, Vector3 dir, float dist, out UETraceRt traceRt, uint trace = 0u)
	{
		traceRt = mRayTraceInfo.traceRt;
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null)
		{
			return false;
		}
		mRayTraceInfo.ray.origin = start;
		mRayTraceInfo.ray.direction = dir;
		mRayTraceInfo.traceDist = dist;
		mRayTraceInfo.traceRt.Reset();
		if (curWorld.RayTrace(mRayTraceInfo, trace))
		{
			return true;
		}
		return false;
	}

	public static bool RayTraceTerrain(Vector3 start, Vector3 dir, float dist, out UETraceRt traceRt)
	{
		traceRt = mRayTraceInfo.traceRt;
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null)
		{
			return false;
		}
		mRayTraceInfo.ray.origin = start;
		mRayTraceInfo.ray.direction = dir;
		mRayTraceInfo.traceDist = dist;
		mRayTraceInfo.traceRt.Reset();
		if (curWorld.RayTrace(mRayTraceInfo, 2u))
		{
			return true;
		}
		return false;
	}

	public static bool RayTrace(Vector3 start, Vector3 dir, float dist, out Vector3 hitPos, out Vector3 hitNormal)
	{
		UETraceRt traceRt;
		bool result = RayTrace(start, dir, dist, out traceRt);
		hitPos = traceRt.hitPos;
		hitNormal = traceRt.hitNormal;
		return result;
	}

	public static bool RayTraceEnv(Vector3 start, Vector3 dir, float dist, out Vector3 hitPos, out Vector3 hitNormal, out float hitDist)
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		hitPos = Vector3.zero;
		hitNormal = Vector3.up;
		hitDist = 0f;
		if (curWorld == null)
		{
			return false;
		}
		mRayTraceInfo.ray.origin = start;
		mRayTraceInfo.ray.direction = dir;
		mRayTraceInfo.traceDist = dist;
		mRayTraceInfo.traceRt.Reset();
		if (curWorld.RayTrace(mRayTraceInfo, 1u))
		{
			hitPos = mRayTraceInfo.traceRt.hitPos;
			hitNormal = mRayTraceInfo.traceRt.hitNormal;
			hitDist = mRayTraceInfo.traceRt.hitDist;
			return true;
		}
		return false;
	}

	public static bool VertRayTrace(Vector3 start, float dist, out Vector3 hitPos, out Vector3 hitNormal)
	{
		hitPos = Vector3.zero;
		hitNormal = Vector3.up;
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld == null)
		{
			return false;
		}
		mRayTraceInfo.ray.origin = start;
		mRayTraceInfo.ray.direction = Vector3.down;
		mRayTraceInfo.traceDist = dist;
		mRayTraceInfo.traceRt.Reset();
		if (curWorld.RayTrace(mRayTraceInfo, 1u))
		{
			hitPos = mRayTraceInfo.traceRt.hitPos;
			hitNormal = mRayTraceInfo.traceRt.hitNormal;
			return true;
		}
		return false;
	}

	public static bool CollideWithHMap(Vector3 start, Vector3 delta, out float fraction, out Vector3 hitnormal, out bool startsolid)
	{
		UEWorld curWorld = UEGlobal.GetCurWorld();
		UECollideHMap uECollideHMap = ((curWorld == null) ? null : curWorld.GetCollideHMap());
		if (uECollideHMap == null || !uECollideHMap.IsLoaded())
		{
			startsolid = false;
			fraction = 0f;
			hitnormal = Vector3.zero;
			return false;
		}
		startsolid = false;
		float posHeight = uECollideHMap.GetPosHeight(start, out hitnormal);
		if (posHeight > start.y + 0.0001f)
		{
			startsolid = true;
			fraction = 0f;
			return true;
		}
		float gridSizeInv = uECollideHMap.GridSizeInv;
		int numTotalGridCol = uECollideHMap.NumTotalGridCol;
		int numTotalGridRow = uECollideHMap.NumTotalGridRow;
		float num = ((!(delta.x > 0f)) ? (0f - delta.x) : delta.x);
		int num2 = Mathf.CeilToInt(num * gridSizeInv) + 1;
		if (num2 > numTotalGridCol)
		{
			num2 = numTotalGridCol;
		}
		num2 = Mathf.Max(3, num2);
		num = ((!(delta.z > 0f)) ? (0f - delta.z) : delta.z);
		int num3 = Mathf.CeilToInt(num * gridSizeInv) + 1;
		if (num3 > numTotalGridRow)
		{
			num3 = numTotalGridRow;
		}
		num3 = Mathf.Max(3, num3);
		int num4 = num2 * num3 * 2;
		if (mFaceVertLst == null)
		{
			mFaceVertLst = new Vector3[numTotalGridCol * numTotalGridRow];
		}
		if (!uECollideHMap.GetFacesOfArea(start + delta * 0.5f, num2, num3, ref mFaceVertLst, ref mFaceIdxLst))
		{
			startsolid = false;
			fraction = 0f;
			hitnormal = Vector3.zero;
			return false;
		}
		fraction = 100f;
		float fraction2 = fraction;
		for (int i = 0; i < num4; i++)
		{
			mFaceVert[0] = mFaceVertLst[mFaceIdxLst[i * 3]];
			mFaceVert[1] = mFaceVertLst[mFaceIdxLst[i * 3 + 1]];
			mFaceVert[2] = mFaceVertLst[mFaceIdxLst[i * 3 + 2]];
			Vector3 point = Vector3.zero;
			if (UECollisionUtil.RayToTriangle(start, delta, mFaceVert[0], mFaceVert[1], mFaceVert[2], out point, true, out fraction2) && fraction2 <= 1f && fraction2 < fraction)
			{
				Vector3 lhs = mFaceVert[1] - mFaceVert[0];
				Vector3 rhs = mFaceVert[2] - mFaceVert[0];
				hitnormal = Vector3.Cross(lhs, rhs);
				hitnormal.Normalize();
				Vector3 normalized = delta.normalized;
				if (!(Vector3.Dot(hitnormal, normalized) > 0.01f))
				{
					fraction = Mathf.Max(0f, fraction2);
				}
			}
		}
		return fraction <= 1f;
	}

	public static bool CollideWithEnv(EnvTraceInfo info)
	{
		bool result = false;
		info.Fraction = 100f;
		info.StartSolid = false;
		info.ClsFlag = 0u;
		info.HitEnv = 0u;
		bool startsolid = false;
		float fraction;
		Vector3 hitnormal;
		if (CollideWithHMap(info.TerStart, info.Delta, out fraction, out hitnormal, out startsolid) && fraction < info.Fraction)
		{
			result = true;
			info.Fraction = fraction;
			info.HitNormal = hitnormal;
			info.StartSolid = startsolid;
			info.HitEnv = 1u;
		}
		mBrushTraceInfo.Init(info.Start, info.Delta, info.Extent, info.CheckFlag);
		if (AABBCollideWithBrush(mBrushTraceInfo) && mBrushTraceInfo.Fraction < info.Fraction)
		{
			result = true;
			info.Fraction = mBrushTraceInfo.Fraction;
			info.StartSolid = mBrushTraceInfo.StartSolid;
			info.HitEnv = 2u;
			info.ClsFlag = mBrushTraceInfo.HitFlags;
			if (!info.StartSolid)
			{
				info.HitNormal = mBrushTraceInfo.ClipPlane.Normal;
			}
		}
		UEMathUtil.Clamp(ref info.Fraction, 0f, 1f);
		return result;
	}

	public static bool AABBCollideWithBrush(BrushTraceInfo info)
	{
		if (info == null || UEEngineRoot.Scene == null)
		{
			return false;
		}
		bool result = false;
		UECollisioinMan collisioinMan = UEEngineRoot.Scene.CollisioinMan;
		if (collisioinMan != null && collisioinMan.BrushTrace(info))
		{
			result = true;
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		if (curWorld != null && curWorld.WorldLoaded && curWorld.BrushTrace(info))
		{
			result = true;
		}
		return result;
	}

	public static bool AABBTrace(Vector3 center, Vector3 ext, Vector3 delta, ref Vector3 end, ref float fraction)
	{
		mEnvTraceInfo.Start = center;
		mEnvTraceInfo.TerStart = center;
		mEnvTraceInfo.Extent = ext;
		mEnvTraceInfo.TerStart.y -= ext.y;
		mEnvTraceInfo.Delta = delta;
		mEnvTraceInfo.CheckFlag = 4u;
		bool result = CollideWithEnv(mEnvTraceInfo);
		if (mEnvTraceInfo.StartSolid)
		{
			result = true;
			mEnvTraceInfo.Fraction = 0f;
		}
		fraction = mEnvTraceInfo.Fraction;
		end = center + delta * fraction;
		return result;
	}

	public static bool AnimCameraTrace(Vector3 start, Vector3 delta, ref Vector3 end)
	{
		Vector3 vector = new Vector3(0f, -0.9f, 0f);
		Vector3 vector2 = start;
		vector2.y += 0.9f;
		mEnvTraceInfo.Start = vector2;
		mEnvTraceInfo.TerStart = vector2;
		mEnvTraceInfo.Extent = mCamExt;
		mEnvTraceInfo.TerStart.y -= mCamExt.y;
		mEnvTraceInfo.Delta = vector;
		mEnvTraceInfo.CheckFlag = 16u;
		bool flag = CollideWithEnv(mEnvTraceInfo);
		vector2 += vector * mEnvTraceInfo.Fraction;
		vector = start + delta - vector2;
		mEnvTraceInfo.Start = vector2;
		mEnvTraceInfo.TerStart = vector2;
		mEnvTraceInfo.Extent = mCamExt;
		mEnvTraceInfo.TerStart.y -= mCamExt.y;
		mEnvTraceInfo.Delta = vector;
		mEnvTraceInfo.CheckFlag = 16u;
		flag = CollideWithEnv(mEnvTraceInfo);
		end = vector2 + vector * mEnvTraceInfo.Fraction;
		return flag;
	}

	public static bool CameraTrace(Vector3 start, Vector3 delta, ref Vector3 end, ref float fraction)
	{
		mEnvTraceInfo.Start = start;
		mEnvTraceInfo.TerStart = start;
		mEnvTraceInfo.Extent = mCamExt;
		mEnvTraceInfo.TerStart.y -= mCamExt.y;
		mEnvTraceInfo.Delta = delta;
		mEnvTraceInfo.CheckFlag = 16u;
		bool flag = CollideWithEnv(mEnvTraceInfo);
		if (mEnvTraceInfo.StartSolid)
		{
			flag = true;
			mEnvTraceInfo.Fraction = 0f;
		}
		if (!flag || mEnvTraceInfo.HitEnv != 1)
		{
			fraction = mEnvTraceInfo.Fraction;
			end = start + delta * fraction;
			return flag;
		}
		Vector3 vec = delta;
		if (Vector3.Dot(mEnvTraceInfo.HitNormal, vec) < 0f)
		{
			fraction = mEnvTraceInfo.Fraction;
			float num = UEMathUtil.Normalize(ref vec);
			float val = Mathf.Abs(Vector3.Dot(mEnvTraceInfo.HitNormal, vec));
			UEMathUtil.ClampFloor(ref val, 0.1f);
			float num2 = 0.2f / val;
			fraction -= num2 / num;
			UEMathUtil.ClampFloor(ref fraction, 0f);
			end = start + delta * fraction;
		}
		UEWorld curWorld = UEGlobal.GetCurWorld();
		UECollideHMap uECollideHMap = ((curWorld == null) ? null : curWorld.GetCollideHMap());
		if (uECollideHMap != null && uECollideHMap.IsLoaded())
		{
			Vector3 normal;
			float posHeight = uECollideHMap.GetPosHeight(end, out normal);
			UEMathUtil.ClampFloor(ref end.y, posHeight + 0.2f);
		}
		return flag;
	}

	private static bool GetHMapInfo(Vector3 pos, ref Vector3 surface, ref Vector3 normal)
	{
		UECollideHMap uECollideHMap = ((UEGlobal.GetCurWorld() == null) ? null : UEGlobal.GetCurWorld().GetCollideHMap());
		if (uECollideHMap == null)
		{
			return false;
		}
		surface = pos;
		surface.y = uECollideHMap.GetPosHeight(pos, out normal);
		return true;
	}

	public static bool VertAABBTrace(Vector3 center, Vector3 ext, ref Vector3 hitpos, ref Vector3 normal)
	{
		Vector3 surface = Vector3.zero;
		Vector3 zero = Vector3.zero;
		GetHMapInfo(center, ref surface, ref normal);
		mGndTraceInfo.Start = center;
		mGndTraceInfo.Extent = ext;
		mGndTraceInfo.DeltaY = Mathf.Min(center.y - ext.y - surface.y + 0.5f, 1000f);
		if (!RetrieveSupportPlane(mGndTraceInfo) || !mGndTraceInfo.Support)
		{
			hitpos = surface;
			hitpos.y += ext.y + 0.0001f;
			normal = zero;
			return false;
		}
		hitpos = mGndTraceInfo.End;
		normal = mGndTraceInfo.HitNormal;
		return true;
	}
}
