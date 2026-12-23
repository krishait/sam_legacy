namespace UEEngine
{
	public interface IUEAttackAction
	{
		void AddTarget(long targetid);

		void AddEmitter(long castid);

		void Stop();

		void Update();

		void Replay();
	}
}
