using System.Collections.Generic;
using UnityEngine;

public class UEBubbleDecalList
{
	public enum BUBBLE_TYPE
	{
		BUBBLE_UNKNOWN = 0,
		BUBBLE_SKILL_DAMAGE = 1,
		BUBBLE_CRITICAL_STRIKE = 2,
		BUBBLE_EXP = 4,
		BUBBLE_GAIN_MONEY = 8,
		BUBBLE_HITMISSED = 0x10,
		BUBBLE_IMMUNE = 0x20,
		BUBBLE_INVINCIBLE = 0x40,
		BUBBLE_HPWARN = 0x80,
		BUBBLE_MPWARN = 0x100,
		BUBBLE_HEAL = 0x200,
		BUBBLE_DIRECT_HIT = 0x400,
		BUBBLE_MPADD = 0x800,
		BUBBLE_BUFF = 0x1000,
		BUBBLE_PIERCE = 0x2000,
		BUBBLE_BLOCK = 0x4000
	}

	public enum NUM_SIZE_TYPE
	{
		NUM_SIZE_NORMAL = 0,
		NUM_SIZE_SMALL = 1,
		NUM_SIZE_NUM = 2
	}

	public class BubbleArg
	{
		public BUBBLE_TYPE _type;

		public string _content;

		public Color _col;

		public Vector3 _pos;

		public float _scale;

		public long _idFrom;

		public int debuff;

		public BubbleArg()
		{
			_type = BUBBLE_TYPE.BUBBLE_UNKNOWN;
			_content = string.Empty;
			_col = Color.white;
			_scale = 1f;
			debuff = -1;
		}

		public BubbleArg(BUBBLE_TYPE type, string content, Color col, Vector3 pos, float scale, bool lastOne, bool showMinus, NUM_SIZE_TYPE numSizeType, float yaw, bool enableyaw)
		{
			_type = type;
			_content = content;
			_col = col;
			_scale = scale;
		}
	}

	private int mDecalMax;

	private UEBubbleDecal.DecalType mDecalType;

	private List<UEBubbleDecal> mDecalList = new List<UEBubbleDecal>();

	private int mFirstIndex;

	public UEBubbleDecalList(int maxNum, UEBubbleDecal.DecalType type)
	{
		mDecalMax = maxNum;
		mDecalType = type;
	}

	private UEBubbleDecal GetNextPlayBubbleDecal()
	{
		for (int i = 0; i < mDecalList.Count; i++)
		{
			if (!mDecalList[i].IsPlaying())
			{
				return mDecalList[i];
			}
		}
		UEBubbleDecal uEBubbleDecal = null;
		if (mDecalList.Count < mDecalMax)
		{
			uEBubbleDecal = new UEBubbleDecal(this, mDecalType);
			mDecalList.Add(uEBubbleDecal);
			return uEBubbleDecal;
		}
		uEBubbleDecal = mDecalList[mFirstIndex];
		uEBubbleDecal.Stop();
		mFirstIndex++;
		if (mFirstIndex == mDecalMax)
		{
			mFirstIndex = 0;
		}
		return uEBubbleDecal;
	}

	public void RemoveDecal(UEBubbleDecal bubbleDecal)
	{
		mDecalList.Remove(bubbleDecal);
	}

	public void BubbleText(BubbleArg arg)
	{
		if (arg._type == BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			return;
		}
		UEBubbleDecal nextPlayBubbleDecal = GetNextPlayBubbleDecal();
		UEDecal decal = nextPlayBubbleDecal.GetDecal();
		decal.SetScale(arg._scale);
		decal.transform.position = arg._pos;
		if (arg.debuff >= 0 && decal.Offsets.Length >= 3)
		{
			if (arg.debuff == 0)
			{
				decal.transform.position = arg._pos + decal.Offsets[0];
			}
			else if (arg.debuff == 1)
			{
				decal.transform.position = arg._pos + decal.Offsets[1];
			}
			else if (arg.debuff == 2)
			{
				decal.transform.position = arg._pos + decal.Offsets[2];
			}
		}
		if ((arg._type & BUBBLE_TYPE.BUBBLE_SKILL_DAMAGE) != BUBBLE_TYPE.BUBBLE_UNKNOWN || (arg._type & BUBBLE_TYPE.BUBBLE_CRITICAL_STRIKE) != BUBBLE_TYPE.BUBBLE_UNKNOWN || (arg._type & BUBBLE_TYPE.BUBBLE_PIERCE) != BUBBLE_TYPE.BUBBLE_UNKNOWN || (arg._type & BUBBLE_TYPE.BUBBLE_BLOCK) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			int result = 0;
			if (int.TryParse(arg._content, out result))
			{
				if (result <= 0)
				{
					arg._content = string.Empty;
				}
				else
				{
					arg._content = (-result).ToString();
				}
			}
		}
		string text = string.Empty;
		if ((arg._type & BUBBLE_TYPE.BUBBLE_HITMISSED) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			text = UEGlobal.GetString("DAMAGE_MISS");
		}
		else if ((arg._type & BUBBLE_TYPE.BUBBLE_IMMUNE) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			text = UEGlobal.GetString("DAMAGE_IMMUNE");
		}
		else if ((arg._type & BUBBLE_TYPE.BUBBLE_INVINCIBLE) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			text = UEGlobal.GetString("DAMAGE_INVINCIBLE");
		}
		else if ((arg._type & BUBBLE_TYPE.BUBBLE_PIERCE) == 0 && (arg._type & BUBBLE_TYPE.BUBBLE_CRITICAL_STRIKE) == 0 && (arg._type & BUBBLE_TYPE.BUBBLE_BLOCK) == 0)
		{
			text = (((arg._type & BUBBLE_TYPE.BUBBLE_BUFF) != BUBBLE_TYPE.BUBBLE_UNKNOWN) ? arg._content : (((arg._type & BUBBLE_TYPE.BUBBLE_HEAL) == 0) ? arg._content : string.Format(UEGlobal.GetString("HEAL_LIFE"), arg._content)));
		}
		else
		{
			if ((arg._type & BUBBLE_TYPE.BUBBLE_CRITICAL_STRIKE) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
			{
				text = UEGlobal.GetString("DAMAGE_CRITICLE") + " ";
			}
			if ((arg._type & BUBBLE_TYPE.BUBBLE_PIERCE) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
			{
				text = UEGlobal.GetString("DAMAGE_PIERCE") + " ";
			}
			if ((arg._type & BUBBLE_TYPE.BUBBLE_BLOCK) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
			{
				text = UEGlobal.GetString("DAMAGE_BLOCK") + " ";
			}
			text += arg._content;
		}
		if ((arg._type & BUBBLE_TYPE.BUBBLE_BUFF) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			decal.SetDeBuffContent(text, arg.debuff);
		}
		else if ((arg._type & BUBBLE_TYPE.BUBBLE_HEAL) != BUBBLE_TYPE.BUBBLE_UNKNOWN)
		{
			decal.SetContent(text);
		}
		else
		{
			decal.SetContent(text, arg._col);
		}
		nextPlayBubbleDecal.Play();
	}

	private void RandPostion(UEBubbleDecal bubbleDecal)
	{
		Vector3 position = Camera.main.WorldToScreenPoint(bubbleDecal.GetDecal().transform.position);
		position.x += Random.Range(-200, 200);
		Vector3 position2 = Camera.main.ScreenToWorldPoint(position);
		bubbleDecal.GetDecal().transform.position = position2;
	}

	public void Clear()
	{
		for (int i = 0; i < mDecalList.Count; i++)
		{
			if (mDecalList[i] != null)
			{
				mDecalList[i].Destory();
			}
		}
		mDecalList.Clear();
		mDecalList = null;
	}
}
