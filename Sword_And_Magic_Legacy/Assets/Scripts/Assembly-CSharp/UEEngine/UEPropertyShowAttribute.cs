using System;

namespace UEEngine
{
	[AttributeUsage(AttributeTargets.All)]
	public class UEPropertyShowAttribute : Attribute
	{
		private UEPropertyShowType _display = UEPropertyShowType.ReadWrite;

		public static readonly UEDisplayNameAttribute Default = new UEDisplayNameAttribute();

		public virtual UEPropertyShowType Display
		{
			get
			{
				return _display;
			}
		}

		public UEPropertyShowAttribute()
		{
		}

		public UEPropertyShowAttribute(UEPropertyShowType displayName)
		{
			_display = displayName;
		}
	}
}
