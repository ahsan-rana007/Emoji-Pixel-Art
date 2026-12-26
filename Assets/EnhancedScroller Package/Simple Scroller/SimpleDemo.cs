using UnityEngine;
using EnhancedUI;
using EnhancedUI.EnhancedScroller;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

namespace EnhancedScrollerDemos.SuperSimpleDemo
{
    /// <summary>
    /// Set up our demo script as a delegate for the scroller by inheriting from the IEnhancedScrollerDelegate interface
    /// 
    /// EnhancedScroller delegates will handle telling the scroller:
    ///  - How many cells it should allocate room for (GetNumberOfCells)
    ///  - What each cell size is (GetCellSize)
    ///  - What the cell at a given index should be (GetCell)
    /// </summary>
    public class SimpleDemo : MonoBehaviour, IEnhancedScrollerDelegate
    {

        /// <summary>
        /// This is our scroller we will be a delegate for
        /// </summary>
        public EnhancedScroller scroller;

        /// <summary>
        /// This will be the prefab of each cell in our scroller. Note that you can use more
        /// than one kind of cell, but this example just has the one type.
        /// </summary>
        public EnhancedScrollerCellView cellViewPrefab;

        /// <summary>
        /// Be sure to set up your references to the scroller after the Awake function. The 
        /// scroller does some internal configuration in its own Awake function. If you need to
        /// do this in the Awake function, you can set up the script order through the Unity editor.
        /// In this case, be sure to set the EnhancedScroller's script before your delegate.
        /// 
        /// In this example, we are calling our initializations in the delegate's Start function,
        /// but it could have been done later, perhaps in the Update function.
        /// </summary>
        /// 


        void Start()
        {
            scroller.cellViewVisibilityChanged = CellViewVisibilityChanged;
            scroller.cellViewWillRecycle = CellViewWillRecycle;


            GetComponent<ListManager>().loadingBarPanel.SetActive(false);
            // tell the scroller that this script will be its delegate
            scroller.Delegate = this;
            loadData();
        }
        public void loadData()
        {
            GlobalValues.requiredNumberofRow();
            scroller.ReloadData();
        }

        #region EnhancedScroller Handlers

        /// <summary>
        /// This tells the scroller the number of cells that should have room allocated. This should be the length of your data array.
        /// </summary>
        /// <param name="scroller">The scroller that is requesting the data size</param>
        /// <returns>The number of cells</returns>
        public int GetNumberOfCells(EnhancedScroller scroller)
        {
            return GlobalValues.numberofRows;
        }

        public float GetCellViewSize(EnhancedScroller scroller, int dataIndex)
        {
            return (155);
        }

        public EnhancedScrollerCellView GetCellView(EnhancedScroller scroller, int dataIndex, int cellIndex)
        {
            // first, we get a cell from the scroller by passing a prefab.
            // if the scroller finds one it can recycle it will do so, otherwise
            // it will create a new cell.
            CellView cellView = scroller.GetCellView(cellViewPrefab) as CellView;

            // set the name of the game object to the cell's data index.
            // this is optional, but it helps up debug the objects in 
            // the scene hierarchy.
            cellView.name = "Row " + dataIndex.ToString();

            // return the cell to the scroller
            return cellView;
        }

        /// <summary>
        /// This handler will be called any time a cell view is shown or hidden
        /// </summary>
        /// <param name="cellView">The cell view that was shown or hidden</param>
        private void CellViewVisibilityChanged(EnhancedScrollerCellView cellView)
        {
            // cast the cell view to our custom view
            CellView view = cellView as CellView;

            // if the cell is active, we set its data,
            // otherwise we will clear the image back to
            // its default state

            if (cellView.active)
            {
                if (GlobalValues.myWork)
                {
                    view.myWork(cellView.dataIndex);
                }
                else
                {
                    if (GlobalValues.currentCategory == GlobalValues.categories.Length)
                    {
                        view.SetAds(cellView.dataIndex);
                    }
                    else
                    {

                        view.SetData(cellView.dataIndex);
                    }
                }
            }
            else
            {
                view.ClearImage();
            }

        }

        /// <summary>
        /// Tells the cell view that it is about to be recycled
        /// </summary>
        /// <param name="cellView">Cell view.</param>
        private void CellViewWillRecycle(EnhancedScrollerCellView cellView)
        {
            (cellView as CellView).WillRecycle();

        }

        #endregion
    }
}
