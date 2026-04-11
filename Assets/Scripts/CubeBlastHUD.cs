using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CubeBlast
{
    public class CubeBlastHUD : MonoBehaviour
    {
        [Header("Main Menu")]
        [SerializeField]
        private Canvas mainMenuCanvas;
        [SerializeField]
        private Button mainMenuPlayButton;
        [SerializeField]
        private Button mainMenuQuitButton;

        [Header("Game")]
        [SerializeField]
        private Canvas gameCanvas;
        [SerializeField]
        private TMP_Text gameScoreText;

        [Header("Pause Panel")]
        [SerializeField]
        private CanvasGroup gamePanelCanvasGroup;
        [SerializeField]
        private CanvasGroup gamePauseCanvasGroup;
        [SerializeField]
        private Button gamePauseButton;
        [SerializeField]
        private Button gameResumeButton;
        [SerializeField]
        private Button gameQuitButton;

        [Header("Game Over")]
        [SerializeField]
        private Canvas gameOverCanvas;
        [SerializeField]
        private TMP_Text gameOverScoreText;
        [SerializeField]
        private GameObject gameOverNewHighScoreObject;
        [SerializeField]
        private Button gameOverReplayButton;
        [SerializeField]
        private Button gameOverQuitButton;

        private CubeBlastGameInstance _cubeBlastGameInstance;
        private CubeBlastGameMode _cubeBlastGameMode;

        private void Start()
        {
            _cubeBlastGameInstance = CubeBlastGameInstance.Instance;
            _cubeBlastGameMode = FindAnyObjectByType<CubeBlastGameMode>();

            _cubeBlastGameMode.OnGameplayEnded += OnEndGameplay;
            _cubeBlastGameMode.OnScoreChanged += SetCurrentScore;

            mainMenuPlayButton.onClick.AddListener(OnClickPlayButton);
            mainMenuQuitButton.onClick.AddListener(OnClickQuitButton);

            gamePauseButton.onClick.AddListener(OnClickGamePauseButton);
            gameResumeButton.onClick.AddListener(OnClickGameResumeButton);
            gameQuitButton.onClick.AddListener(OnClickQuitButton);

            gameOverReplayButton.onClick.AddListener(OnClickGameOverReplayButton);
            gameOverQuitButton.onClick.AddListener(OnClickQuitButton);

            SetCanvasState(mainMenuCanvas, true);
            SetCanvasState(gameCanvas, false);
            SetCanvasState(gameOverCanvas, false);

            SetCanvasGroup(gamePanelCanvasGroup, 1, true);
            SetCanvasGroup(gamePauseCanvasGroup, 0, false);
        }

        private void OnClickPlayButton()
        {
            SetCanvasState(gameCanvas, true);
            SetCanvasState(mainMenuCanvas, false);

            _cubeBlastGameMode.OnStartGameplay();
        }

        private void OnClickQuitButton()
        {
            _cubeBlastGameInstance.OnGameQuit();
        }

        private void OnClickGamePauseButton()
        {
            SetCanvasGroup(gamePauseCanvasGroup, 1, true);

            _cubeBlastGameMode.OnPauseGameplay();
        }

        private void OnClickGameResumeButton()
        {
            SetCanvasGroup(gamePauseCanvasGroup, 0, false);

            _cubeBlastGameMode.OnResumeGameplay();
        }

        private void OnEndGameplay()
        {
            SetCanvasState(gameOverCanvas, true);
            SetCanvasState(gameCanvas, false);
        }

        private void OnClickGameOverReplayButton()
        {
            SetCanvasState(gameOverCanvas, false);
            SetCanvasState(gameCanvas, true);
            
            _cubeBlastGameMode.OnStartGameplay();
        }

        private void SetCurrentScore(int newScore)
        {
            gameScoreText.text = newScore.ToString();
            gameOverScoreText.text = newScore.ToString();
        }

        private void SetCanvasState(Canvas canvas, bool value)
        {
            canvas.enabled = value;
        }

        private void SetCanvasGroup(CanvasGroup canvasGroup, int alphaValue, bool bBlockRaycast)
        {
            canvasGroup.alpha = alphaValue;
            canvasGroup.blocksRaycasts = bBlockRaycast;
        }
    }
}