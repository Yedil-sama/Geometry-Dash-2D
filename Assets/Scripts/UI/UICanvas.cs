using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	[RequireComponent(typeof(Canvas))]
	public abstract class UICanvas<T> : MonoBehaviour where T : UICanvas<T>
	{
		public static T Instance { get; private set; }

		[Header("UICanvas")]
		[SerializeField] private bool openOnStart = false;
		[SerializeField] protected Image background;
		protected Canvas canvas;

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				Destroy(gameObject);
				return;
			}

			Instance = (T)this;
			canvas = GetComponent<Canvas>();
		}

		protected virtual void Start() => Open(openOnStart);

		public virtual void Open(bool action)
		{
			canvas.enabled = action;
			if (background != null) background.enabled = action;
		}
	}
}
