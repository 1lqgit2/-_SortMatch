
using UnityEngine;
using System.Collections;
using DG.Tweening;

namespace SortMatchPuzzle
{
    public class BlockStackController : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField]
        private int index;
        public int Index => index;

        [SerializeField]
        private SpriteRenderer blockSprite;
        public SpriteRenderer BlockSprite => blockSprite;

        [SerializeField]
        private SpriteRenderer invisibleImage;

        [Header("Block Match Partical")]
        [SerializeField]
        private ParticleSystem matchParticle;

        [SerializeField]
        private ParticleSystem p1;
        [SerializeField]
        private ParticleSystem p1Shadow;
        [SerializeField]
        private ParticleSystem p2;
        [SerializeField]
        private ParticleSystem p2Shadow;
        [SerializeField]
        private ParticleSystem p3;
        [SerializeField]
        private ParticleSystem p3Shadow;

        [Header("Recolor Partical")]
        [SerializeField]
        private ParticleSystem recolorParticle;

        [SerializeField]
        private ParticleSystem recolorP1;

        [SerializeField]
        private ParticleSystem recolorP2;

        private bool isInvisible = false;
        public bool IsInvisible => isInvisible;

        public Vector3 OriginalPosition { get; set; }
        public BlockAnimationSpeedUp BlockAnimationSpeedUp { get; private set; }
        private GameManager _gm;
        private ColorPalette.ColorData colorData;

        private void Awake()
        {
            BlockAnimationSpeedUp = GetComponent<BlockAnimationSpeedUp>();
            _gm = GameManager.Instance;
        }
       
        // Set the container from outside
        public void SetDestroyedContainer(Transform container)
        {
            transform.SetParent(container);
        }
        public void SetInvisible(bool setValue)
        {
            isInvisible = setValue;
            if (setValue)
            {
                invisibleImage.color = new Color(invisibleImage.color.r, invisibleImage.color.g, invisibleImage.color.b, 1f);
                blockSprite.color = new Color(blockSprite.color.r, blockSprite.color.g, blockSprite.color.b, 0f);
            }
            else
            {
                blockSprite.color = new Color(blockSprite.color.r, blockSprite.color.g, blockSprite.color.b, 1f);
                invisibleImage.DOFade(0f, 0.1f);
            }
        }
        public void SetData(int i)
        {
            colorData = _gm.CurrentColorPalette.colorDataList[i];
            index = i;
            BlockSprite.sprite = colorData.blockSprite;
            SetBlockMatchPartical();
            SetRecolorPartical();
        }
        private void SetBlockMatchPartical()
        {
            SetStartFrame(p1);
            SetStartFrame(p2);
            SetStartFrame(p3);
            SetStartFrame(p1Shadow);
            SetStartFrame(p2Shadow);
            SetStartFrame(p3Shadow);
        }
        private void SetStartFrame(ParticleSystem particle)
        {
            var textureSheetAnimation = particle.textureSheetAnimation;

            int totalFrames = textureSheetAnimation.numTilesX * textureSheetAnimation.numTilesY; // Total frames in the sprite sheet

            if (totalFrames > 0)
            {
                // Convert to a normalized value between 0.0 and 1.0
                float normalizedStartFrame = (float)colorData.startFrame / (totalFrames - 1); // Subtract 1 because frames are zero-indexed

                // Set the start frame
                textureSheetAnimation.startFrame = new ParticleSystem.MinMaxCurve(normalizedStartFrame);
            }
        }
      
        public void SetRecolorPartical()
        {
            var p1 = recolorP1.main;
            p1.startColor = colorData.color1; // Set color1

            // Access the second child particle system
            var p2 = recolorP2.main;
            p2.startColor = colorData.color1; // Set color2

            // Set the main matchParticle color to color2
            var matchMain = recolorParticle.main;
            matchMain.startColor = colorData.color1;
        }
        public void PlayMatchPartical()
        {
            matchParticle.Play();

            StartCoroutine(DestroyAfterParticle());
        }
        private IEnumerator DestroyAfterParticle()
        {
            // Wait for the particle system to finish playing
            while (matchParticle.isPlaying)
            {
                yield return null; // Wait until the next frame
            }
            gameObject.SetActive(false);
        }
        public void PlayRecolorPartical()
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.recolor);
            recolorParticle.Play();
        }
    }
}
