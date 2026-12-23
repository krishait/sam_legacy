using System;
using System.Text;
using OpensslLibrary.Core;

namespace OpensslLibrary.X509
{
	public class Configuration : Base
	{
		private Configuration()
			: base(Native.NCONF_new(IntPtr.Zero), true)
		{
		}

		public Configuration(string filename)
			: this()
		{
			Load(filename);
		}

		public void Load(string filename)
		{
			int eline = 0;
			Native.ExpectSuccess(Native.NCONF_load(ptr, filename, ref eline));
		}

		public void ApplyExtensions(string section, X509Certificate issuer, X509Certificate subject, X509Request request)
		{
			using (X509V3Context x509V3Context = new X509V3Context(issuer, subject, request))
			{
				x509V3Context.SetConfiguration(this);
				Native.ExpectSuccess(Native.X509V3_EXT_add_nconf(ptr, x509V3Context.Handle, Encoding.ASCII.GetBytes(section), subject.Handle));
			}
		}

		protected override void OnDispose()
		{
			Native.NCONF_free(ptr);
		}
	}
}
