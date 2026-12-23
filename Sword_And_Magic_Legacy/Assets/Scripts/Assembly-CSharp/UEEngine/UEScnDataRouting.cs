using UnityEngine;

namespace UEEngine
{
	public class UEScnDataRouting : UEScnData
	{
		public Vector3 Position { get; set; }

		public UEScnDataRouting()
			: base(ScnDataType.SDT_ROUTING)
		{
		}

		public override void CloneData(UEScnData data)
		{
			base.CloneData(data);
			UEScnDataRouting uEScnDataRouting = data as UEScnDataRouting;
			if (uEScnDataRouting != null)
			{
				Position = uEScnDataRouting.Position;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (base.Load(fs, version))
			{
				return false;
			}
			Position = EditSLBinary.LoadVector3(fs);
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (base.Save(fs))
			{
				return false;
			}
			EditSLBinary.SaveVector3(fs, Position);
			return true;
		}
	}
}
