using System.Text;

namespace OpensslLibrary.Core
{
	public class Version
	{
		public enum StatusType
		{
			Development = 0,
			Beta = 1,
			Release = 2
		}

		public enum Format
		{
			Text = 0,
			CompilerFlags = 2,
			BuildDate = 3,
			Platform = 4,
			BuildDirectory = 5
		}

		private uint raw;

		public static Version Library
		{
			get
			{
				return new Version(Native.SSLeay());
			}
		}

		public static Version Wrapper
		{
			get
			{
				return new Version(268435456u);
			}
		}

		public uint Major
		{
			get
			{
				return (raw & 0xF0000000u) >> 28;
			}
		}

		public uint Minor
		{
			get
			{
				return (raw & 0xFF00000) >> 20;
			}
		}

		public uint Fix
		{
			get
			{
				return (raw & 0xFF000) >> 12;
			}
		}

		public char Patch
		{
			get
			{
				uint num = (raw & 0xFF0) >> 4;
				byte b = Encoding.ASCII.GetBytes("a")[0];
				uint num2 = b + num;
				return Encoding.ASCII.GetString(new byte[1] { (byte)num2 })[0];
			}
		}

		public StatusType Status
		{
			get
			{
				switch (RawStatus)
				{
				case 0u:
					return StatusType.Development;
				case 15u:
					return StatusType.Release;
				default:
					return StatusType.Beta;
				}
			}
		}

		public uint Raw
		{
			get
			{
				return raw;
			}
		}

		public uint RawStatus
		{
			get
			{
				return raw & 0xF;
			}
		}

		public Version(uint raw)
		{
			this.raw = raw;
		}

		public override string ToString()
		{
			return string.Format("{0}.{1}.{2}{3} {4}", Major, Minor, Fix, Patch, Status);
		}

		public static string GetText(Format format)
		{
			return Native.SSLeay_version((int)format);
		}
	}
}
