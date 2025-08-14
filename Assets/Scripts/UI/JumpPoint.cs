using Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI
{
	public class JumpPoint : MonoBehaviour, IPointerClickHandler
	{
		public void OnPointerClick(PointerEventData eventData)
		{
			GameEventBus.NotifyJump();
		}
	}
}
