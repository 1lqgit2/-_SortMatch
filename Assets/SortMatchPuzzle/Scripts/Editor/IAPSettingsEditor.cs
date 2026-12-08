using UnityEditor;

namespace SortMatchPuzzle
{
 
    [CustomEditor(typeof(IAPItemHolder))]
    public class IAPItemHolderEditor : Editor
    {
        private Editor[] rewardEditors;

        public override void OnInspectorGUI()
        {
            // Draw default inspector for IAPItemHolder
            base.OnInspectorGUI();

            IAPItemHolder iapItemHolder = (IAPItemHolder)target;

            // Get the protected rewards array from base class using reflection
            var rewardsField = typeof(RewardsHolder).GetField("rewards", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (rewardsField == null)
                return;

            Reward[] rewards = rewardsField.GetValue(iapItemHolder) as Reward[];
            if (rewards == null || rewards.Length == 0)
                return;

            EditorGUILayout.Space(15);
            EditorGUILayout.LabelField("Reward Settings", EditorStyles.boldLabel);

            // Cache editors array
            if (rewardEditors == null || rewardEditors.Length != rewards.Length)
                rewardEditors = new Editor[rewards.Length];

            for (int i = 0; i < rewards.Length; i++)
            {
                if (rewards[i] == null)
                    continue;

                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField($"Reward {i + 1} ({rewards[i].GetType().Name})", EditorStyles.miniBoldLabel);

                if (rewardEditors[i] == null)
                    Editor.CreateCachedEditor(rewards[i], null, ref rewardEditors[i]);

                if (rewardEditors[i] != null)
                {
                    EditorGUI.BeginChangeCheck();
                    rewardEditors[i].OnInspectorGUI();
                    if (EditorGUI.EndChangeCheck())
                        EditorUtility.SetDirty(rewards[i]);
                }
            }
        }
    }


}