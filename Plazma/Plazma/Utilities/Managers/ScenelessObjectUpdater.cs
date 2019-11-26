using Plazma.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Managers
{
    public class ScenelessObjectUpdater : IUpdatableController
    {
        #region Fields

        HashSet<IScenelessObject> objects;
        List<IScenelessObject> toAdd, toRemove;

        #endregion

        internal ScenelessObjectUpdater()
        {
            objects = new HashSet<IScenelessObject>();
            toAdd = new List<IScenelessObject>();
            toRemove = new List<IScenelessObject>();
        }

        #region Methods

        public void Update()
        {
            UpdateLists();
        }

        #region Updating and rendering objects

        internal void BeforeUpdate()
        {

            foreach (IScenelessObject obj in objects)
                obj.BeforeGlobalUpdate();
        }

        internal void AfterUpdate()
        {
            foreach (IScenelessObject obj in objects)
                obj.AfterGlobalUpdate();
        }

        #endregion

        void UpdateLists()
        {
            if (toAdd.Count > 0)
            {
                var copy = new List<IScenelessObject>(toAdd);
                toAdd.Clear();
                foreach (var ob in copy)
                {
                    if (objects.Contains(ob))
                        continue;
                    objects.Add(ob);
                    ob.OnAddedToSystem();
                }
            }

            if (toRemove.Count > 0)
            {
                var copy = new List<IScenelessObject>(toRemove);
                toRemove.Clear();
                foreach (var ob in copy)
                {
                    if (!objects.Contains(ob))
                        continue;
                    objects.Remove(ob);
                    ob.OnRemovedFromSystem();
                }
            }
        }

        public void Add(params IScenelessObject[] objs)
        {
            foreach (var obj in objs)
                if (!toAdd.Contains(obj))
                    toAdd.Add(obj);
        }

        public void Remove(params IScenelessObject[] objs)
        {
            foreach (var obj in objs)
                if (!toRemove.Contains(obj))
                    toRemove.Add(obj);
        }

        public bool Removable()
        {
            return false;
        }

        public bool Contains(IScenelessObject obj)
        {
            return objects.Contains(obj) || toAdd.Contains(obj);
        }

        #endregion

    }
}
