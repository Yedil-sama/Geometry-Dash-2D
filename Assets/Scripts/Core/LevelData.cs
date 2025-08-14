using UnityEngine;

namespace Core
{
	[CreateAssetMenu(fileName = "NewLevelData", menuName = "Scriptable Objects/Level Data")]
	public class LevelData : ScriptableObject
	{
		public string levelName;
		public LevelDifficulty difficulty;
		[Range(0f, 1f)] public float record;
		public string sceneName;
	}
}
