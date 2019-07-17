using Plazma.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Other
{
    public class EntityList : IEnumerable<Entity>, IEnumerable
    {

        #region Fields

        #region References
        public Scene Scene { get; protected set; }
        List<Entity> Entities;
        List<Entity> toAdd;
        List<Entity> toAwake;
        List<Entity> toRemove;
        HashSet<Entity> current;
        HashSet<Entity> adding;
        HashSet<Entity> removing;
        #endregion

        bool unsorted;

        #endregion

        #region Constructors, setters and getters

        internal EntityList(Scene scene)
        {
            Scene = scene;
            unsorted = true;
            Entities = new List<Entity>();
            toAdd = new List<Entity>();
            toAwake = new List<Entity>();
            toRemove = new List<Entity>();
            current = new HashSet<Entity>();
            adding = new HashSet<Entity>();
            removing = new HashSet<Entity>();
        }

        internal void MarkUnsorted()
        {
            unsorted = true;
        }

        #endregion

        #region Functions

        #region Main functions

        public void UpdateLists()
        {
            
            #region Adding
            if (toAdd.Count > 0)
            {
                for (int i = 0; i < toAdd.Count; i++)
                {
                    var entity = toAdd[i];
                    if (!current.Contains(entity))
                    {
                        current.Add(entity);
                        Entities.Add(entity);

                        if (Scene != null)
                        {
                            Scene.TagLists.EntityAdded(entity);
                            Scene.Tracker.EntityAdded(entity);
                            entity.Added(Scene);
                        }
                    }
                }

                unsorted = true;
            }
            #endregion
            
            #region Removing
            if (toRemove.Count > 0)
            {
                for (int i = 0; i < toRemove.Count; i++)
                {
                    var entity = toRemove[i];
                    if (Entities.Contains(entity))
                    {
                        current.Remove(entity);
                        Entities.Remove(entity);

                        if (Scene != null)
                        {
                            entity.Removed(Scene);
                            Scene.Tracker.EntityRemoved(entity);
                            Scene.TagLists.EntityRemoved(entity);
                            //Base.Pooler.EntityRemoved(entity);
                        }
                    }
                }

                toRemove.Clear();
                removing.Clear();
            }
            #endregion

            if (unsorted)
            {
                unsorted = false;
                Entities.Sort(CompareDepth);
            }

            if (toAdd.Count > 0)
            {
                toAwake.AddRange(toAdd);
                toAdd.Clear();
                adding.Clear();

                foreach (var entity in toAwake)
                    if (entity.Scene == Scene)
                        entity.Awake(Scene);
                toAwake.Clear();
            }
        }

        #region Adding and removing

        public void Add(Entity entity)
        {
            if (!adding.Contains(entity) && !current.Contains(entity))
            {
                adding.Add(entity);
                toAdd.Add(entity);
            }
        }

        public void Remove(Entity entity)
        {
            if (!removing.Contains(entity) && current.Contains(entity))
            {
                removing.Add(entity);
                toRemove.Add(entity);
            }
        }

        public void Add(IEnumerable<Entity> entities)
        {
            foreach (var entity in entities)
                Add(entity);
        }

        public void Remove(IEnumerable<Entity> entities)
        {
            foreach (var entity in entities)
                Remove(entity);
        }

        public void Add(params Entity[] entities)
        {
            for (int i = 0; i < entities.Length; i++)
                Add(entities[i]);
        }

        public void Remove(params Entity[] entities)
        {
            for (int i = 0; i < entities.Length; i++)
                Remove(entities[i]);
        }

        /// <summary>
        /// Used when poping a scene and removing all the instances from the previous scene.
        /// </summary>
        internal void ForceRemoveAll()
        {
            if (Entities.Count > 0)
            {
                for (int i = 0; i < Entities.Count; i++)
                {
                    var entity = Entities[i];
                    if (Entities.Contains(entity))
                    {
                        if (current.Contains(entity))
                            current.Remove(entity);
                        Entities.Remove(entity);

                        if (Scene != null)
                        {
                            entity.Removed(Scene);
                            Scene.Tracker.EntityRemoved(entity);
                            Scene.TagLists.EntityRemoved(entity);
                            //Base.Pooler.EntityRemoved(entity);
                        }
                    }
                }

                Entities.Clear();
            }

            if (current.Count > 0)
            {
                foreach(var entity in current)
                {
                    if (Scene != null)
                    {
                        entity.Removed(Scene);
                        Scene.Tracker.EntityRemoved(entity);
                        Scene.TagLists.EntityRemoved(entity);
                        //Base.Pooler.EntityRemoved(entity);
                    }
                }

                current.Clear();
            }

        }

        #endregion

        #region Useful functions

        public int Count
        {
            get
            {
                return Entities.Count;
            }
        }

        public Entity this[int index]
        {
            get
            {
                if (index < 0 || index >= Entities.Count)
                    throw new IndexOutOfRangeException();
                else
                    return Entities[index];
            }
        }

        public int AmountOf<T>() where T : Entity
        {
            int count = 0;
            foreach (var e in Entities)
                if (e is T)
                    count++;

            return count;
        }

        public T FindFirst<T>() where T : Entity
        {
            foreach (var e in Entities)
                if (e is T)
                    return e as T;

            return null;
        }

        public List<T> FindAll<T>() where T : Entity
        {
            List<T> list = new List<T>();

            foreach (var e in Entities)
                if (e is T)
                    list.Add(e as T);

            return list;
        }

        public void With<T>(Action<T> action) where T : Entity
        {
            foreach (var e in Entities)
                if (e is T)
                    action(e as T);
        }

        public Entity[] ToArray()
        {
            return Entities.ToArray<Entity>();
        }

        #endregion

        #endregion

        #region Updatable and renderable

        #region Updatable

        internal void BeforeUpdate()
        {
            foreach (var entity in Entities)
                if (entity.Active)
                    entity.BeforeUpdate();
        }

        internal void Update()
        {
            foreach (var entity in Entities)
                if (entity.Active)
                    entity.Update();
        }

        internal void AfterUpdate()
        {
            foreach (var entity in Entities)
                if (entity.Active)
                    entity.AfterUpdate();
        }

        #endregion

        #region Late Updatable

        internal void LateBeforeUpdate()
        {
            foreach (var entity in Entities)
                if (entity.Active)
                {
                    foreach (var comp in entity.Components)
                        if ((comp is ILateUpdatable))
                            (comp as ILateUpdatable).LateBeforeUpdate();
                    // And then for this object (if any)
                    if ((entity is ILateUpdatable))
                        (entity as ILateUpdatable).LateBeforeUpdate();
                }
        }

        internal void LateUpdate()
        {
            foreach (var entity in Entities)
                if (entity.Active)
                {
                    foreach (var comp in entity.Components)
                        if ((comp is ILateUpdatable))
                            (comp as ILateUpdatable).LateUpdate();
                    // And then for this object (if any)
                    if ((entity is ILateUpdatable))
                        (entity as ILateUpdatable).LateUpdate();
                }
        }

        internal void LateAfterUpdate()
        {
            foreach (var entity in Entities)
                if (entity.Active)
                {
                    foreach (var comp in entity.Components)
                        if ((comp is ILateUpdatable))
                            (comp as ILateUpdatable).LateAfterUpdate();
                    // And then for this object (if any)
                    if ((entity is ILateUpdatable))
                        (entity as ILateUpdatable).LateAfterUpdate();
                }
        }

        #endregion

        #region Renderable

        public void Render()
        {
            foreach (var entity in Entities)
                if (entity.Visible)
                    entity.Render();
        }

        public void DebugRender(Camera camera)
        {
            foreach (var entity in Entities)
                entity.DebugRender(camera);
        }

        #endregion

        #endregion

        #region Interfaces
        public IEnumerator<Entity> GetEnumerator()
        {
            return Entities.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
        #endregion

        #region Other

        public static Comparison<Entity> CompareDepth = (a, b) => { return Math.Sign(b.actualDepth - a.actualDepth); };

        internal void HandleGraphicsReset()
        {
            foreach (var entity in Entities)
                entity.HandleGraphicsReset();
        }

        internal void HandleGraphicsCreate()
        {
            foreach (var entity in Entities)
                entity.HandleGraphicsCreate();
        }

        #endregion

        #endregion

    }

}
