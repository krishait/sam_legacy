namespace OpensslLibrary.Core
{
	public class Asn1Object
	{
		private struct asn1_object_st
		{
			public string sn;

			public string ln;

			public int nid;

			public int length;

			public byte[] data;

			public int flags;
		}

		private int nid;

		public int NID
		{
			get
			{
				return nid;
			}
		}

		public string ShortName
		{
			get
			{
				return Native.OBJ_nid2sn(nid);
			}
		}

		public string LongName
		{
			get
			{
				return Native.OBJ_nid2ln(nid);
			}
		}

		public Asn1Object(int nid)
		{
			this.nid = nid;
		}

		public Asn1Object(string sn)
		{
			nid = Native.OBJ_sn2nid(sn);
		}

		public static Asn1Object FromShortName(string sn)
		{
			return new Asn1Object(sn);
		}

		public static Asn1Object FromLongName(string sn)
		{
			return new Asn1Object(Native.OBJ_ln2nid(sn));
		}

		public override bool Equals(object obj)
		{
			Asn1Object asn1Object = obj as Asn1Object;
			if (asn1Object == null)
			{
				return false;
			}
			return nid == asn1Object.nid;
		}

		public override int GetHashCode()
		{
			return nid;
		}
	}
}
