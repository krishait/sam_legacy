using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UEScnDataRegion : UEScnData
	{
		public delegate bool RegionEventReqCheck(UEScnDataRegion region);

		private Vector3 mPosition;

		private float mRadius;

		private float mLength;

		private float mWidth;

		private float mHeight;

		private float mMaxHeight;

		private List<Vector2> mLstPoints;

		private int mMaxHoldPlayerNum;

		private uint mControllerID;

		private bool mInitValid;

		private Bounds mAABB;

		public REGION_SHAPE RegionShape { get; set; }

		public REGION_PKTYPE RegionPKType { get; set; }

		public Vector3 Position
		{
			get
			{
				return mPosition;
			}
			set
			{
				mPosition = value;
				BuildBound();
			}
		}

		public float Radius
		{
			get
			{
				return mRadius;
			}
			set
			{
				mRadius = value;
				BuildBound();
			}
		}

		public float Length
		{
			get
			{
				return mLength;
			}
			set
			{
				mLength = value;
				BuildBound();
			}
		}

		public float Width
		{
			get
			{
				return mWidth;
			}
			set
			{
				mWidth = value;
				BuildBound();
			}
		}

		public float MinHeight
		{
			get
			{
				return mHeight;
			}
			set
			{
				mHeight = value;
				BuildBound();
			}
		}

		public float MaxHeight
		{
			get
			{
				return mMaxHeight;
			}
			set
			{
				mMaxHeight = value;
				BuildBound();
			}
		}

		public List<Vector2> LstPoints
		{
			get
			{
				return mLstPoints;
			}
			set
			{
				mLstPoints = value;
				BuildBound();
			}
		}

		public int MaxHoldPlayerNum
		{
			get
			{
				return mMaxHoldPlayerNum;
			}
			set
			{
				mMaxHoldPlayerNum = value;
			}
		}

		public uint ControllerID
		{
			get
			{
				return mControllerID;
			}
			set
			{
				mControllerID = value;
			}
		}

		public bool InitValid
		{
			get
			{
				return mInitValid;
			}
			set
			{
				mInitValid = value;
			}
		}

		public UEScnRegionEventReq EventRequire { get; set; }

		public List<UEScnRegionEvent> LstEnterRegionEvent { get; set; }

		public List<UEScnRegionEvent> LstLeaveRegionEvent { get; set; }

		public List<UEScnRegionEvent> LstStayRegionEvent { get; set; }

		public UEScnDataRegion()
			: base(ScnDataType.SDT_REGION)
		{
			RegionShape = REGION_SHAPE.SHAPE_CIRCLE;
			Radius = 2f;
			EventRequire = new UEScnRegionEventReq();
			LstEnterRegionEvent = new List<UEScnRegionEvent>();
			LstLeaveRegionEvent = new List<UEScnRegionEvent>();
			LstStayRegionEvent = new List<UEScnRegionEvent>();
			mLstPoints = new List<Vector2>();
		}

		public void SetScaleValue(Vector3 scale)
		{
			mLength = scale.x;
			mWidth = scale.z;
			if (!Is2DRegion())
			{
				mMaxHeight = Position.y + scale.y / 2f;
				mHeight = Position.y - scale.y / 2f;
				BuildBound();
			}
		}

		public Bounds GetAABB()
		{
			return mAABB;
		}

		public bool Is2DRegion()
		{
			return UEMathUtil.FloatEqual(MinHeight, 0f) && UEMathUtil.FloatEqual(MaxHeight, 0f);
		}

		private void BuildBound()
		{
			mAABB.center = Vector3.zero;
			mAABB.extents = Vector3.zero;
			if (Is2DRegion())
			{
				return;
			}
			if (RegionShape == REGION_SHAPE.SHAPE_CIRCLE)
			{
				Vector3 min = new Vector3(Position.x - Radius, MinHeight, Position.z - Radius);
				Vector3 max = new Vector3(Position.x + Radius, MaxHeight, Position.z + Radius);
				mAABB.center = Position;
				mAABB.SetMinMax(min, max);
			}
			else if (RegionShape == REGION_SHAPE.SHAPE_RECT)
			{
				Vector3 min2 = new Vector3(Position.x - 0.5f * Length, MinHeight, Position.z - 0.5f * Width);
				Vector3 max2 = new Vector3(Position.x + 0.5f * Length, MaxHeight, Position.z + 0.5f * Width);
				mAABB.center = Position;
				mAABB.SetMinMax(min2, max2);
			}
			else if (RegionShape == REGION_SHAPE.SHAPE_POLYGON && LstPoints != null && LstPoints.Count > 0)
			{
				mAABB.center = new Vector3(LstPoints[0].x, 0.5f * (MinHeight + MaxHeight), LstPoints[0].y);
				for (int i = 0; i < LstPoints.Count; i++)
				{
					Vector3 point = new Vector3(LstPoints[i].x, MinHeight, LstPoints[i].y);
					Vector3 point2 = new Vector3(LstPoints[i].x, MaxHeight, LstPoints[i].y);
					mAABB.Encapsulate(point);
					mAABB.Encapsulate(point2);
				}
			}
		}

		public override void CloneData(UEScnData data)
		{
			base.CloneData(data);
			UEScnDataRegion uEScnDataRegion = data as UEScnDataRegion;
			if (uEScnDataRegion != null)
			{
				RegionShape = uEScnDataRegion.RegionShape;
				RegionPKType = uEScnDataRegion.RegionPKType;
				Position = uEScnDataRegion.Position;
				Radius = uEScnDataRegion.Radius;
				Length = uEScnDataRegion.Length;
				Width = uEScnDataRegion.Width;
				MinHeight = uEScnDataRegion.MinHeight;
				MaxHeight = uEScnDataRegion.MaxHeight;
				int count = uEScnDataRegion.LstPoints.Count;
				List<Vector2> list = new List<Vector2>();
				Vector2 item = default(Vector2);
				for (int i = 0; i < count; i++)
				{
					item.x = uEScnDataRegion.LstPoints[i].x;
					item.y = uEScnDataRegion.LstPoints[i].y;
					list.Add(item);
				}
				LstPoints = list;
				MaxHoldPlayerNum = uEScnDataRegion.MaxHoldPlayerNum;
				ControllerID = uEScnDataRegion.ControllerID;
				InitValid = uEScnDataRegion.InitValid;
				EventRequire.CloneData(uEScnDataRegion.EventRequire);
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			RegionShape = (REGION_SHAPE)fs.Reader.ReadInt32();
			RegionPKType = (REGION_PKTYPE)fs.Reader.ReadInt32();
			Position = EditSLBinary.LoadVector3(fs);
			Radius = fs.Reader.ReadSingle();
			Length = fs.Reader.ReadSingle();
			Width = fs.Reader.ReadSingle();
			MinHeight = fs.Reader.ReadSingle();
			MaxHeight = fs.Reader.ReadSingle();
			int num = fs.Reader.ReadInt32();
			List<Vector2> list = new List<Vector2>();
			Vector2 item = default(Vector2);
			for (int i = 0; i < num; i++)
			{
				item.x = fs.Reader.ReadSingle();
				item.y = fs.Reader.ReadSingle();
				list.Add(item);
			}
			LstPoints = list;
			MaxHoldPlayerNum = fs.Reader.ReadInt32();
			ControllerID = fs.Reader.ReadUInt32();
			InitValid = EditSLBinary.LoadBool(fs);
			EventRequire.Load(fs, version);
			int num2 = fs.Reader.ReadInt32();
			for (int j = 0; j < num2; j++)
			{
				REGION_EVENT_TYPE type = (REGION_EVENT_TYPE)fs.Reader.ReadInt32();
				UEScnRegionEvent uEScnRegionEvent = UEScnRegionEvent.CreateEvent(type);
				if (uEScnRegionEvent == null)
				{
					return false;
				}
				uEScnRegionEvent.Load(fs, version);
				LstEnterRegionEvent.Add(uEScnRegionEvent);
			}
			int num3 = fs.Reader.ReadInt32();
			for (int k = 0; k < num3; k++)
			{
				REGION_EVENT_TYPE type = (REGION_EVENT_TYPE)fs.Reader.ReadInt32();
				UEScnRegionEvent uEScnRegionEvent = UEScnRegionEvent.CreateEvent(type);
				if (uEScnRegionEvent == null)
				{
					return false;
				}
				uEScnRegionEvent.Load(fs, version);
				LstLeaveRegionEvent.Add(uEScnRegionEvent);
			}
			if (version > 1)
			{
				int num4 = fs.Reader.ReadInt32();
				for (int l = 0; l < num4; l++)
				{
					REGION_EVENT_TYPE type = (REGION_EVENT_TYPE)fs.Reader.ReadInt32();
					UEScnRegionEvent uEScnRegionEvent = UEScnRegionEvent.CreateEvent(type);
					if (uEScnRegionEvent == null)
					{
						return false;
					}
					uEScnRegionEvent.Load(fs, version);
					LstStayRegionEvent.Add(uEScnRegionEvent);
				}
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (fs == null || fs.Writer == null)
			{
				return false;
			}
			if (!base.Save(fs))
			{
				return false;
			}
			fs.Writer.Write((int)RegionShape);
			fs.Writer.Write((int)RegionPKType);
			EditSLBinary.SaveVector3(fs, Position);
			fs.Writer.Write(Radius);
			fs.Writer.Write(Length);
			fs.Writer.Write(Width);
			fs.Writer.Write(MinHeight);
			fs.Writer.Write(MaxHeight);
			fs.Writer.Write(LstPoints.Count);
			for (int i = 0; i < LstPoints.Count; i++)
			{
				fs.Writer.Write(LstPoints[i].x);
				fs.Writer.Write(LstPoints[i].y);
			}
			fs.Writer.Write(MaxHoldPlayerNum);
			fs.Writer.Write(ControllerID);
			EditSLBinary.SaveBool(fs, InitValid);
			EventRequire.Save(fs);
			fs.Writer.Write(LstEnterRegionEvent.Count);
			for (int j = 0; j < LstEnterRegionEvent.Count; j++)
			{
				fs.Writer.Write((int)LstEnterRegionEvent[j].EventType);
				LstEnterRegionEvent[j].Save(fs);
			}
			fs.Writer.Write(LstLeaveRegionEvent.Count);
			for (int k = 0; k < LstLeaveRegionEvent.Count; k++)
			{
				fs.Writer.Write((int)LstLeaveRegionEvent[k].EventType);
				LstLeaveRegionEvent[k].Save(fs);
			}
			fs.Writer.Write(LstStayRegionEvent.Count);
			for (int l = 0; l < LstStayRegionEvent.Count; l++)
			{
				fs.Writer.Write((int)LstStayRegionEvent[l].EventType);
				LstStayRegionEvent[l].Save(fs);
			}
			return true;
		}

		public bool IsPointIn(Vector3 pos)
		{
			if (!Is2DRegion() && !mAABB.Contains(pos))
			{
				return false;
			}
			if (RegionShape == REGION_SHAPE.SHAPE_CIRCLE)
			{
				return (Position - pos).magnitude <= Radius;
			}
			if (RegionShape == REGION_SHAPE.SHAPE_RECT)
			{
				Rect rect = new Rect(Position.x - 0.5f * Length, Position.z - 0.5f * Width, Length, Width);
				return rect.Contains(new Vector2(pos.x, pos.z));
			}
			if (RegionShape == REGION_SHAPE.SHAPE_POLYGON)
			{
				int num = 0;
				for (int i = 0; i < LstPoints.Count; i++)
				{
					if (IsCrossLine(pos.x, pos.z, i))
					{
						num++;
					}
				}
				return num % 2 > 0;
			}
			return false;
		}

		protected bool IsCrossLine(float x, float y, int idx)
		{
			int count = LstPoints.Count;
			if (count < 2)
			{
				return false;
			}
			if (idx < 0 || idx >= count)
			{
				return false;
			}
			Vector2 vector = LstPoints[idx];
			Vector2 vector2 = LstPoints[(idx + 1) % count];
			if (vector.y == vector2.y)
			{
				return false;
			}
			if (vector.x < x && vector2.x < x)
			{
				return false;
			}
			if (vector.y < y && vector2.y < y)
			{
				return false;
			}
			if (vector.y > y && vector2.y > y)
			{
				return false;
			}
			if (vector.y == y)
			{
				bool flag = false;
				Vector2 vector3 = Vector2.zero;
				for (int i = 1; i < count; i++)
				{
					vector3 = LstPoints[(idx + count - 1) % count];
					if (vector3.y != y)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
				if ((vector3.y < y && vector2.y > y) || (vector3.y > y && vector2.y < y))
				{
					return false;
				}
			}
			float num = (vector2.x - vector.x) / (vector2.y - vector.y);
			float num2 = (y - vector.y) * num + vector.x;
			return !(num2 <= x);
		}
	}
}
