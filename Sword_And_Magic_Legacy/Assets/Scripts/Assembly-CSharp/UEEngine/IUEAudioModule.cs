using UnityEngine;

namespace UEEngine
{
	public interface IUEAudioModule
	{
		void PlayAudio();

		void StopAudio();

		void RemoveMusicOnDestory(GameObject obj);
	}
}
