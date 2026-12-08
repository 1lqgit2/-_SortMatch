using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class BlockLockController : MonoBehaviour
    {
        [SerializeField]
        private int index;
        public int Index => index;

        [SerializeField]
        private SpriteRenderer lockBox;

        [SerializeField]
        private SpriteRenderer lockSprite;

        [Header("Goal Box")]
        [SerializeField]
        private Transform goalBoxContainer;

        [SerializeField]
        private GoalBoxPrefab goalBoxPrefab;

        [Header("Partical")]
        [SerializeField]
        private ParticleSystem lockParticle;

        [SerializeField]
        private ParticleSystem boxPartsParticles;

        [SerializeField]
        private ParticleSystem dustParticle;

        [SerializeField]
        private Transform batch1;
        [SerializeField]
        private Transform batch2;
        [SerializeField]
        private Transform batch3;
        [SerializeField]
        private Transform batch4;

        private List<GoalBoxPrefab> goalBoxes = new();

        public void OnColorMatched(BlockData blockData, int colorIndex, int matchCount)
        {
            IReadOnlyList<TotalObjective> objectives = blockData.LockedObjectives;
            int pendingCheckAnimations = 0;

            for (int i = 0; i < objectives.Count; i++)
            {
                var obj = objectives[i];

                if (obj.objective == colorIndex && obj.count > 0)
                {
                    obj.count -= matchCount;
                    if (obj.count < 0) obj.count = 0;

                    if (obj.count == 0)
                    {
                        if (AllObjectivesCleared(objectives))
                        {
                            blockData.SetLocked(false);
                        }
                        pendingCheckAnimations++;

                        // Capture local copy for closure
                        int capturedIndex = i;

                        goalBoxes[capturedIndex].UpdateCount(
                            0,
                            () =>
                            {
                                pendingCheckAnimations--;
                                if (pendingCheckAnimations == 0 && AllObjectivesCleared(objectives))
                                {
                                    GameManager.LockScore--;
                                    UnlockSlot();
                                }
                            }
                        );
                    }
                    else
                    {
                        goalBoxes[i].UpdateCount(obj.count);
                    }
                }
            }
        }
      
        private bool AllObjectivesCleared(IReadOnlyList<TotalObjective> objectives)
        {
            foreach (var obj in objectives)
            {
                if (obj.count > 0) return false;
            }
            return true;
        }
        private void UnlockSlot()
        {
            lockBox.gameObject.SetActive(false);
            lockSprite.gameObject.SetActive(false);
            goalBoxContainer.gameObject.SetActive(false);

            AudioManager.Instance.PlaySFX(AudioManager.Instance.unlocked);
            lockParticle.Play();
            boxPartsParticles.Play();
            dustParticle.Play();
        }
        public void SetLockedObjectives(List<TotalObjective> objList)
        {
            foreach (Transform child in goalBoxContainer)
            {
                Destroy(child.gameObject);
            }
            goalBoxes.Clear();
            float verticalSpacing = 1f; // distance between each goal item
            for (int i = 0; i < objList.Count; i++)
            {
                TotalObjective objective = objList[i];

                // Instantiate prefab
                GoalBoxPrefab goalBox = Instantiate(goalBoxPrefab, goalBoxContainer);

                // Set position (Y increases downward in UI by default, so flip if needed)
                goalBox.transform.localPosition = new Vector3(0f, i * verticalSpacing, 0f);

                // Set data (pass index and count)
                goalBox.SetData(objective);
                goalBoxes.Add(goalBox);
            }
        }
        public void UpdateLockedObjectives(List<TotalObjective> objectives)
        {
            for (int i = 0; i < goalBoxes.Count; i++)
            {
                if (objectives[i].objective != goalBoxes[i].Index && objectives[i].count > 0)
                {
                    goalBoxes[i].UpdateRecolorObjective(objectives[i].objective);
                }
            }
        }
        public void SetLockBoxSize(Vector2 newSize)
        {
            float newHeight = newSize.y;

            lockBox.size = new Vector2(newSize.x, newHeight);

            SpreadLockParticles(batch1);
            SpreadLockParticles(batch2);
            SpreadLockParticles(batch3);
            SpreadLockParticles(batch4);

            UpdateDustParticleShape(newHeight);
        }
        private void UpdateDustParticleShape(float height)
        {
            if (dustParticle != null)
            {
                var shape = dustParticle.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.scale = new Vector3(shape.scale.x, shape.scale.y, height - 1);
            }
        }
        private void SpreadLockParticles(Transform parent)
        {
            if (parent == null || lockBox == null) return;

            float height = lockBox.size.y;
            List<Transform> pieces = new();
            foreach (Transform child in parent)
                pieces.Add(child);

            // Optional: Shuffle the order randomly
            for (int i = 0; i < pieces.Count; i++)
            {
                Transform temp = pieces[i];
                int randomIndex = Random.Range(i, pieces.Count);
                pieces[i] = pieces[randomIndex];
                pieces[randomIndex] = temp;
            }

            float step = height / (pieces.Count + 1);
            float startY = -height / 2f + step;

            for (int i = 0; i < pieces.Count; i++)
            {
                Vector3 pos = pieces[i].localPosition;
                pos.y = startY + i * step;
                pieces[i].localPosition = pos;
            }
        }
    }
}
