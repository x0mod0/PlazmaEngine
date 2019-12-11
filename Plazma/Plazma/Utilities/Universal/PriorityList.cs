using Plazma.Utilities.MathUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    /// <summary>
    /// PriorityList is a list that sorts elements of type T according to a given priority.
    /// Each priority can be treated as a group and can have multiple instances of type T.
    /// </summary>
    public class PriorityList<T>: IEnumerable<T>, IEnumerable
    {
        public enum SortType { Ascending=1, Descending }

        #region Fields and Constructor

        SortedDictionary<int, List<T>> data;
        List<int> priorities;


        /// <summary>
        /// How elements should be sorted (default descending).
        /// </summary>
        public SortType Sorting = SortType.Descending;


        public PriorityList()
        {
            data = new SortedDictionary<int, List<T>>();
            priorities = new List<int>();
        }

        #endregion

        #region Get / Clear functions

        /// <summary>
        /// Returns all elements with a given priority.
        /// </summary>
        /// <param name="priority">The value of the priority</param>
        public List<T> GetElements(int priority)
        {
            if (!priorities.Contains(priority))
                return null;

            return data[priority];
        }

        /// <summary>
        /// Returns the first found priority (according to the selected sorting)
        /// </summary>
        /// <param name="element">The element to look for</param>
        /// <returns>The method returns the value of the priority where the provided element resides;
        /// If no element was found, null is returned.</returns>
        public int? GetFirstPriorityOf(T element)
        {

            foreach (int i in priorities)
            {
                if (HasElement(i, element))
                    return i;
            }

            return null;
        }

        /// <summary>
        /// Returns all priorities of the provided element.
        /// </summary>
        /// <param name="element">The element to look for</param>
        /// <returns>The method returns a list of found priorities</returns>
        public List<int> GetPrioritiesOf(T element)
        {
            List<int> tmp = new List<int>();

            foreach (int i in priorities)
            {
                if (HasElement(i, element))
                    tmp.Add(i);
            }

            return tmp;
        }

        /// <summary>
        /// Returns the list of all stored priorities.
        /// </summary>
        public List<int> GetAllPriorities()
        {
            SortPriorities();
            return priorities;
        }

        /// <summary>
        /// Removes all the data from the priority list.
        /// </summary>
        public void ClearAll()
        {
            foreach (int pri in priorities)
                data[pri].Clear();
            data.Clear();
            priorities.Clear();
        }

        #endregion

        #region Adding/Removing Functions

        /// <summary>
        /// Adds a new element with priority 0.
        /// </summary>
        /// <param name="element">The element to add</param>
        public void Add(T element)
        {
            Add(0, element);
        }

        /// <summary>
        /// Adds new elements with priority 0
        /// </summary>
        /// <param name="elements">The new elements to add</param>
        public void Add(params T[] elements)
        {
            foreach (T el in elements)
                Add(0, el);
        }

        /// <summary>
        /// Adds a new element with given priority.
        /// </summary>
        /// <param name="element">The new element to be added</param>
        /// <param name="priority">The value of the priority</param>
        public void Add(int priority, T element)
        {
            if (element == null)
                return;

            if (!priorities.Contains(priority))
            {
                priorities.Add(priority);
                data.Add(priority, new List<T>());
                SortPriorities();
            }

            List<T> lst = data[priority];
            if (lst!=null && !lst.Contains(element))
                lst.Add(element);
        }

        /// <summary>
        /// Adds new elements with a given priority.
        /// </summary>
        /// <param name="priority">The value of the priority</param>
        /// <param name="elements">The elements to add</param>
        public void Add(int priority, params T[] elements)
        {
            foreach (T item in elements)
                Add(priority, item);
        }

        /// <summary>
        /// Removes the element at a given priority.
        /// </summary>
        /// <param name="element">The element to be removed</param>
        /// <param name="priority">The value of the priority</param>
        /// <returns>The method returns true if the element was found and removed; false otherwise.</returns>
        public bool Remove(int priority,T element)
        {
            if (element==null || !priorities.Contains(priority))
                return false;

            List<T> ls = data[priority];
            if (ls!=null && ls.Contains(element))
            {
                ls.Remove(element);

                // If no element remaining, remove the priority from database
                if (ls.Count==0)
                {
                    data.Remove(priority);
                    priorities.Remove(priority);
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Removes all elements with a given priority.
        /// </summary>
        /// <param name="priority">The value of the priority</param>
        /// <returns>The method returns true if the priority was found and removed; false otherwise</returns>
        public bool RemovePriority(int priority)
        {
            if (!priorities.Contains(priority))
                return false;

            data.Remove(priority);
            priorities.Remove(priority);

            return true;
        }

        #endregion

        #region Change/Merge/Copy priority functions

        /// <summary>
        /// Changes the priority of the elements to a new one, if the new one does not already exist.
        /// </summary>
        /// <param name="oldPriority">The elements with the priority to be changed</param>
        /// <param name="newPriority">The new priority (must be a new unused value)</param>
        /// <returns>The method returns true if the new priority doesn't exist and the the change is successfull; false otherwise</returns>
        public bool ChangePriority(int oldPriority, int newPriority)
        {
            if (oldPriority==newPriority || !priorities.Contains(oldPriority) || priorities.Contains(newPriority))
                return false;

            data.Add(newPriority, new List<T>(data[oldPriority]));
            data.Remove(oldPriority);
            priorities.Remove(oldPriority);
            priorities.Add(newPriority);
            SortPriorities();

            return true;
        }

        /// <summary>
        /// Changes the priority of an element to a new one.
        /// </summary>
        /// <param name="oldPriority">The old priority of the element</param>
        /// <param name="newPriority">The new priority of the element</param>
        /// <param name="element">The element to change to</param>
        /// <returns></returns>
        public bool ChangePriority(int oldPriority, int newPriority, T element)
        {
            if (oldPriority == newPriority || !priorities.Contains(oldPriority) || element == null)
                return false;

            List<T> lop = data[oldPriority];
            if (lop!=null && lop.Contains(element))
            {
                Remove(oldPriority, element);
                Add(newPriority, element);

                return true;
            }

            return false;
        }

        /// <summary>
        /// Merges multiple priorities (at least two) into one new priority, if the new one doesn't already exist.
        /// </summary>
        /// <param name="newPriority">The new priority (must be a new, unused value)</param>
        /// <param name="priorities">The priorities to merge</param>
        /// <returns>The method returns true if all priorities are successfully merged into the new priority; false otherwise</returns>
        public bool MergePrioritiesIntoNew(int newPriority, params int[] priorit)
        {
            if ( (priorit.Length - Mathf.CountAppearances<int>(priorit,newPriority)<2 )
                || priorities.Contains(newPriority))
                return false;

            foreach (int i in priorit)
            {
                if (i == newPriority)
                    continue;
                var ls = GetElements(i);
                if (ls != null)
                    Add(newPriority, ls.ToArray());
                RemovePriority(i);
            }

            return true;
        }

        /// <summary>
        /// Merges multiple priorities into an existing priority.
        /// </summary>
        /// <param name="destinationPriority">The destination priority to be merged into.</param>
        /// <param name="priorit">The priorities to be merged</param>
        /// <returns>The method returns false if the destination priority does not exist; true otherwise</returns>
        public bool MergeIntoPriority(int destinationPriority, params int[] priorit)
        {
            if (!priorities.Contains(destinationPriority))
                return false;

            foreach (var i in priorit)
            {
                if (i == destinationPriority)
                    continue;
                var ls = GetElements(i);
                if (ls != null)
                    Add(destinationPriority, ls.ToArray());
                RemovePriority(i);
            }

            return true;
        }

        /// <summary>
        /// Copies all elements of old priority into a new one
        /// </summary>
        /// <param name="oldPriority">Priority to copy from</param>
        /// <param name="newPriority">Priority to copy to</param>
        /// <returns>The method returns false if the provided source priority doesn't exist; true otherwise</returns>
        public bool CopyPriority(int oldPriority, int newPriority)
        {
            if (!priorities.Contains(oldPriority))
                return false;

            if (!priorities.Contains(newPriority))
            {
                priorities.Add(newPriority);
                data.Add(newPriority, new List<T>());
                SortPriorities();
            }

            List<T> ls = data[oldPriority];
            if (ls != null)
                Add(newPriority, ls.ToArray());

            return true;
        }

        #endregion

        #region Checks

        /// <summary>
        /// Checks whether there a given priority exists.
        /// </summary>
        /// <param name="priority">The priority to check</param>
        /// <returns>True if the priority exists, otherwise false</returns>
        public bool HasPriority(int priority)
        {
            return priorities.Contains(priority);
        }

        /// <summary>
        /// Checks whether a priority contains a specific element
        /// </summary>
        /// <param name="priority">The priority to check</param>
        /// <param name="element">The element to check for</param>
        /// <returns>True if the element exists in the given priority; false otherwise</returns>
        public bool HasElement(int priority, T element)
        {
            if (!HasPriority(priority) || element == null)
                return false;

            var ls = data[priority];
            if (ls != null && ls.Contains(element))
                return true;
            return false;
        }

        /// <summary>
        /// Checks whether a specific element exists in any of the priorities
        /// </summary>
        /// <param name="element">The element to check</param>
        /// <returns>Returns true if element is found; false otherwise</returns>
        public bool HasElement(T element)
        {
            bool exists = false;

            foreach (int i in priorities)
            {
                if (exists = HasElement(i, element))
                    break;
            }

            return exists;
        }

        #endregion

        #region Other functions

        private void SortPriorities()
        {
            if (Sorting == SortType.Descending)
                priorities = priorities.OrderByDescending(i => i).ToList();
            else
                priorities = priorities.OrderBy(i => i).ToList();
        }


        // Used for iterations

        public IEnumerator<T> GetEnumerator()
        {
            foreach (int i in priorities)
            {
                List<T> ls = GetElements(i);
                if (ls != null)
                {
                    foreach (T item in ls)
                        yield return item;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

    }

}
