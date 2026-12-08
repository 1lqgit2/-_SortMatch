using UnityEngine;

namespace SortMatchPuzzle
{
    public class SkinItemsGrid : MonoBehaviour
    {
        [SerializeField] private Transform contentParent; // The GridLayoutGroup holder
        [SerializeField] private SkinItem backgroundItemPrefab;

        public void Init()
        {
            foreach (Transform child in contentParent)
            {
                Destroy(child.gameObject);
            }


            var skins = SkinController.Instance.BackgroundSkinDatabase.skins;

            foreach (var skin in skins)
            {
                SkinItem item = Instantiate(backgroundItemPrefab, contentParent);
                bool isSelected = SkinController.Instance.SelectedSkinBackgroundId == skin.id;
                item.Init(skin, isSelected);
            }
        }
    }
}
