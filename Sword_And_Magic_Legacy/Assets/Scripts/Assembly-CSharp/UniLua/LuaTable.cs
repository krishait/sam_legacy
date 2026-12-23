using UniLua.Tools;

namespace UniLua
{
	public class LuaTable
	{
		private class HNode
		{
			public int Index;

			public StkId Key;

			public StkId Val;

			public HNode Next;

			public void CopyFrom(HNode o)
			{
				Key.V.SetObj(ref o.Key.V);
				Val.V.SetObj(ref o.Val.V);
				Next = o.Next;
			}
		}

		public LuaTable MetaTable;

		public uint NoTagMethodFlags;

		private LuaState L;

		private StkId[] ArrayPart;

		private HNode[] HashPart;

		private int LastFree;

		private static StkId TheNilValue;

		private static StkId[] DummyArrayPart;

		private static HNode DummyNode;

		private static HNode[] DummyHashPart;

		private const int MAXBITS = 30;

		private const int MAXASIZE = 1073741824;

		private static HNode CacheHead;

		private static object CacheHeadLock;

		private static readonly byte[] Log2_;

		private static int[] Nums;

		public int Length
		{
			get
			{
				uint num = (uint)ArrayPart.Length;
				if (num != 0 && ArrayPart[num - 1].V.TtIsNil())
				{
					uint num2 = 0u;
					while (num - num2 > 1)
					{
						uint num3 = (num2 + num) / 2;
						if (ArrayPart[num3 - 1].V.TtIsNil())
						{
							num = num3;
						}
						else
						{
							num2 = num3;
						}
					}
					return (int)num2;
				}
				if (HashPart == DummyHashPart)
				{
					return (int)num;
				}
				return UnboundSearch(num);
			}
		}

		public LuaTable(LuaState l)
		{
			InitLuaTable(l);
		}

		static LuaTable()
		{
			CacheHead = null;
			CacheHeadLock = new object();
			Log2_ = new byte[256]
			{
				0, 1, 2, 2, 3, 3, 3, 3, 4, 4,
				4, 4, 4, 4, 4, 4, 5, 5, 5, 5,
				5, 5, 5, 5, 5, 5, 5, 5, 5, 5,
				5, 5, 6, 6, 6, 6, 6, 6, 6, 6,
				6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
				6, 6, 6, 6, 6, 6, 6, 6, 6, 6,
				6, 6, 6, 6, 7, 7, 7, 7, 7, 7,
				7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
				7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
				7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
				7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
				7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
				7, 7, 7, 7, 7, 7, 7, 7, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8, 8, 8, 8, 8,
				8, 8, 8, 8, 8, 8
			};
			Nums = new int[31];
			TheNilValue = new StkId();
			TheNilValue.V.SetNilValue();
			DummyArrayPart = new StkId[0];
			DummyNode = new HNode();
			DummyNode.Key = TheNilValue;
			DummyNode.Val = TheNilValue;
			DummyNode.Next = null;
			DummyHashPart = new HNode[1];
			DummyHashPart[0] = DummyNode;
			DummyHashPart[0].Index = 0;
		}

		~LuaTable()
		{
			Recycle();
		}

		public StkId Get(ref TValue key)
		{
			if (key.Tt == 0)
			{
				return TheNilValue;
			}
			if (IsPositiveInteger(ref key))
			{
				return GetInt((int)key.NValue);
			}
			if (key.Tt == 4)
			{
				return GetStr(key.SValue());
			}
			int hashCode = key.GetHashCode();
			for (HNode hNode = GetHashNode(hashCode); hNode != null; hNode = hNode.Next)
			{
				if (hNode.Key.V == key)
				{
					return hNode.Val;
				}
			}
			return TheNilValue;
		}

		public StkId GetInt(int key)
		{
			if (0 < key && key - 1 < ArrayPart.Length)
			{
				return ArrayPart[key - 1];
			}
			TValue v = default(TValue);
			v.SetNValue(key);
			for (HNode hNode = GetHashNode(ref v); hNode != null; hNode = hNode.Next)
			{
				if (hNode.Key.V.TtIsNumber() && hNode.Key.V.NValue == (double)key)
				{
					return hNode.Val;
				}
			}
			return TheNilValue;
		}

		public StkId GetStr(string key)
		{
			int hashCode = key.GetHashCode();
			for (HNode hNode = GetHashNode(hashCode); hNode != null; hNode = hNode.Next)
			{
				if (hNode.Key.V.TtIsString() && hNode.Key.V.SValue() == key)
				{
					return hNode.Val;
				}
			}
			return TheNilValue;
		}

		public void Set(ref TValue key, ref TValue val)
		{
			StkId stkId = Get(ref key);
			if (stkId == TheNilValue)
			{
				stkId = NewTableKey(ref key);
			}
			stkId.V.SetObj(ref val);
		}

		public void SetInt(int key, ref TValue val)
		{
			StkId stkId = GetInt(key);
			if (stkId == TheNilValue)
			{
				TValue k = default(TValue);
				k.SetNValue(key);
				stkId = NewTableKey(ref k);
			}
			stkId.V.SetObj(ref val);
		}

		private int FindIndex(StkId key)
		{
			if (key.V.TtIsNil())
			{
				return -1;
			}
			int num = ArrayIndex(ref key.V);
			if (0 < num && num <= ArrayPart.Length)
			{
				return num - 1;
			}
			HNode hNode = GetHashNode(ref key.V);
			while (!L.V_RawEqualObj(ref hNode.Key.V, ref key.V))
			{
				hNode = hNode.Next;
				if (hNode == null)
				{
					L.G_RunError("invalid key to 'next'");
				}
			}
			return ArrayPart.Length + hNode.Index;
		}

		public bool Next(StkId key, StkId val)
		{
			int num = FindIndex(key);
			for (num++; num < ArrayPart.Length; num++)
			{
				if (!ArrayPart[num].V.TtIsNil())
				{
					key.V.SetNValue(num + 1);
					val.V.SetObj(ref ArrayPart[num].V);
					return true;
				}
			}
			for (num -= ArrayPart.Length; num < HashPart.Length; num++)
			{
				if (!HashPart[num].Val.V.TtIsNil())
				{
					key.V.SetObj(ref HashPart[num].Key.V);
					val.V.SetObj(ref HashPart[num].Val.V);
					return true;
				}
			}
			return false;
		}

		public void Resize(int nasize, int nhsize)
		{
			int num = ArrayPart.Length;
			HNode[] hashPart = HashPart;
			if (nasize > num)
			{
				SetArraryVector(nasize);
			}
			SetNodeVector(nhsize);
			if (nasize < num)
			{
				StkId[] arrayPart = ArrayPart;
				ArrayPart = DummyArrayPart;
				for (int i = nasize; i < num; i++)
				{
					if (!arrayPart[i].V.TtIsNil())
					{
						SetInt(i + 1, ref arrayPart[i].V);
					}
				}
				StkId[] array = new StkId[nasize];
				for (int j = 0; j < nasize; j++)
				{
					array[j] = arrayPart[j];
				}
				ArrayPart = array;
			}
			foreach (HNode hNode in hashPart)
			{
				if (!hNode.Val.V.TtIsNil())
				{
					Set(ref hNode.Key.V, ref hNode.Val.V);
				}
			}
			if (hashPart != DummyHashPart)
			{
				RecycleHNode(hashPart);
			}
		}

		private void Recycle()
		{
			if (HashPart != null && HashPart != DummyHashPart)
			{
				RecycleHNode(HashPart);
				HashPart = null;
			}
		}

		private void RecycleHNode(HNode[] garbage)
		{
			if (garbage == null || garbage.Length == 0)
			{
				return;
			}
			for (int i = 0; i < garbage.Length - 1; i++)
			{
				garbage[i].Next = garbage[i + 1];
			}
			lock (CacheHeadLock)
			{
				garbage[garbage.Length - 1].Next = CacheHead;
				CacheHead = garbage[0];
			}
		}

		private HNode NewHNode()
		{
			HNode hNode;
			if (CacheHead == null)
			{
				hNode = new HNode();
				hNode.Key = new StkId();
				hNode.Val = new StkId();
			}
			else
			{
				lock (CacheHeadLock)
				{
					hNode = CacheHead;
					CacheHead = CacheHead.Next;
				}
				hNode.Next = null;
				hNode.Index = 0;
				hNode.Key.V.SetNilValue();
				hNode.Val.V.SetNilValue();
			}
			return hNode;
		}

		private void InitLuaTable(LuaState lua)
		{
			L = lua;
			ArrayPart = DummyArrayPart;
			SetNodeVector(0);
		}

		private bool IsPositiveInteger(ref TValue v)
		{
			return v.TtIsNumber() && v.NValue > 0.0 && v.NValue % 1.0 == 0.0 && v.NValue <= 2147483647.0;
		}

		private HNode GetHashNode(int hashcode)
		{
			return HashPart[(uint)hashcode % HashPart.Length];
		}

		private HNode GetHashNode(ref TValue v)
		{
			if (IsPositiveInteger(ref v))
			{
				return GetHashNode((int)v.NValue);
			}
			if (v.TtIsString())
			{
				return GetHashNode(v.SValue().GetHashCode());
			}
			return GetHashNode(v.GetHashCode());
		}

		private void SetArraryVector(int size)
		{
			Utl.Assert(size >= ArrayPart.Length);
			StkId[] array = new StkId[size];
			int i;
			for (i = 0; i < ArrayPart.Length; i++)
			{
				array[i] = ArrayPart[i];
			}
			for (; i < size; i++)
			{
				array[i] = new StkId();
				array[i].V.SetNilValue();
			}
			ArrayPart = array;
		}

		private void SetNodeVector(int size)
		{
			if (size == 0)
			{
				HashPart = DummyHashPart;
				LastFree = size;
				return;
			}
			int num = CeilLog2(size);
			if (num > 30)
			{
				L.G_RunError("table overflow");
			}
			size = 1 << num;
			HashPart = new HNode[size];
			for (int i = 0; i < size; i++)
			{
				HashPart[i] = NewHNode();
				HashPart[i].Index = i;
			}
			LastFree = size;
		}

		private HNode GetFreePos()
		{
			while (LastFree > 0)
			{
				HNode hNode = HashPart[--LastFree];
				if (hNode.Key.V.TtIsNil())
				{
					return hNode;
				}
			}
			return null;
		}

		private int ArrayIndex(ref TValue k)
		{
			if (IsPositiveInteger(ref k))
			{
				return (int)k.NValue;
			}
			return -1;
		}

		private int CeilLog2(int x)
		{
			Utl.Assert(x > 0);
			int num = 0;
			for (x--; x >= 256; x >>= 8)
			{
				num += 8;
			}
			return num + Log2_[x];
		}

		private int CountInt(ref TValue key, ref int[] nums)
		{
			int num = ArrayIndex(ref key);
			if (0 < num && num <= 1073741824)
			{
				nums[CeilLog2(num)]++;
				return 1;
			}
			return 0;
		}

		private int NumUseArray(ref int[] nums)
		{
			int num = 0;
			int i = 1;
			int num2 = 0;
			int num3 = 1;
			while (num2 <= 30)
			{
				int num4 = 0;
				int num5 = num3;
				if (num5 > ArrayPart.Length)
				{
					num5 = ArrayPart.Length;
					if (i > num5)
					{
						break;
					}
				}
				for (; i <= num5; i++)
				{
					if (!ArrayPart[i - 1].V.TtIsNil())
					{
						num4++;
					}
				}
				nums[num2] += num4;
				num += num4;
				num2++;
				num3 *= 2;
			}
			return num;
		}

		private int NumUseHash(ref int[] nums, ref int nasize)
		{
			int num = 0;
			int num2 = 0;
			int num3 = HashPart.Length;
			while (num3-- > 0)
			{
				HNode hNode = HashPart[num3];
				if (!hNode.Val.V.TtIsNil())
				{
					num2 += CountInt(ref hNode.Key.V, ref nums);
					num++;
				}
			}
			nasize += num2;
			return num;
		}

		private int ComputeSizes(ref int[] nums, ref int nasize)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 1;
			while (num5 / 2 < nasize)
			{
				if (nums[num4] > 0)
				{
					num += nums[num4];
					if (num > num5 / 2)
					{
						num3 = num5;
						num2 = num;
					}
				}
				if (num == nasize)
				{
					break;
				}
				num4++;
				num5 *= 2;
			}
			nasize = num3;
			Utl.Assert(nasize / 2 <= num2 && num2 <= nasize);
			return num2;
		}

		private void Rehash(ref TValue k)
		{
			for (int i = 0; i <= 30; i++)
			{
				Nums[i] = 0;
			}
			int nasize = NumUseArray(ref Nums);
			int num = nasize;
			num += NumUseHash(ref Nums, ref nasize);
			nasize += CountInt(ref k, ref Nums);
			num++;
			int num2 = ComputeSizes(ref Nums, ref nasize);
			Resize(nasize, num - num2);
		}

		private void DumpParts()
		{
			ULDebug.Log("------------------ [DumpParts] enter -----------------------");
			ULDebug.Log("<< Array Part >>");
			for (int i = 0; i < ArrayPart.Length; i++)
			{
				StkId stkId = ArrayPart[i];
				ULDebug.Log(string.Format("i:{0} val:{1}", i, stkId.V));
			}
			ULDebug.Log("<< Hash Part >>");
			for (int j = 0; j < HashPart.Length; j++)
			{
				HNode hNode = HashPart[j];
				int num = ((hNode.Next != null) ? hNode.Next.Index : (-1));
				ULDebug.Log(string.Format("i:{0} index:{1} key:{2} val:{3} next:{4}", j, hNode.Index, hNode.Key.V, hNode.Val.V, num));
			}
			ULDebug.Log("++++++++++++++++++ [DumpParts] leave +++++++++++++++++++++++");
		}

		private StkId NewTableKey(ref TValue k)
		{
			if (k.TtIsNil())
			{
				L.G_RunError("table index is nil");
			}
			if (k.TtIsNumber() && double.IsNaN(k.NValue))
			{
				L.G_RunError("table index is NaN");
			}
			HNode hNode = GetHashNode(ref k);
			if (!hNode.Val.V.TtIsNil() || hNode == DummyNode)
			{
				HNode freePos = GetFreePos();
				if (freePos == null)
				{
					Rehash(ref k);
					StkId stkId = Get(ref k);
					if (stkId != TheNilValue)
					{
						return stkId;
					}
					return NewTableKey(ref k);
				}
				Utl.Assert(freePos != DummyNode);
				HNode hNode2 = GetHashNode(ref hNode.Key.V);
				if (hNode2 != hNode)
				{
					while (hNode2.Next != hNode)
					{
						hNode2 = hNode2.Next;
					}
					hNode2.Next = freePos;
					freePos.CopyFrom(hNode);
					hNode.Next = null;
					hNode.Val.V.SetNilValue();
				}
				else
				{
					freePos.Next = hNode.Next;
					hNode.Next = freePos;
					hNode = freePos;
				}
			}
			hNode.Key.V.SetObj(ref k);
			Utl.Assert(hNode.Val.V.TtIsNil());
			return hNode.Val;
		}

		private int UnboundSearch(uint j)
		{
			uint num = j;
			j++;
			while (!GetInt((int)j).V.TtIsNil())
			{
				num = j;
				j *= 2;
				if (j > 2147483645)
				{
					for (num = 1u; !GetInt((int)num).V.TtIsNil(); num++)
					{
					}
					return (int)(num - 1);
				}
			}
			while (j - num > 1)
			{
				uint num2 = (num + j) / 2;
				if (GetInt((int)num2).V.TtIsNil())
				{
					j = num2;
				}
				else
				{
					num = num2;
				}
			}
			return (int)num;
		}
	}
}
