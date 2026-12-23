using System;

namespace UEEngine
{
	[AttributeUsage(AttributeTargets.All)]
	public class UEDisplayNameAttribute : Attribute
	{
		private string _displayName;

		public static readonly UEDisplayNameAttribute Default = new UEDisplayNameAttribute();

		public virtual string GDisplayName
		{
			get
			{
				return GDisplayNameValue;
			}
		}

		protected string GDisplayNameValue
		{
			get
			{
				return _displayName;
			}
			set
			{
				_displayName = value;
			}
		}

		public UEDisplayNameAttribute()
			: this(string.Empty)
		{
		}

		public UEDisplayNameAttribute(string displayName)
		{
			_displayName = displayName;
		}

		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			UEDisplayNameAttribute uEDisplayNameAttribute = obj as UEDisplayNameAttribute;
			return uEDisplayNameAttribute != null && uEDisplayNameAttribute.GDisplayName == GDisplayName;
		}

		public override int GetHashCode()
		{
			return GDisplayName.GetHashCode();
		}

		public override bool IsDefaultAttribute()
		{
			return Equals(Default);
		}
	}
}
