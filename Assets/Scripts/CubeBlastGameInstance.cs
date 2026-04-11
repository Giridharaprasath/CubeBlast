using UnityEngine;

namespace CubeBlast
{
    [DefaultExecutionOrder(-10)]
    public class CubeBlastGameInstance : MonoBehaviour
    {
        public static CubeBlastGameInstance Instance { get; private set; }

        private void Awake()
        {
            if (Instance is null) Instance = this;
            else Destroy(gameObject);

            Application.targetFrameRate = 90;
        }

        public void OnGameQuit()
        {
#if UNITY_EDITOR
            if (Application.isPlaying) UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}