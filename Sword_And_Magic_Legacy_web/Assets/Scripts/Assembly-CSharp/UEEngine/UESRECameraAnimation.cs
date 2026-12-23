using System.Collections.Generic;

namespace UEEngine
{
	public class UESRECameraAnimation : UEScnRegionEvent
	{
		public List<string> LstAnimation { get; set; }

		public int RelateObjID { get; set; }

		public bool HideElsePlayer { get; set; }

		public UESRECameraAnimation()
			: base(REGION_EVENT_TYPE.EVENT_CAMERA_ANIMATION)
		{
			LstAnimation = new List<string>();
		}

		public override void CloneData(UEScnRegionEvent data)
		{
			base.CloneData(data);
			UESRECameraAnimation uESRECameraAnimation = data as UESRECameraAnimation;
			if (uESRECameraAnimation != null)
			{
				LstAnimation.Clear();
				for (int i = 0; i < uESRECameraAnimation.LstAnimation.Count; i++)
				{
					LstAnimation.Add(string.Copy(uESRECameraAnimation.LstAnimation[i]));
				}
				RelateObjID = uESRECameraAnimation.RelateObjID;
				HideElsePlayer = uESRECameraAnimation.HideElsePlayer;
			}
		}

		public override bool Load(UEBinaryFile fs, uint version)
		{
			if (!base.Load(fs, version))
			{
				return false;
			}
			int num = fs.Reader.ReadInt32();
			LstAnimation.Clear();
			for (int i = 0; i < num; i++)
			{
				LstAnimation.Add(EditSLBinary.LoadString(fs));
			}
			RelateObjID = fs.Reader.ReadInt32();
			if (version >= 6)
			{
				HideElsePlayer = EditSLBinary.LoadBool(fs);
			}
			return true;
		}

		public override bool Save(UEBinaryFile fs)
		{
			if (!base.Save(fs))
			{
				return false;
			}
			int count = LstAnimation.Count;
			fs.Writer.Write(count);
			for (int i = 0; i < count; i++)
			{
				EditSLBinary.SaveString(fs, LstAnimation[i]);
			}
			fs.Writer.Write(RelateObjID);
			EditSLBinary.SaveBool(fs, HideElsePlayer);
			return true;
		}
	}
}
