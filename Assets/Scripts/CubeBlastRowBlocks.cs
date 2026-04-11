using UnityEngine;

namespace CubeBlast
{
    public class CubeBlastRowBlocks : MonoBehaviour
    {
        [Header("Tile Blocks")]
        [SerializeField]
        private CubeBlastTileBlock[] tileBlocks;

        private CubeBlastGameMode _cubeBlastGameMode;

        public void SetUpRowBlocks(CubeBlastGameMode cubeBlastGameMode)
        {
            _cubeBlastGameMode = cubeBlastGameMode;
        }

        public void SetUpTileBlocks(int[] colorIDs)
        {
            for (int i = 0; i < tileBlocks.Length; i++)
            {
                var tileBlock = tileBlocks[i];
                tileBlock.SetUpTileBlockInfo(colorIDs[i], _cubeBlastGameMode.GetColorFromColorID(colorIDs[i]));
                tileBlock.SetColliderState(true);
                tileBlock.OnTileBlockHit += OnHitTileBlock;
            }
        }

        public void OnGetRowBlock()
        {
            _cubeBlastGameMode.OnGameplayEnded += StopRowBlocks;
        }

        public void OnReleaseRowBlock()
        {
            _cubeBlastGameMode.OnGameplayEnded -= StopRowBlocks;
        }

        private void OnHitTileBlock()
        {
            StopRowBlocks();
            _cubeBlastGameMode.OnTileBlockHit();
        }

        private void StopRowBlocks()
        {
            foreach (var tileBlock in tileBlocks)
            {
                tileBlock.SetColliderState(false);
                tileBlock.OnTileBlockHit -= OnHitTileBlock;
            }

            _cubeBlastGameMode.RowBlockPool.Release(this);
        }
    }
}