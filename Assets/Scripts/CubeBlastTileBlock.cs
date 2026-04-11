using System;
using UnityEngine;

namespace CubeBlast
{
    public class CubeBlastTileBlock : MonoBehaviour
    {
        [Header("Tile Block")]
        [SerializeField]
        private Collider2D boxCollider;
        [SerializeField]
        private CubeBlastBlockInfo blockInfo;

        public Action OnTileBlockHit;

        public void SetUpTileBlockInfo(int colorID, Color color)
        {
            blockInfo.colorID = colorID;
            blockInfo.spriteRenderer.color = color;
        }

        public int GetColorID() => blockInfo.colorID;

        public void SetColliderState(bool value) => boxCollider.enabled = value;
    }
}