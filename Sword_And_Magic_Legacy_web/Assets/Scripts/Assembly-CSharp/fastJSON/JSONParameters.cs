using System.Collections.Generic;
using UEEngine;

namespace fastJSON
{
	public sealed class JSONParameters
	{
		public bool EnableAnonymousTypes;

		public List<UEEditorFieldTypes> IgnoreAttributes = new List<UEEditorFieldTypes> { UEEditorFieldTypes.UnEditable };

		public bool IgnoreCaseOnDeserialize;

		public bool KVStyleStringDictionary;

		public bool ParametricConstructorOverride;

		public bool SerializeNullValues = true;

		public bool ShowReadOnlyProperties;

		public bool UseEscapedUnicode = true;

		public bool UseExtensions = true;

		public bool UseFastGuid = true;

		public bool UseOptimizedDatasetSchema = true;

		public bool UseUTCDateTime = true;

		public bool UseValuesOfEnums;

		public bool UsingGlobalTypes = true;

		public void FixValues()
		{
			if (!UseExtensions)
			{
				UsingGlobalTypes = false;
			}
			if (EnableAnonymousTypes)
			{
				ShowReadOnlyProperties = true;
			}
		}
	}
}
