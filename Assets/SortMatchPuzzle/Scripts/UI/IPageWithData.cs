using UnityEngine;
namespace SortMatchPuzzle
{
    public interface IPageWithData<TData>
    {
        void SetData(TData data);
    }
}