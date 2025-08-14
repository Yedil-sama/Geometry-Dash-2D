using UnityEngine;

namespace Game
{
	[RequireComponent(typeof(Camera))]
	public class CameraFollow : MonoBehaviour
	{
		[SerializeField] private Rigidbody2D targetRb;

		[Header("Follow Sensitivity")]
		[SerializeField] private float followSensitivityX = 5f;
		[SerializeField] private float followSensitivityY = 5f;

		[Header("Return Sensitivity")]
		[SerializeField] private float returnSensitivityX = 8f;
		[SerializeField] private float returnSensitivityY = 8f;

		[SerializeField] private Vector3 offset;

		private void FixedUpdate()
		{
			if (targetRb == null)
				return;

			Vector3 desiredPosition = new Vector3(
				targetRb.position.x + offset.x,
				targetRb.position.y + offset.y,
				transform.position.z
			);

			float currentX = transform.position.x;
			float currentY = transform.position.y;

			float sensitivityX = Mathf.Abs(desiredPosition.x - currentX) > 0.01f
				? (desiredPosition.x > currentX ? followSensitivityX : returnSensitivityX)
				: followSensitivityX;

			float sensitivityY = Mathf.Abs(desiredPosition.y - currentY) > 0.01f
				? (desiredPosition.y > currentY ? followSensitivityY : returnSensitivityY)
				: followSensitivityY;

			float lerpX = Mathf.Lerp(currentX, desiredPosition.x, Time.fixedDeltaTime * sensitivityX);
			float lerpY = Mathf.Lerp(currentY, desiredPosition.y, Time.fixedDeltaTime * sensitivityY);

			transform.position = new Vector3(lerpX, lerpY, desiredPosition.z);
		}

		public void SetTarget(Rigidbody2D newTargetRb) => targetRb = newTargetRb;
	}
}
