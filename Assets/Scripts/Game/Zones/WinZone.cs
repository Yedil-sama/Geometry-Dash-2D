using Core;
using UI;

namespace Game.Zones
{
	public class WinZone : Zone
	{
		protected override void Activate()
		{
			GameEventBus.NotifyLevelCompleted();
		}

		protected override bool CanActivate() => GameUICanvas.Instance.GetProgress() >= 0.99f;
	}
}
