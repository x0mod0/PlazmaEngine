using Microsoft.Xna.Framework;
using Plazma.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Other
{
    public class SceneCollisionChecker
    {
        Scene Scene;

        public SceneCollisionChecker(Scene scene)
        {
            Scene = scene;
        }

        #region Collisions v Tags

        public bool CollideCheck(Vector2 point, int tag)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    return true;
            return false;
        }

        public bool CollideCheck(Vector2 from, Vector2 to, int tag)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    return true;
            return false;
        }

        public bool CollideCheck(Rectangle rect, int tag)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    return true;
            return false;
        }

        public bool CollideCheck(Rectangle rect, Entity entity)
        {
            return (entity.Collidable && entity.CheckCollision.CollideRect(rect));
        }

        public Entity CollideFirst(Vector2 point, int tag)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    return list[i];
            return null;
        }

        public Entity CollideFirst(Vector2 from, Vector2 to, int tag)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    return list[i];
            return null;
        }

        public Entity CollideFirst(Rectangle rect, int tag)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    return list[i];
            return null;
        }

        public void CollideInto(Vector2 point, int tag, List<Entity> hits)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    hits.Add(list[i]);
        }

        public void CollideInto(Vector2 from, Vector2 to, int tag, List<Entity> hits)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    hits.Add(list[i]);
        }

        public void CollideInto(Rectangle rect, int tag, List<Entity> hits)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    list.Add(list[i]);
        }

        public List<Entity> CollideAll(Vector2 point, int tag)
        {
            List<Entity> list = new List<Entity>();
            CollideInto(point, tag, list);
            return list;
        }

        public List<Entity> CollideAll(Vector2 from, Vector2 to, int tag)
        {
            List<Entity> list = new List<Entity>();
            CollideInto(from, to, tag, list);
            return list;
        }

        public List<Entity> CollideAll(Rectangle rect, int tag)
        {
            List<Entity> list = new List<Entity>();
            CollideInto(rect, tag, list);
            return list;
        }

        public void CollideDo(Vector2 point, int tag, Action<Entity> action)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    action(list[i]);
        }

        public void CollideDo(Vector2 from, Vector2 to, int tag, Action<Entity> action)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    action(list[i]);
        }

        public void CollideDo(Rectangle rect, int tag, Action<Entity> action)
        {
            var list = Scene.TagLists[(int)tag];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    action(list[i]);
        }

        public Vector2 LineWalkCheck(Vector2 from, Vector2 to, int tag, float precision)
        {
            Vector2 add = to - from;
            add.Normalize();
            add *= precision;

            int amount = (int)Math.Floor((from - to).Length() / precision);
            Vector2 prev = from;
            Vector2 at = from + add;

            for (int i = 0; i <= amount; i++)
            {
                if (CollideCheck(at, tag))
                    return prev;
                prev = at;
                at += add;
            }

            return to;
        }

        #endregion

        #region Collisions v Tracked List Entities

        public bool CollideCheck<T>(Vector2 point) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    return true;
            return false;
        }

        public bool CollideCheck<T>(Vector2 from, Vector2 to) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    return true;
            return false;
        }

        public bool CollideCheck<T>(Rectangle rect) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    return true;
            return false;
        }

        public T CollideFirst<T>(Vector2 point) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    return list[i] as T;
            return null;
        }

        public T CollideFirst<T>(Vector2 from, Vector2 to) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    return list[i] as T;
            return null;
        }

        public T CollideFirst<T>(Rectangle rect) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    return list[i] as T;
            return null;
        }

        public void CollideInto<T>(Vector2 point, List<Entity> hits) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    hits.Add(list[i]);
        }

        public void CollideInto<T>(Vector2 from, Vector2 to, List<Entity> hits) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    hits.Add(list[i]);
        }

        public void CollideInto<T>(Rectangle rect, List<Entity> hits) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    list.Add(list[i]);
        }

        public void CollideInto<T>(Vector2 point, List<T> hits) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    hits.Add(list[i] as T);
        }

        public void CollideInto<T>(Vector2 from, Vector2 to, List<T> hits) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    hits.Add(list[i] as T);
        }

        public void CollideInto<T>(Rectangle rect, List<T> hits) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    hits.Add(list[i] as T);
        }

        public List<T> CollideAll<T>(Vector2 point) where T : Entity
        {
            List<T> list = new List<T>();
            CollideInto<T>(point, list);
            return list;
        }

        public List<T> CollideAll<T>(Vector2 from, Vector2 to) where T : Entity
        {
            List<T> list = new List<T>();
            CollideInto<T>(from, to, list);
            return list;
        }

        public List<T> CollideAll<T>(Rectangle rect) where T : Entity
        {
            List<T> list = new List<T>();
            CollideInto<T>(rect, list);
            return list;
        }

        public void CollideDo<T>(Vector2 point, Action<T> action) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollidePoint(point))
                    action(list[i] as T);
        }

        public void CollideDo<T>(Vector2 from, Vector2 to, Action<T> action) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideLine(from, to))
                    action(list[i] as T);
        }

        public void CollideDo<T>(Rectangle rect, Action<T> action) where T : Entity
        {
            var list = Scene.Tracker.Entities[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Collidable && list[i].CheckCollision.CollideRect(rect))
                    action(list[i] as T);
        }

        public Vector2 LineWalkCheck<T>(Vector2 from, Vector2 to, float precision) where T : Entity
        {
            Vector2 add = to - from;
            add.Normalize();
            add *= precision;

            int amount = (int)Math.Floor((from - to).Length() / precision);
            Vector2 prev = from;
            Vector2 at = from + add;

            for (int i = 0; i <= amount; i++)
            {
                if (CollideCheck<T>(at))
                    return prev;
                prev = at;
                at += add;
            }

            return to;
        }

        #endregion

        #region Collisions v Tracked List Components

        public bool CollideCheckByComponent<T>(Vector2 point) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollidePoint(point))
                    return true;
            return false;
        }

        public bool CollideCheckByComponent<T>(Vector2 from, Vector2 to) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideLine(from, to))
                    return true;
            return false;
        }

        public bool CollideCheckByComponent<T>(Rectangle rect) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideRect(rect))
                    return true;
            return false;
        }

        public T CollideFirstByComponent<T>(Vector2 point) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollidePoint(point))
                    return list[i] as T;
            return null;
        }

        public T CollideFirstByComponent<T>(Vector2 from, Vector2 to) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideLine(from, to))
                    return list[i] as T;
            return null;
        }

        public T CollideFirstByComponent<T>(Rectangle rect) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideRect(rect))
                    return list[i] as T;
            return null;
        }

        public void CollideIntoByComponent<T>(Vector2 point, List<Component> hits) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollidePoint(point))
                    hits.Add(list[i]);
        }

        public void CollideIntoByComponent<T>(Vector2 from, Vector2 to, List<Component> hits) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideLine(from, to))
                    hits.Add(list[i]);
        }

        public void CollideIntoByComponent<T>(Rectangle rect, List<Component> hits) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideRect(rect))
                    list.Add(list[i]);
        }

        public void CollideIntoByComponent<T>(Vector2 point, List<T> hits) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollidePoint(point))
                    hits.Add(list[i] as T);
        }

        public void CollideIntoByComponent<T>(Vector2 from, Vector2 to, List<T> hits) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideLine(from, to))
                    hits.Add(list[i] as T);
        }

        public void CollideIntoByComponent<T>(Rectangle rect, List<T> hits) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideRect(rect))
                    list.Add(list[i] as T);
        }

        public List<T> CollideAllByComponent<T>(Vector2 point) where T : Component
        {
            List<T> list = new List<T>();
            CollideIntoByComponent<T>(point, list);
            return list;
        }

        public List<T> CollideAllByComponent<T>(Vector2 from, Vector2 to) where T : Component
        {
            List<T> list = new List<T>();
            CollideIntoByComponent<T>(from, to, list);
            return list;
        }

        public List<T> CollideAllByComponent<T>(Rectangle rect) where T : Component
        {
            List<T> list = new List<T>();
            CollideIntoByComponent<T>(rect, list);
            return list;
        }

        public void CollideDoByComponent<T>(Vector2 point, Action<T> action) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollidePoint(point))
                    action(list[i] as T);
        }

        public void CollideDoByComponent<T>(Vector2 from, Vector2 to, Action<T> action) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideLine(from, to))
                    action(list[i] as T);
        }

        public void CollideDoByComponent<T>(Rectangle rect, Action<T> action) where T : Component
        {
            var list = Scene.Tracker.Components[typeof(T)];

            for (int i = 0; i < list.Count; i++)
                if (list[i].Entity.Collidable && list[i].Entity.CheckCollision.CollideRect(rect))
                    action(list[i] as T);
        }

        public Vector2 LineWalkCheckByComponent<T>(Vector2 from, Vector2 to, float precision) where T : Component
        {
            Vector2 add = to - from;
            add.Normalize();
            add *= precision;

            int amount = (int)Math.Floor((from - to).Length() / precision);
            Vector2 prev = from;
            Vector2 at = from + add;

            for (int i = 0; i <= amount; i++)
            {
                if (CollideCheckByComponent<T>(at))
                    return prev;
                prev = at;
                at += add;
            }

            return to;
        }

        #endregion


    }
}
