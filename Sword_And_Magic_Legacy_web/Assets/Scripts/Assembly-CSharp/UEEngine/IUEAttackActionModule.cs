namespace UEEngine
{
	public interface IUEAttackActionModule
	{
		void Update();

		IUEAttackAction AddAttackAction(string name);

		void PlayAttackAction(int guid);

		void StopAttackAction(int guid);

		void RemoveAttackAction(int guid);

		void Destroy();
	}
}
