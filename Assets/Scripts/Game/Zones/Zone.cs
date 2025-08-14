using Game.Players;
using UnityEngine;

namespace Game.Zones
{
	[RequireComponent(typeof(Collider2D))]
	public abstract class Zone : MonoBehaviour
	{
		private Collider2D hitbox;
		private void Awake()
		{
			hitbox = GetComponent<Collider2D>();

			hitbox.isTrigger = true;
		}

		private void OnTriggerStay2D(Collider2D other)
		{
			if (other != this && other.TryGetComponent(out Player player))
			{
				if (CanActivate())
					Activate();
			}
		}

		protected virtual bool CanActivate() => true;

		protected abstract void Activate();
	}
}
