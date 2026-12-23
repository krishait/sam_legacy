namespace OpensslLibrary.X509
{
	public class X509V3ExtensionValue
	{
		private bool critical;

		private string value;

		private string name;

		public string Name
		{
			get
			{
				return name;
			}
		}

		public bool IsCritical
		{
			get
			{
				return critical;
			}
		}

		public string Value
		{
			get
			{
				return value;
			}
		}

		public X509V3ExtensionValue(string name, bool critical, string value)
		{
			this.name = name;
			this.critical = critical;
			this.value = value;
		}
	}
}
