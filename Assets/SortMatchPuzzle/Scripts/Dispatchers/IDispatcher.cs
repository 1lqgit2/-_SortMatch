
using System;

namespace SortMatchPuzzle
{
    public interface IDispatcher
    {
        void Invoke(Action fn);
    }
}