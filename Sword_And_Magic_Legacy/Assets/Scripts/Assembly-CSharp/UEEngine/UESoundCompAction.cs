namespace UEEngine
{
	public class UESoundCompAction : UEActionBase
	{
		public UESoundCompAction()
			: base(UEActionType.ActionSound)
		{
		}

		internal override bool BeginAction()
		{
			if (!base.BeginAction())
			{
				return false;
			}
			UEActorEntity uEActorEntity = base.Entity as UEActorEntity;
			UEActionSoundCompData data = GetData<UEActionSoundCompData>();
			if (uEActorEntity == null || data == null)
			{
				return false;
			}
			UEAudioParam uEAudioParam = null;
			uEAudioParam = ((!data.Loop) ? UEEngineRoot.SoundMan.PlaySoundByType(data.SoundPath, UE_SOUND_TYPE.SOUND_ACTION, base.Entity.Position) : UEEngineRoot.SoundMan.PlayMusic(data.SoundPath));
			if (uEAudioParam != null)
			{
				uEAudioParam.Volume = data.Volume;
				uEAudioParam.Pitch = data.Pitch;
				uEAudioParam.Level3D = (data.Is3DLevel ? 1 : 0);
			}
			base.Enable = false;
			return true;
		}

		internal override void OnDestroy()
		{
			base.OnDestroy();
			UEActionSoundCompData data = GetData<UEActionSoundCompData>();
			if (data != null && data.Loop && UEEngineRoot.SoundMan != null)
			{
				UEEngineRoot.SoundMan.StopMusic(data.SoundPath);
			}
		}
	}
}
