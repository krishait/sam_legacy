using UnityEngine;

namespace UEEngine
{
	public interface IUEActorEntity : IUEEntity
	{
		bool ClientDetour { get; set; }

		float MoveSpeed { get; set; }

		void PlayAudio(string name, bool bLoop, int userType);

		int PlayAttackActionByName(UEActionParam param);

		void RemoveAttackAction(int guid);

		bool StopActionByName(string name);

		bool PlayAction(UEActionParam param);

		bool QueueAction(UEActionParam param);

		void StopChannelAction(UEAnimationLayer layer);

		void StopAudio(string name);

		void Dissolve(DissolveType type, Color color, uint time = 2500u);

		bool IntersectRay(UERayTrace traceInfo, out float hitDist);

		bool LoadModel(string name);

		void AddModelSkin(string name, SkinModelType type);

		bool AddEntityAttacher(string hanger, UEEntity entity, string hh, string cc);

		bool AddObjectAttacher(string hanger, string file, string hh, string cc);

		IUEEntity GetAttacher(string hanger);

		void RemoveAttacher(string hanger);

		void ChangeAttacherHangPoint(string hanger, string newhh, string newcc);

		Transform GetModelTransform(string name);

		Transform GetNearestBJHangPoint(Vector3 curPos);

		bool IsAnimationPlaying(string name = "");

		void OutLight(Color color, bool benable = true);
	}
}
