using Core;
using UnityEngine;

namespace Game.Players
{
	[RequireComponent(typeof(Rigidbody2D))]
	public class PlayerMovement : MonoBehaviour
	{
		[Header("Movement Settings")]
		[SerializeField] private float moveSpeed = 5f;
		[SerializeField] private float jumpForce = 10f;

		[Header("References")]
		[SerializeField] private GroundChecker groundChecker;

		private Rigidbody2D rb;

		private void Awake()
		{
			rb = GetComponent<Rigidbody2D>();
		}

		private void OnEnable()
		{
			GameEventBus.OnJump += HandleJump;
		}

		private void OnDisable()
		{
			GameEventBus.OnJump -= HandleJump;
		}

		public void Tick()
		{
		}

		private void FixedUpdate()
		{
			AutoRun();
		}

		private void AutoRun()
		{
			rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
		}

		private void HandleJump()
		{
			if (!groundChecker.IsGrounded) return;

			rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
			rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
		}
	}
}
