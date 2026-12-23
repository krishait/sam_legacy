using UEEngine;
using UnityEngine;

public class MoveAlongPolygon : MoveAlongBase
{
	private const float LOCAL_SPEED_RATIO = 350f;

	public Vector3[] Vertexes;

	private int mIndex;

	protected override void Start()
	{
		base.Start();
		mIndex = 0;
	}

	public void InitVertexes(Vector3[] vertexes)
	{
		Vertexes = new Vector3[vertexes.Length];
		for (int i = 0; i < Vertexes.Length; i++)
		{
			Vertexes[i] = vertexes[i];
		}
	}

	public override void Reset()
	{
		base.Reset();
		if (Vertexes != null && Vertexes.Length > 0)
		{
			SetPosition(Vertexes[0]);
		}
	}

	protected override void ApplyDelta(float delta)
	{
		if (Vertexes != null || Vertexes.Length > 0)
		{
			Vector3 vector = GetMoveDir() * delta * GetSpeed();
			SetPosition(GetPosition() + vector);
			if (Vector3.SqrMagnitude(GetPosition() - GetStartPos()) > Vector3.SqrMagnitude(GetDestPos() - GetStartPos()))
			{
				SetPosition(GetDestPos());
				mIndex = GetNextIndex();
			}
		}
	}

	private Vector3 GetMoveDir()
	{
		return Vector3.Normalize(GetDestPos() - GetStartPos());
	}

	private Vector3 GetStartPos()
	{
		if (mIndex >= 0 && mIndex < Vertexes.Length)
		{
			return Vertexes[mIndex];
		}
		return Vector3.zero;
	}

	private Vector3 GetDestPos()
	{
		if (GetNextIndex() >= 0)
		{
			return Vertexes[GetNextIndex()];
		}
		return Vector3.zero;
	}

	private int GetNextIndex()
	{
		if (Vertexes == null || Vertexes.Length <= 0)
		{
			return -1;
		}
		return (mIndex + 1) % Vertexes.Length;
	}

	public override float GetSpeed()
	{
		if (IsLocal)
		{
			return Speed * 350f;
		}
		return Speed;
	}

	public override void StartMove()
	{
		if (Vertexes == null || Vertexes.Length <= 0)
		{
			UELogMan.LogError("Vertexes == null || Vertexes.Length <= 0");
		}
		else
		{
			base.StartMove();
		}
	}
}
