using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Pool;

namespace CubeBlast
{
    [DefaultExecutionOrder(-5)]
    public class CubeBlastGameMode : MonoBehaviour
    {
        [Header("References")]
        public Camera mainCamera;

        [Header("Game Info")]
        private int _currentScore;

        [Header("Layer Masks")]
        public LayerMask blockLayerMask;
        public LayerMask endLayerMask;

        [Header("Block Info")]
        [SerializeField]
        private Color[] blockColors;

        [Header("Row Blocks")]
        [SerializeField]
        private CubeBlastRowBlocks rowBlockPrefab;
        [SerializeField]
        private Transform rowBlockSpawnPoint;
        [SerializeField]
        private Transform rowBlockStartPoint;
        [SerializeField]
        private Transform scrollParent;
        public int ComboMultiplier { get; set; }

        private float _currentYValue;
        private readonly WaitForSeconds _waitForGetRowBlock = new(0.1f);
        private bool _isScrolling;
        private const float ScrollSpeed = 0.001f;
        private readonly int[] _numbersArray = { 0, 1, 2, 3, 4 };
        private int _firstCenterColorID = -1;

        public IObjectPool<CubeBlastRowBlocks> RowBlockPool;

        public event Action OnGameplayStarted;
        public event Action OnGameplayPaused;
        public event Action OnGameplayResumed;
        public event Action OnGameplayEnded;

        public event Action<int, Color> OnSetPlayerBlockInfo;
        public event Action OnRowBlockHit;

        public event Action<int> OnScoreChanged;

        private void Start()
        {
            ResetAllValues();
            RowBlockPool = new ObjectPool<CubeBlastRowBlocks>(CreateRowBlocks, OnGetRowBlock, OnReleaseRowBlock, maxSize: 15);
        }

        public void OnStartGameplay()
        {
            ResetAllValues();

            int i = 0;
            while (i < 10)
            {
                SpawnRowBlock();
                i++;
            }

            SetPlayerBlockInfo(true);
            OnGameplayStarted?.Invoke();
        }

        public void OnPauseGameplay()
        {
            SetTimeScale(0f);
            OnGameplayPaused?.Invoke();
        }

        public void OnResumeGameplay()
        {
            SetTimeScale(1f);
            OnGameplayResumed?.Invoke();
        }

        public void OnEndGameplay()
        {
            ResetAllValues();
            OnGameplayEnded?.Invoke();
        }

        private void SetTimeScale(float value)
        {
            Time.timeScale = value;
        }

        public Color GetColorFromColorID(int colorID)
        {
            return blockColors[colorID];
        }

        private void ResetAllValues()
        {
            _currentScore = 0;

            _firstCenterColorID = -1;
            _isScrolling = false;
            scrollParent.localPosition = Vector3.zero;

            _currentYValue = 0f;
            _currentScore = 0;
            ComboMultiplier = 0;
        }

        #region Row Block Pool Functions

        private CubeBlastRowBlocks CreateRowBlocks()
        {
            var rowBlock = Instantiate(rowBlockPrefab, rowBlockSpawnPoint);
            rowBlock.gameObject.name = "Row Block";
            rowBlock.SetUpRowBlocks(this);
            return rowBlock;
        }

        private void OnGetRowBlock(CubeBlastRowBlocks rowBlock)
        {
            rowBlock.gameObject.SetActive(true);
            rowBlock.OnGetRowBlock();
        }

        private void OnReleaseRowBlock(CubeBlastRowBlocks rowBlock)
        {
            rowBlock.transform.SetParent(rowBlockSpawnPoint, false);
            rowBlock.gameObject.SetActive(false);
            rowBlock.OnReleaseRowBlock();
        }

        private void SpawnRowBlock()
        {
            ShuffleNumberArray();
            if (_firstCenterColorID == -1) _firstCenterColorID = _numbersArray[2];

            RowBlockPool.Get(out var rowBlock);
            rowBlock.transform.SetParent(rowBlockStartPoint, false);
            rowBlock.transform.localPosition = new Vector3(0f, _currentYValue, 0f);
            _currentYValue--;
            rowBlock.SetUpTileBlocks(_numbersArray);

            return;

            void ShuffleNumberArray()
            {
                System.Random random = new System.Random();
                int n = _numbersArray.Length;
                while (n > 1)
                {
                    n--;
                    int k = random.Next(n + 1);
                    (_numbersArray[k], _numbersArray[n]) = (_numbersArray[n], _numbersArray[k]);
                }
            }
        }

        public void OnTileBlockHit()
        {
            _currentScore++;
            OnScoreChanged?.Invoke(_currentScore);

            if (_currentScore > 1)
            {
                if (!_isScrolling)
                {
                    _isScrolling = true;
                    StartCoroutine(StartScrolling());
                }
            }

            if (_currentScore % 10 == 0) SetPlayerBlockInfo();
            OnRowBlockHit?.Invoke();

            StartCoroutine(GetRowBlock());
            return;

            IEnumerator StartScrolling()
            {
                float yPos = 0f;

                while (_isScrolling)
                {
                    yPos += ScrollSpeed + ScrollSpeed * ComboMultiplier;
                    scrollParent.localPosition = new Vector3(0f, yPos, 0f);
                    yield return null;
                }
            }

            IEnumerator GetRowBlock()
            {
                yield return _waitForGetRowBlock;
                SpawnRowBlock();
            }
        }

        private void SetPlayerBlockInfo(bool isFirstTime = false)
        {
            var allNumbers = _numbersArray.ToList();
            if (isFirstTime) allNumbers.Remove(_firstCenterColorID);

            int colorID = UnityEngine.Random.Range(0, allNumbers.Count);
            colorID = allNumbers[colorID];

            OnSetPlayerBlockInfo?.Invoke(colorID, blockColors[colorID]);
        }

        #endregion
    }
}