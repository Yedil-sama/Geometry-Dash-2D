using Core;

namespace Game.Zones
{
	public class LoseZone : Zone
	{
		protected override void Activate()
		{
			GameEventBus.NotifyPlayerDeath();
		}
	}
}
