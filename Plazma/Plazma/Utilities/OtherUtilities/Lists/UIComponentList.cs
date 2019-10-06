using Plazma.Components;
using Plazma.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.OtherUtilities.Lists
{
    
    public class UIComponentList : IEnumerable<Component>, IEnumerable
    {
        public enum LockModes { Open, Locked, Error };
        public UIElement Parent { get; internal set; }

        private List<Component> components;
        private List<Component> toAdd;
        private List<Component> toRemove;

        private HashSet<Component> current;
        private HashSet<Component> adding;
        private HashSet<Component> removing;

        private LockModes lockMode;

        internal UIComponentList(UIElement parent)
        {
            Parent = parent;

            components = new List<Component>();
            toAdd = new List<Component>();
            toRemove = new List<Component>();
            current = new HashSet<Component>();
            adding = new HashSet<Component>();
            removing = new HashSet<Component>();
        }

        internal LockModes LockMode
        {
            get
            {
                return lockMode;
            }

            set
            {
                lockMode = value;

                if (toAdd.Count > 0)
                {
                    foreach (var component in toAdd)
                    {
                        if (!current.Contains(component))
                        {
                            current.Add(component);
                            components.Add(component);
                        }
                    }

                    adding.Clear();
                    toAdd.Clear();
                }

                if (toRemove.Count > 0)
                {
                    foreach (var component in toRemove)
                    {
                        if (current.Contains(component))
                        {
                            current.Remove(component);
                            components.Remove(component);
                        }
                    }

                    removing.Clear();
                    toRemove.Clear();
                }
            }
        }

        public void Add(Component component)
        {
            if (component == null)
                return;
            switch (lockMode)
            {
                case LockModes.Open:
                    if (!current.Contains(component))
                    {
                        current.Add(component);
                        components.Add(component);
                    }
                    break;

                case LockModes.Locked:
                    if (!current.Contains(component) && !adding.Contains(component))
                    {
                        adding.Add(component);
                        toAdd.Add(component);
                    }
                    break;

                case LockModes.Error:
                    throw new Exception("Cannot add or remove Components at this time!");
            }
        }

        public void Remove(Component component)
        {
            if (component == null)
                return;
            switch (lockMode)
            {
                case LockModes.Open:
                    if (current.Contains(component))
                    {
                        current.Remove(component);
                        components.Remove(component);
                    }
                    break;

                case LockModes.Locked:
                    if (current.Contains(component) && !removing.Contains(component))
                    {
                        removing.Add(component);
                        toRemove.Add(component);
                    }
                    break;

                case LockModes.Error:
                    throw new Exception("Cannot add or remove Components at this time!");
            }
        }

        public void Add(IEnumerable<Component> components)
        {
            foreach (var component in components)
                Add(component);
        }

        public void Remove(IEnumerable<Component> components)
        {
            foreach (var component in components)
                Remove(component);
        }

        public void RemoveAll<T>() where T : Component
        {
            Remove(GetAll<T>());
        }

        public void Add(params Component[] components)
        {
            foreach (var component in components)
                Add(component);
        }

        public void Remove(params Component[] components)
        {
            foreach (var component in components)
                Remove(component);
        }

        public int Count
        {
            get
            {
                return components.Count;
            }
        }

        public Component this[int index]
        {
            get
            {
                if (index < 0 || index >= components.Count)
                    throw new IndexOutOfRangeException();
                else
                    return components[index];
            }
        }

        public IEnumerator<Component> GetEnumerator()
        {
            return components.GetEnumerator();
        }

        IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public Component[] ToArray()
        {
            return components.ToArray<Component>();
        }

        internal void Update()
        {
            LockMode = UIComponentList.LockModes.Locked;
            foreach (var component in components)
                if (component.Active)
                    component.Update();
            LockMode = UIComponentList.LockModes.Open;
        }

        internal void Render()
        {
            LockMode = UIComponentList.LockModes.Error;
            foreach (var component in components)
                if (component.Visible)
                    component.Render();
            LockMode = UIComponentList.LockModes.Open;
        }

        internal void DebugRender(Camera camera)
        {
            LockMode = UIComponentList.LockModes.Error;
            foreach (var component in components)
                component.DebugRender(camera);
            LockMode = UIComponentList.LockModes.Open;
        }

        internal void HandleGraphicsReset()
        {
            LockMode = UIComponentList.LockModes.Error;
            foreach (var component in components)
                component.HandleGraphicsReset();
            LockMode = UIComponentList.LockModes.Open;
        }

        internal void HandleGraphicsCreate()
        {
            LockMode = UIComponentList.LockModes.Error;
            foreach (var component in components)
                component.HandleGraphicsCreate();
            LockMode = UIComponentList.LockModes.Open;
        }

        public T Get<T>() where T : Component
        {
            foreach (var component in components)
                if (component is T)
                    return component as T;
            return null;
        }

        public bool Has<T>() where T : Component
        {
            foreach (var component in components)
                if (component is T)
                    return true;
            return false;
        }

        public IEnumerable<T> GetAll<T>() where T : Component
        {
            foreach (var component in components)
                if (component is T)
                    yield return component as T;
        }
    }
}
