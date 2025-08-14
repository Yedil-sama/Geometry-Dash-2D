using Core;
using UnityEngine;

namespace Game.Players
{
	[RequireComponent(typeof(Collider2D), typeof(Rigidbody2D), typeof(PlayerMovement))]
	public class Player : MonoBehaviour
	{
		[Header("Stuck Detection")]
		[SerializeField] private float minForwardSpeed = 0.1f;
		[SerializeField] private float stuckTimeThreshold = 0.5f;

		private float stuckTimer;
		private Rigidbody2D rb;
		private PlayerMovement movement;

		private void Awake()
		{
			movement = GetComponent<PlayerMovement>();
			rb = GetComponent<Rigidbody2D>();
		}

		private void Update()
		{
			movement.Tick();
			CheckStuck();
		}

		private void CheckStuck()
		{
			if (Mathf.Abs(rb.linearVelocity.x) < minForwardSpeed)
			{
				stuckTimer += Time.deltaTime;
				if (stuckTimer >= stuckTimeThreshold)
				{
					Die();
				}
			}
			else
			{
				stuckTimer = 0;
			}
		}

		private void Die() => GameEventBus.NotifyPlayerDeath();
	}
}
