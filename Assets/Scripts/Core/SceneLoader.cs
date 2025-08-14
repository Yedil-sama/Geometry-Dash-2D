using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core
{
	public interface ISceneLoader
	{
		void LoadScene(string name);
		void LoadScene(int index);
		void ReloadCurrentScene();
	}

	public class SceneLoader : MonoBehaviour, ISceneLoader
	{
		public void LoadScene(string name) => SceneManager.LoadScene(name);

		public void LoadScene(int index)
		{
			if (index < 0 || index >= SceneManager.sceneCountInBuildSettings)
			{
				Debug.LogError($"Scene index '{index}' is out of range.");
				return;
			}

			SceneManager.LoadScene(index);
		}

		public void ReloadCurrentScene()
		{
			Scene current = SceneManager.GetActiveScene();
			SceneManager.LoadScene(current.buildIndex);
		}
	}
}
