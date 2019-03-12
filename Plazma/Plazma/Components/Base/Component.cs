using Microsoft.Xna.Framework;
using System;

namespace Plazma.Components
{
    public class Component
    {

        #region Fields

        public Entity Entity { get; private set; }
        public bool Active;
        public bool Visible;

        #endregion

        public Component(bool active, bool visible)
        {
            Active = active;
            Visible = visible;
        }

        #region Behaviour functions

        public virtual void Added(Entity entity)
        {
            Entity = entity;
            if (Scene != null)
                Scene.Tracker.ComponentAdded(this);
        }

        public virtual void Removed(Entity entity)
        {
            if (Scene != null)
                Scene.Tracker.ComponentRemoved(this);
            Entity = null;
        }

        public virtual void EntityAdded(Scene scene)
        {
            scene.Tracker.ComponentAdded(this);
        }

        public virtual void EntityRemoved(Scene scene)
        {
            scene.Tracker.ComponentRemoved(this);
        }

        public virtual void SceneEnd(Scene scene)
        {

        }

        public virtual void EntityAwake()
        {

        }

        public virtual void Update()
        {

        }
        
        #endregion

        #region Renderable

        public virtual void Render()
        {

        }

        public virtual void DebugRender(Camera camera)
        {

        }

        public virtual void HandleGraphicsReset()
        {

        }

        public virtual void HandleGraphicsCreate()
        {

        }

        #endregion

        #region Other functions

        public void RemoveSelf()
        {
            if (Entity != null)
                Entity.Remove(this);
        }

        public T SceneAs<T>() where T : Scene
        {
            return Scene as T;
        }

        public T EntityAs<T>() where T : Entity
        {
            return Entity as T;
        }

        public bool IsEntity<T>() where T : Entity
        {
            bool isEnt = false;
            if (Entity != null && Entity is T)
                isEnt = true;

            return isEnt;
        }

        public Scene Scene
        {
            get { return Entity?.Scene; }
        }

        #endregion

    }
}
