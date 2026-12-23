using System;
using System.Text;
using OpensslLibrary.Core;
using OpensslLibrary.Crypto;

namespace OpensslLibrary.X509
{
	public class X509Name : BaseValueType, IComparable<X509Name>, IStackable
	{
		public string OneLine
		{
			get
			{
				return Native.PtrToStringAnsi(Native.X509_NAME_oneline(ptr, null, 0), true);
			}
		}

		public string Common
		{
			get
			{
				return GetTextByName("CN");
			}
			set
			{
				AddEntryByName("CN", value);
			}
		}

		public string Country
		{
			get
			{
				return GetTextByName("C");
			}
			set
			{
				AddEntryByName("C", value);
			}
		}

		public string Locality
		{
			get
			{
				return GetTextByName("L");
			}
			set
			{
				AddEntryByName("L", value);
			}
		}

		public string StateOrProvince
		{
			get
			{
				return GetTextByName("ST");
			}
			set
			{
				AddEntryByName("ST", value);
			}
		}

		public string Organization
		{
			get
			{
				return GetTextByName("O");
			}
			set
			{
				AddEntryByName("O", value);
			}
		}

		public string OrganizationUnit
		{
			get
			{
				return GetTextByName("OU");
			}
			set
			{
				AddEntryByName("OU", value);
			}
		}

		public string Given
		{
			get
			{
				return GetTextByName("G");
			}
			set
			{
				AddEntryByName("G", value);
			}
		}

		public string Surname
		{
			get
			{
				return GetTextByName("S");
			}
			set
			{
				AddEntryByName("S", value);
			}
		}

		public string Initials
		{
			get
			{
				return GetTextByName("I");
			}
			set
			{
				AddEntryByName("I", value);
			}
		}

		public string UniqueIdentifier
		{
			get
			{
				return GetTextByName("UID");
			}
			set
			{
				AddEntryByName("UID", value);
			}
		}

		public string SerialNumber
		{
			get
			{
				return GetTextByName("SN");
			}
			set
			{
				AddEntryByName("SN", value);
			}
		}

		public string Title
		{
			get
			{
				return GetTextByName("T");
			}
			set
			{
				AddEntryByName("T", value);
			}
		}

		public string Description
		{
			get
			{
				return GetTextByName("D");
			}
			set
			{
				AddEntryByName("D", value);
			}
		}

		public string X509
		{
			get
			{
				return GetTextByName("X509");
			}
			set
			{
				AddEntryByName("X509", value);
			}
		}

		public int Count
		{
			get
			{
				return Native.X509_NAME_entry_count(ptr);
			}
		}

		public string this[string name]
		{
			get
			{
				return GetTextByName(name);
			}
			set
			{
				AddEntryByName(name, value);
			}
		}

		public string this[int index]
		{
			get
			{
				return null;
			}
		}

		internal X509Name(IntPtr ptr, bool owner)
			: base(ptr, owner)
		{
		}

		public X509Name()
			: base(Native.ExpectNonNull(Native.X509_NAME_new()), true)
		{
		}

		public X509Name(X509Name rhs)
			: base(Native.ExpectNonNull(Native.X509_NAME_dup(rhs.ptr)), true)
		{
		}

		internal X509Name(IStack stack, IntPtr ptr)
			: base(ptr, true)
		{
		}

		public X509Name(string str)
			: this()
		{
			if (str.IndexOf('/') == -1 && str.IndexOf('=') == -1)
			{
				Common = str;
				return;
			}
			string[] array = str.Split('/');
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!(text == string.Empty))
				{
					string[] array3 = text.Split('=');
					string name = array3[0];
					string value = array3[1];
					AddEntryByName(name, value);
				}
			}
		}

		public static implicit operator X509Name(string value)
		{
			return new X509Name(value);
		}

		public void AddEntryByName(string name, string value)
		{
			AddEntryByNid(Native.TextToNID(name), value);
		}

		public void AddEntryByNid(int nid, string value)
		{
			byte[] bytes = Encoding.ASCII.GetBytes(value);
			Native.ExpectSuccess(Native.X509_NAME_add_entry_by_NID(ptr, nid, 4097, bytes, bytes.Length, -1, 0));
		}

		public string GetTextByNid(int nid)
		{
			if (GetIndexByNid(nid, -1) == -1)
			{
				return null;
			}
			byte[] array = new byte[1024];
			int num = Native.X509_NAME_get_text_by_NID(ptr, nid, array, array.Length);
			if (num <= 0)
			{
				throw new OpenSslException();
			}
			return Encoding.ASCII.GetString(array, 0, num);
		}

		public string GetTextByName(string name)
		{
			return GetTextByNid(Native.TextToNID(name));
		}

		public int GetIndexByNid(int nid, int lastpos)
		{
			int num = Native.X509_NAME_get_index_by_NID(ptr, nid, lastpos);
			if (num == lastpos)
			{
				return lastpos;
			}
			if (num < 0)
			{
				throw new OpenSslException();
			}
			return num;
		}

		public int IndexOf(string name, int lastpos)
		{
			return GetIndexByNid(Native.TextToNID(name), lastpos);
		}

		public int IndexOf(string name)
		{
			return IndexOf(name, -1);
		}

		public bool Contains(string name)
		{
			return IndexOf(name) >= 0;
		}

		public ArraySegment<byte> Digest(MessageDigest type, int cbSize)
		{
			byte[] array = new byte[cbSize];
			uint len = (uint)cbSize;
			Native.ExpectSuccess(Native.X509_NAME_digest(ptr, type.Handle, array, ref len));
			return new ArraySegment<byte>(array, 0, (int)len);
		}

		public override void Print(BIO bio)
		{
			int num = Native.X509_NAME_print_ex(bio.Handle, Handle, 0, 66335u);
			if (num <= 0)
			{
				throw new OpenSslException();
			}
		}

		protected override void OnDispose()
		{
			Native.X509_NAME_free(ptr);
		}

		internal override IntPtr DuplicateHandle()
		{
			return Native.X509_NAME_dup(ptr);
		}

		public override bool Equals(object rhs)
		{
			X509Name x509Name = rhs as X509Name;
			if (x509Name == null)
			{
				return false;
			}
			return CompareTo(x509Name) == 0;
		}

		public override int GetHashCode()
		{
			return ToString().GetHashCode();
		}

		public int CompareTo(X509Name other)
		{
			return Native.X509_NAME_cmp(ptr, other.ptr);
		}
	}
}
