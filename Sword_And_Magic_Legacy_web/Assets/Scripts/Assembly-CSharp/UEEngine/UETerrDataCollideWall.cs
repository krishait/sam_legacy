using System.Collections.Generic;
using UnityEngine;

namespace UEEngine
{
	public class UETerrDataCollideWall : UETerrData
	{
		private Vector3 _position;

		private float _radius;

		private float _length;

		private float _width;

		private float _height;

		private List<Vector3> _lstPoints;

		private bool _skipCameraCollide;

		private bool _skipRayTrace;

		private Bounds _AABB;

		public COLLIDE_SHAPE CollideShape { get; set; }

		public Vector3 Position
		{
			get
			{
				return _position;
			}
			set
			{
				_position = value;
				BuildBound();
			}
		}

		public float Radius
		{
			get
			{
				return _radius;
			}
			set
			{
				_radius = value;
				BuildBound();
			}
		}

		public float Length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
				BuildBound();
			}
		}

		public float Width
		{
			get
			{
				return _width;
			}
			set
			{
				_width = value;
				BuildBound();
			}
		}

		public float Height
		{
			get
			{
				return _height;
			}
			set
			{
				_height = value;
				BuildBound();
			}
		}

		public bool SkipCameraCollide
		{
			get
			{
				return _skipCameraCollide;
			}
			set
			{
				_skipCameraCollide = value;
			}
		}

		public bool SkipRayTrace
		{
			get
			{
				return _skipRayTrace;
			}
			set
			{
				_skipRayTrace = value;
			}
		}

		public List<Vector3> LstPoints
		{
			get
			{
				return _lstPoints;
			}
			set
			{
				_lstPoints = value;
				BuildBound();
			}
		}

		public UETerrDataCollideWall()
			: base(TERRAINDATA_TYPE.COLLIDE_WALL)
		{
			CollideShape = COLLIDE_SHAPE.COLLIDE_WALL;
			Radius = 2f;
			Height = 50f;
			Width = 0.5f;
			Length = 1f;
			SkipCameraCollide = false;
			SkipRayTrace = false;
			_lstPoints = new List<Vector3>();
		}

		public void SetScaleValue(Vector3 scale)
		{
			_length = scale.x;
			_width = scale.z;
			_height = scale.y;
			BuildBound();
		}

		public Bounds GetAABB()
		{
			return _AABB;
		}

		public void BuildBound()
		{
			_AABB.center = Vector3.zero;
			_AABB.extents = Vector3.zero;
			if (CollideShape == COLLIDE_SHAPE.COLLIDE_CLINDER)
			{
				Vector3 min = new Vector3(Position.x - Radius, Position.y - Height / 2f, Position.z - Radius);
				Vector3 max = new Vector3(Position.x + Radius, Position.y + Height / 2f, Position.z + Radius);
				_AABB.center = Position;
				_AABB.SetMinMax(min, max);
			}
			else if (CollideShape == COLLIDE_SHAPE.COLLIDE_BOX)
			{
				Vector3 min2 = new Vector3(Position.x - 0.5f * Length, Position.y - Height / 2f, Position.z - 0.5f * Width);
				Vector3 max2 = new Vector3(Position.x + 0.5f * Length, Position.y + Height / 2f, Position.z + 0.5f * Width);
				_AABB.center = Position;
				_AABB.SetMinMax(min2, max2);
			}
			else if (CollideShape == COLLIDE_SHAPE.COLLIDE_WALL && LstPoints != null && LstPoints.Count > 0)
			{
				_AABB.center = new Vector3(LstPoints[0].x, LstPoints[0].y + 0.5f * Height, LstPoints[0].z);
				for (int i = 0; i < LstPoints.Count; i++)
				{
					Vector3 point = new Vector3(LstPoints[i].x, LstPoints[i].y, LstPoints[i].z);
					Vector3 point2 = new Vector3(LstPoints[i].x, LstPoints[i].y + Height, LstPoints[i].z);
					_AABB.Encapsulate(point);
					_AABB.Encapsulate(point2);
				}
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (fs == null || fs.Reader == null)
			{
				return false;
			}
			if (version > 2)
			{
				return false;
			}
			if (!base.Load(fs, version))
			{
				return false;
			}
			CollideShape = (COLLIDE_SHAPE)fs.Reader.ReadInt32();
			Position = EditSLBinary.LoadVector3(fs);
			Radius = fs.Reader.ReadSingle();
			Length = fs.Reader.ReadSingle();
			Width = fs.Reader.ReadSingle();
			Height = fs.Reader.ReadSingle();
			int num = fs.Reader.ReadInt32();
			List<Vector3> list = new List<Vector3>();
			Vector3 item = default(Vector3);
			for (int i = 0; i < num; i++)
			{
				item.x = fs.Reader.ReadSingle();
				item.y = fs.Reader.ReadSingle();
				item.z = fs.Reader.ReadSingle();
				list.Add(item);
			}
			LstPoints = list;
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
			fs.Writer.Write((int)CollideShape);
			EditSLBinary.SaveVector3(fs, Position);
			fs.Writer.Write(Radius);
			fs.Writer.Write(Length);
			fs.Writer.Write(Width);
			fs.Writer.Write(Height);
			fs.Writer.Write(LstPoints.Count);
			for (int i = 0; i < LstPoints.Count; i++)
			{
				fs.Writer.Write(LstPoints[i].x);
				fs.Writer.Write(LstPoints[i].y);
				fs.Writer.Write(LstPoints[i].z);
			}
			return true;
		}

		public bool UpdatePointLst(List<Vector3> list)
		{
			if (list == null)
			{
				return false;
			}
			if (_lstPoints == null)
			{
				_lstPoints = list;
				return true;
			}
			if (list.Count != _lstPoints.Count)
			{
				_lstPoints = list;
				return true;
			}
			bool flag = false;
			for (int i = 0; i < _lstPoints.Count; i++)
			{
				if (!_lstPoints[i].Equals(list[i]))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				_lstPoints = list;
				return true;
			}
			return false;
		}

		public List<Mesh> CreateMeshList()
		{
			if (_lstPoints == null || _lstPoints.Count < 2)
			{
				return null;
			}
			List<Mesh> list = new List<Mesh>();
			Vector3 start = Vector3.zero;
			for (int i = 0; i < _lstPoints.Count; i++)
			{
				if (i != 0)
				{
					list.Add(BuildBoxMesh(start, _lstPoints[i]));
				}
				start = _lstPoints[i];
			}
			return list;
		}

		public Mesh BuildBoxMesh(Vector3 start, Vector3 end)
		{
			int num = 8;
			int num2 = 36;
			Vector3[] array = new Vector3[num];
			Vector3[] array2 = new Vector3[num];
			int[] array3 = new int[36]
			{
				0, 1, 2, 0, 2, 3, 1, 5, 6, 1,
				6, 2, 2, 6, 7, 2, 7, 3, 3, 7,
				4, 3, 4, 0, 4, 5, 1, 4, 1, 0,
				5, 7, 6, 5, 4, 7
			};
			Vector3 vector = new Vector3(0f, _height, 0f);
			Vector3 vector2 = Vector3.Cross(end - start, Vector3.up);
			vector2.Normalize();
			vector2 *= 0.5f;
			array[0] = end;
			array[1] = start;
			array[2] = start + vector;
			array[3] = end + vector;
			array[4] = end + vector2;
			array[5] = start + vector2;
			array[6] = start + vector + vector2;
			array[7] = end + vector + vector2;
			for (int i = 0; i < num2; i += 3)
			{
				Vector3 vector3 = new Vector3(array[array3[i]].x, array[array3[i]].y, array[array3[i]].z);
				Vector3 vector4 = new Vector3(array[array3[i + 1]].x, array[array3[i + 1]].y, array[array3[i + 1]].z);
				Vector3 vector5 = Vector3.Cross(rhs: vector4 - new Vector3(array[array3[i + 2]].x, array[array3[i + 2]].y, array[array3[i + 2]].z), lhs: vector3 - vector4);
				vector5.Normalize();
				array2[array3[i]].x = vector5.x;
				array2[array3[i]].y = vector5.y;
				array2[array3[i]].z = vector5.z;
				array2[array3[i + 1]].x = vector5.x;
				array2[array3[i + 1]].y = vector5.y;
				array2[array3[i + 1]].z = vector5.z;
				array2[array3[i + 2]].x = vector5.x;
				array2[array3[i + 2]].y = vector5.y;
				array2[array3[i + 2]].z = vector5.z;
			}
			Mesh mesh = new Mesh();
			mesh.vertices = array;
			mesh.triangles = array3;
			mesh.normals = array2;
			return mesh;
		}
	}
}
