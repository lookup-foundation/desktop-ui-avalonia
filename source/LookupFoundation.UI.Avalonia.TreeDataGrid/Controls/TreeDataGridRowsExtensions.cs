using TreeDataGrid.Abstractions;
using TreeDataGrid.Controls.A.Models.TreeDataGrid;
using IModelIndexableRow = TreeDataGrid.Abstractions.Models.IModelIndexableRow;

namespace LookupFoundation.UI.Avalonia.Controls;

/// <summary>
///     Provides extension methods for <see cref="ITreeDataGridRows" /> to find the parents of a row.
/// </summary>
/// <remarks>
///     A parent is directly above its descendants, in a sorted tree too: a branch is one block of the list.
/// </remarks>
internal static class TreeDataGridRowsExtensions
{
    extension(ITreeDataGridRows rows)
    {
        /// <summary>
        ///     Gets the number of parents above the specified row.
        /// </summary>
        /// <param name="rowIndex">The index of the row in the list.</param>
        /// <returns>The number of parents, 0 for a row of the first level.</returns>
        public int GetDepth(int rowIndex)
        {
            return Math.Max(rows.GetPath(rowIndex).Count - 1, val2: 0);
        }

        /// <summary>
        ///     Determines whether the specified row is inside a branch.
        /// </summary>
        /// <param name="branchIndex">The index of the row at the top of the branch.</param>
        /// <param name="rowIndex">The index of the row to check.</param>
        /// <returns><see langword="true" /> if the row is a descendant of the row at the top of the branch; otherwise, <see langword="false" />.</returns>
        public bool IsInBranch(int branchIndex, int rowIndex)
        {
            return rowIndex < rows.Count && rows.GetPath(branchIndex).IsAncestorOf(rows.GetPath(rowIndex));
        }

        /// <summary>
        ///     Finds the row of a level whose branch contains the specified row.
        /// </summary>
        /// <param name="rowIndex">The index of the row.</param>
        /// <param name="depth">The number of parents above the row to find, not greater than the depth of the row.</param>
        /// <returns>The index of the parent, or the index of the row itself if it has the specified depth.</returns>
        /// <remarks>
        ///     A binary search finds the parent in a list of any length: only the rows from the parent down to the specified row have the same start of the path.
        /// </remarks>
        public int FindBranch(int rowIndex, int depth)
        {
            var path = rows.GetPath(rowIndex);
            var first = 0;
            var last = rowIndex;

            while (first < last)
            {
                var middle = first + (last - first) / 2;
                if (HasSameStart(rows.GetPath(middle), path, depth))
                {
                    last = middle;
                }
                else
                {
                    first = middle + 1;
                }
            }

            return first;
        }

        private IndexPath GetPath(int rowIndex)
        {
            return rows[rowIndex] is IModelIndexableRow row ? row.ModelIndexPath : default;
        }
    }

    private static bool HasSameStart(IndexPath path, IndexPath other, int depth)
    {
        if (path.Count <= depth)
        {
            return false;
        }

        for (var level = 0; level <= depth; level++)
        {
            if (path[level] != other[level])
            {
                return false;
            }
        }

        return true;
    }
}
