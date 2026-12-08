

using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace SortMatchPuzzle
{
    public class ActionController : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public BlockController FirstBlock;
        public BlockController SecondBlock;
        private CancellationTokenSource _selectionCancellationTokenSource;

        public Camera _camera;
        private async void Update()
        {
            if ((Mouse.current?.leftButton.wasPressedThisFrame == true) || (Touchscreen.current?.primaryTouch.press.wasPressedThisFrame == true))
            {

                if (GameManager.GameMode == GameMode.Pause) return;

                if (GameManager.MovesGoalScore > 0 && GameManager.MovesScore == 0) return;

                if (EventSystem.current.IsPointerOverGameObject())
                {
                    GameObject selected = EventSystem.current.currentSelectedGameObject;

                    // Skip Devtool buttons
                    if (selected != null && !selected.CompareTag("IgnoreBlockCancel"))
                    {
                        if (FirstBlock != null && SecondBlock == null)
                        {
                            FirstBlock.OnSelectionCanceled();
                            FirstBlock = null;
                        }
                    }

                    //if (FirstBlock != null && SecondBlock == null && EventSystem.current.currentSelectedGameObject != null)
                    //{
                    //    FirstBlock.OnSelectionCanceled();
                    //    FirstBlock = null;
                    //}
                }

                Ray ray = GetRay();
                RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity);

                if (hit.collider == null) return;


                if (!hit.collider.TryGetComponent(out BlockController BlockController)) return;
                if (GameManager.GameMode == GameMode.Recolor || GameManager.GameMode == GameMode.Undo) return;
                if (GameManager.GameMode == GameMode.Shuffle)
                {
                    if (GameManager.BlockSortOrderList.Contains(BlockController)) return;

                    BoosterController.ApplyToElement(BlockController);

                    FirstBlock = BlockController;

                    FirstBlock = null;

                    return;
                }
               
                if (FirstBlock == null)
                {
                    if (BlockController.BlockData.NumberOfTotalBlocks == 0 || BlockController.BlockData.IsLocked == true) return;

                    // Cancel any ongoing selection
                    _selectionCancellationTokenSource?.Cancel();
                    _selectionCancellationTokenSource = new CancellationTokenSource();
                    var token = _selectionCancellationTokenSource.Token;

                    if (BlockController.BlockAnimationController.BlockIsLocked)
                    {
                        try
                        {
                            await BlockController.BlockAnimationSpeedUp.SpeedUpActions(BlockController.BlockData);

                            while (BlockController.BlockAnimationController.BlockIsLocked)
                            {
                                token.ThrowIfCancellationRequested();
                                await Task.Yield(); // Wait next frame until unlocked
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            // Handle cancellation (e.g., log, clean up)
                            Debug.Log("cancel catch");
                            return;
                        }
                    }

                    FirstBlock = BlockController;
                    FirstBlock.OnSelection();
                }
                else
                {
                    if ((FirstBlock == BlockController) ||
                        (BlockController.BlockData.NumberOfTotalBlocks == BlockController.BlockData.BlockLimit) ||
                         BlockController.BlockData.IsLocked == true
                        )

                    {
                        FirstBlock.OnSelectionCanceled();
                        FirstBlock = null;
                        SecondBlock = null;
                    }
                    else
                    {

                        if (BlockController.BlockData.TopColorIndex != FirstBlock.BlockData.TopColorIndex && BlockController.BlockData.NumberOfTotalBlocks != 0)
                        {
                            FirstBlock.OnSelectionCanceled();

                            if (BlockController.BlockData.NumberOfTotalBlocks == 0) return;
                            FirstBlock = BlockController;
                            FirstBlock.OnSelection();

                            return;
                        }

                        SecondBlock = BlockController;

                        FirstBlock.StartBlockTransfer(SecondBlock);

                        FirstBlock = null;
                        SecondBlock = null;

                    }
                }
            }
        }
        private Ray GetRay()
        {
            Vector2 screenPos = Vector2.zero;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
            {
                screenPos = Touchscreen.current.primaryTouch.position.ReadValue();
            }
            else if (Mouse.current != null)
            {
                screenPos = Mouse.current.position.ReadValue();
            }
            return _camera.ScreenPointToRay(screenPos);
        }
    }
}