using UnityEngine;

namespace Game.Players
{
	public class GroundChecker : MonoBehaviour
	{
		[SerializeField] private Transform groundCheckPoint;
		[SerializeField] private Vector2 groundCheckSize = new Vector2(0.2f, 0.1f);
		[SerializeField] private LayerMask groundLayer;

		public bool IsGrounded { get; private set; }

#if UNITY_EDITOR
		private void OnValidate()
		{
			if (groundCheckPoint == null)
				groundCheckPoint = transform;
		}
#endif

		private void Update()
		{
			UpdateGrounded();
		}

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			UpdateGrounded();
		}
#endif

		private void UpdateGrounded()
		{
			if (groundCheckPoint != null)
			{
				IsGrounded = Physics2D.OverlapBox(
					groundCheckPoint.position,
					groundCheckSize,
					0f,
					groundLayer
				);
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (groundCheckPoint != null)
			{
				Gizmos.color = IsGrounded ? Color.green : Color.red;
				Gizmos.DrawWireCube(groundCheckPoint.position, groundCheckSize);
			}
		}
	}
}
