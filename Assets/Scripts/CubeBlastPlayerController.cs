using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CubeBlast
{
    public class CubeBlastPlayerController : MonoBehaviour
    {
        [Header("Player")]
        [SerializeField]
        private GameObject playerGameObject;
        private bool _canMovePlayer;
        private Camera _camera;

        [Header("Player Info")]
        [SerializeField]
        private CubeBlastBlockInfo playerBlockInfo;

        [Header("Input")]
        [SerializeField]
        private InputAction dragInputAction;
        private Vector3 _currentPointerPosition;

        private readonly int[] _nearestPoints = { -2, -1, 0, 1, 2 };

        private CubeBlastGameMode _cubeBlastGameMode;

        private Vector3 CheckDownPosition => playerGameObject.transform.position - Vector3.up;
        private Vector3 CheckUpPosition => playerGameObject.transform.position + Vector3.up;

        private readonly ShakeSettings _playerBlockShake = new(new Vector3(0f, 0f, 10f), 0.2f);
        private readonly ShakeSettings _playerBlockPunch = new(Vector3.one * -0.1f, 0.2f);
        private Tween _playerBlockPunchTween;

        private void Start()
        {
            _cubeBlastGameMode = FindAnyObjectByType<CubeBlastGameMode>();
            if (_cubeBlastGameMode)
            {
                _cubeBlastGameMode.OnGameplayStarted += OnStartGameplay;
                _cubeBlastGameMode.OnGameplayEnded += OnEndGameplay;
                _cubeBlastGameMode.OnGameplayPaused += OnPauseGameplay;
                _cubeBlastGameMode.OnGameplayResumed += OnResumeGameplay;

                _cubeBlastGameMode.OnSetPlayerBlockInfo += SetPlayerBlockInfo;
                _cubeBlastGameMode.OnRowBlockHit += OnHitRowBlock;

                _camera = _cubeBlastGameMode.mainCamera;
            }
            else
            {
                Debug.LogError("Cube Blast Game Mode not found!!");
            }

            dragInputAction.performed += ctx => _currentPointerPosition = ctx.ReadValue<Vector2>();

            SetPlayerPosition();
        }

        private void OnDestroy()
        {
            if (!_cubeBlastGameMode) return;

            _cubeBlastGameMode.OnGameplayStarted -= OnStartGameplay;
            _cubeBlastGameMode.OnGameplayEnded -= OnEndGameplay;
            _cubeBlastGameMode.OnGameplayPaused -= OnPauseGameplay;
            _cubeBlastGameMode.OnGameplayResumed -= OnResumeGameplay;

            _cubeBlastGameMode.OnSetPlayerBlockInfo -= SetPlayerBlockInfo;
            _cubeBlastGameMode.OnRowBlockHit -= OnHitRowBlock;
        }

        private void OnStartGameplay()
        {
            dragInputAction.Enable();
            // _canMovePlayer = true;
            SetPlayerPosition();
            MovePlayerToPosition(1f, 0.2f);
        }

        private void OnEndGameplay()
        {
            dragInputAction.Disable();
            _canMovePlayer = false;
            SetPlayerPosition();
        }

        private void OnPauseGameplay()
        {
            _canMovePlayer = false;
        }

        private void OnResumeGameplay()
        {
            _canMovePlayer = true;
        }

        private void Update()
        {
            if (!_canMovePlayer) return;

            _currentPointerPosition.z += _camera.WorldToScreenPoint(playerGameObject.transform.position).z;
            Vector3 pos = _camera.ScreenToWorldPoint(_currentPointerPosition);
            pos.x = Mathf.Clamp(pos.x, -2f, 2f);
            playerGameObject.transform.position = new Vector3(GetClosestPosition(pos.x), playerGameObject.transform.position.y, playerGameObject.transform.position.z);
        }

        private void FixedUpdate()
        {
            if (!_canMovePlayer) return;
            
            _cubeBlastGameMode.ComboMultiplier = playerGameObject.transform.position.y switch
            {
                > 4f => 0,
                > 3f => 1,
                > 2f => 2,
                > 1f => 3,
                > 0f => 4,
                > -1f => 5,
                > -2f => 6,
                > -3f => 7,
                > -4f => 8,
                > -5f => 9,
                > -6f => 10,
                _ => 0
            };

            var endHitRay = Physics2D.Raycast(playerGameObject.transform.position, Vector2.up, 1f, _cubeBlastGameMode.endLayerMask);
            if (endHitRay.collider)
            {
                _cubeBlastGameMode.OnEndGameplay();
            }

            var blockHitRay = Physics2D.Raycast(playerGameObject.transform.position, Vector2.down, 1f, _cubeBlastGameMode.blockLayerMask);
            if (!blockHitRay.collider) return;
            if (!blockHitRay.collider.TryGetComponent<CubeBlastTileBlock>(out var block)) return;
            if (block.GetColorID() == playerBlockInfo.colorID)
            {
                _canMovePlayer = false;
                block.OnTileBlockHit?.Invoke();
                Debug.DrawRay(playerGameObject.transform.position, Vector3.down, Color.yellow);
            }
            else
            {
                Debug.DrawRay(playerGameObject.transform.position, Vector3.down, Color.white);
            }
        }

        private void SetPlayerBlockInfo(int colorID, Color color)
        {
            playerBlockInfo.colorID = colorID;
            playerBlockInfo.spriteRenderer.color = color;
            Tween.ShakeLocalRotation(playerGameObject.transform, _playerBlockShake);
        }

        private void OnHitRowBlock()
        {
            float yPos = playerGameObject.transform.localPosition.y - 1f;
            MovePlayerToPosition(yPos, 0.15f);

            if (!_playerBlockPunchTween.isAlive) _playerBlockPunchTween = Tween.PunchScale(playerGameObject.transform, _playerBlockPunch);
        }

        private void MovePlayerToPosition(float endValue, float duration = 0.1f)
        {
            OnPauseGameplay();
            Tween.LocalPositionY(playerGameObject.transform, endValue, duration, Ease.OutBounce).OnComplete(OnResumeGameplay);
        }

        private void SetPlayerPosition()
        {
            playerGameObject.transform.localPosition = new Vector3(0f, 6f, 0f);
        }

        private float GetClosestPosition(float xValue)
        {
            float closest = float.MaxValue;
            float minDiff = float.MaxValue;

            foreach (var point in _nearestPoints)
            {
                var diff = Mathf.Abs(point - xValue);
                if (!(minDiff > diff)) continue;

                minDiff = diff;
                closest = point;
            }

            return closest;
        }

        private void OnDrawGizmos()
        {
            var hitCollider = Physics2D.OverlapCircle(CheckDownPosition, 0.1f);
            if (!hitCollider) Gizmos.color = Color.white;
            else
            {
                if (hitCollider.TryGetComponent<CubeBlastTileBlock>(out var tileBlock))
                {
                    Gizmos.color = tileBlock.GetColorID() == playerBlockInfo.colorID ? Color.black : Color.deepPink;
                }
            }

            Gizmos.DrawSphere(CheckDownPosition, 0.1f);


            var endCollider = Physics2D.OverlapCircle(CheckUpPosition, 0.1f);
            Gizmos.color = !endCollider ? Color.white : Color.red;
            Gizmos.DrawSphere(CheckUpPosition, 0.1f);
        }
    }
}