using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class CameraScaler : MonoBehaviour
    {
        [SerializeField] float minWidth = 6;

        private void Awake()
        {
            Camera camera = GetComponent<Camera>();

            if (!camera.orthographic) return;

            float width = camera.aspect * camera.orthographicSize;

            if (width < minWidth)
            {
                camera.orthographicSize *= minWidth / width;
            }
        }
    }
}