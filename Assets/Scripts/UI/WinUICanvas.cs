using Core;
using UnityEngine;

namespace UI
{
	public class WinUICanvas : UICanvas<WinUICanvas>
	{
		[SerializeField] private SceneLoader sceneLoader;
		public void OnNextLevelButtonClick() => sceneLoader.LoadScene(Constants.MAIN_MENU);
	}
}
