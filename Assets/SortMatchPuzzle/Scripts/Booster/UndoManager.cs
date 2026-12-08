using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SortMatchPuzzle
{
    public class UndoManager 
    {
        public static List<Move> _moves = new();
        public static event Action OnMoveChange;
       
        public static void AddMoveToList(BlockController first, BlockController second, int transferBlocks, int colorIndex)
        {
            var move = new Move(first, second, transferBlocks, colorIndex);
            _moves.Add(move);
            OnMoveChange?.Invoke();
            MoveToJson();
        }

        public static int UndoLastMove()
        {
            if(_moves.Count == 0)return 0;

            var lastMove = _moves.Last();
            _moves.Remove(lastMove);

            lastMove.UndoNewMove();
            if (_moves.Count == 0)
            {
                OnMoveChange?.Invoke();
            }
            return _moves.Count;
        }
        public static void UpdateMoves(List<Move> moves){

           _moves = moves;
            OnMoveChange?.Invoke();
        }
        public static void ResetUndoActions()
        {
            _moves.Clear();
             OnMoveChange?.Invoke();
        }
        private static void MoveToJson()
        {
            JsonManager.SaveUndoMovesToJson(_moves);
        }
    }
}