using Microsoft.Xna.Framework;
using Plazma.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Other
{
    public class EntityCollisionChecker
    {
        Entity Parent;

        public EntityCollisionChecker(Entity entity)
        {
            Parent = entity;
        }
        
        #region Collision Checks

        #region Collide Check

        public bool CollideCheck(Entity other)
        {
            return Collide.Check(Parent, other);
        }

        public bool CollideCheck(Entity other, Vector2 at)
        {
            return Collide.Check(Parent, other, at);
        }

        public bool CollideCheck(CollidableComponent other)
        {
            return Collide.Check(Parent, other);
        }

        public bool CollideCheck(CollidableComponent other, Vector2 at)
        {
            return Collide.Check(Parent, other, at);
        }

        public bool CollideCheck(BitTag tag)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif
            return Collide.Check(Parent, Parent.Scene[tag]);
        }

        public bool CollideCheck(BitTag tag, Vector2 at)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif
            return Collide.Check(Parent, Parent.Scene[tag], at);
        }

        public bool CollideCheck<T>() where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif

            return Collide.Check(Parent, Parent.Scene.Tracker.Entities[typeof(T)]);
        }

        public bool CollideCheck<T>(Vector2 at) where T : Entity
        {
            return Collide.Check(Parent, Parent.Scene.Tracker.Entities[typeof(T)], at);
        }

        public bool CollideCheck<T, Exclude>() where T : Entity where Exclude : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked objects when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(Exclude)))
                throw new Exception("Excluded type is an untracked Entity type!");
#endif

            var exclude = Parent.Scene.Tracker.Entities[typeof(Exclude)];
            foreach (var e in Parent.Scene.Tracker.Entities[typeof(T)])
                if (!exclude.Contains(e))
                    if (Collide.Check(Parent, e))
                        return true;
            return false;
        }

        public bool CollideCheck<T, Exclude>(Vector2 at) where T : Entity where Exclude : Entity
        {
            var was = Parent.Position;
            Parent.Position = at;
            var ret = CollideCheck<T, Exclude>();
            Parent.Position = was;
            return ret;
        }

        public bool CollideCheckByComponent<T>() where T : CollidableComponent
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked CollidableComponents when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Components.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked CollidableComponent type");
#endif

            foreach (var c in Parent.Scene.Tracker.CollidableComponents[typeof(T)])
                if (Collide.Check(Parent, c))
                    return true;
            return false;
        }

        public bool CollideCheckByComponent<T>(Vector2 at) where T : CollidableComponent
        {
            Vector2 old = Parent.Position;
            Parent.Position = at;
            bool ret = CollideCheckByComponent<T>();
            Parent.Position = old;
            return ret;
        }

        public bool CollideCheckByEntityWithComponent<E, C>() where E: Entity where C: Component
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(E)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif
            bool found = false;

            foreach (E ent in Parent.Scene.Tracker.Entities[typeof(E)])
            {
                if (ent.Has<C>() && Collide.Check(Parent, ent) )
                {
                    found = true;
                    break;
                }
            }
            
            return found;
        }

        public bool CollideCheckByEntityWithComponent<E, C>(Vector2 at) where E:Entity where C: Component
        {
            Vector2 old = Parent.Position;
            Parent.Position = at;
            bool ret = CollideCheckByEntityWithComponent<E,C>();
            Parent.Position = old;
            return ret;
        }

        public bool CollideCheckByEntityWithComponent<C>(Entity ent) where C : Component
        {
            if (ent.Has<C>() && Collide.Check(Parent, ent))
                return true;
            return false;
        }

        public bool CollideCheckByEntityWithComponent<C>(Entity ent, Vector2 at) where C : Component
        {
            Vector2 old = Parent.Position;
            Parent.Position = at;
            bool ret = CollideCheckByEntityWithComponent<C>(ent);
            Parent.Position = old;
            return ret;
        }

        #endregion

        #region Collide CheckOutside

        public bool CollideCheckOutside(Entity other, Vector2 at)
        {
            return !Collide.Check(Parent, other) && Collide.Check(Parent, other, at);
        }

        public bool CollideCheckOutside(BitTag tag, Vector2 at)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif

            foreach (var entity in Parent.Scene[tag])
                if (!Collide.Check(Parent, entity) && Collide.Check(Parent, entity, at))
                    return true;

            return false;
        }

        public bool CollideCheckOutside<T>(Vector2 at) where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif

            foreach (var entity in Parent.Scene.Tracker.Entities[typeof(T)])
                if (!Collide.Check(Parent, entity) && Collide.Check(Parent, entity, at))
                    return true;
            return false;
        }

        public bool CollideCheckOutsideByComponent<T>(Vector2 at) where T : CollidableComponent
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked CollidableComponents when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.CollidableComponents.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked CollidableComponent type");
#endif

            foreach (var component in Parent.Scene.Tracker.CollidableComponents[typeof(T)])
                if (!Collide.Check(Parent, component) && Collide.Check(Parent, component, at))
                    return true;
            return false;
        }

        #endregion

        #region Collide First

        public Entity CollideFirst(BitTag tag)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif
            return Collide.First(Parent, Parent.Scene[tag]);
        }

        public Entity CollideFirst(BitTag tag, Vector2 at)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif
            return Collide.First(Parent, Parent.Scene[tag], at);
        }

        public T CollideFirst<T>() where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif
            return Collide.First(Parent, Parent.Scene.Tracker.Entities[typeof(T)]) as T;
        }

        public T CollideFirst<T>(Vector2 at) where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif
            return Collide.First(Parent, Parent.Scene.Tracker.Entities[typeof(T)], at) as T;
        }

        public T CollideFirstByComponent<T>() where T : CollidableComponent
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked CollidableComponents when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.CollidableComponents.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked CollidableComponent type");
#endif

            foreach (var component in Parent.Scene.Tracker.CollidableComponents[typeof(T)])
                if (Collide.Check(Parent, component))
                    return component as T;
            return null;
        }

        public T CollideFirstByComponent<T>(Vector2 at) where T : CollidableComponent
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked CollidableComponents when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.CollidableComponents.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked CollidableComponent type");
#endif

            foreach (var component in Parent.Scene.Tracker.CollidableComponents[typeof(T)])
                if (Collide.Check(Parent, component, at))
                    return component as T;
            return null;
        }

        public E CollideFirstByEntityWithComponent<E, C>() where E:Entity where C:Component
        {

#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(E)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif
            E found = null;

            var ls = Parent.Scene.Tracker.Entities[typeof(E)];
            foreach (E ent in ls)
            {
                if (ent.Has<C>() && Collide.Check(Parent, ent))
                {
                    found = ent;
                    break;
                }
            }

            return found;
        }

        public E CollideFirstByEntityWithComponent<E, C>(Vector2 at) where E : Entity where C : Component
        {

#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(E)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif
            E found = null;

            var ls = Parent.Scene.Tracker.Entities[typeof(E)];
            foreach (E ent in ls)
            {
                if (ent.Has<C>() && Collide.Check(Parent, ent, at))
                {
                    found = ent;
                    break;
                }
            }

            return found;

        }


        #endregion

        #region Collide FirstOutside

        public Entity CollideFirstOutside(BitTag tag, Vector2 at)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif

            foreach (var entity in Parent.Scene[tag])
                if (!Collide.Check(Parent, entity) && Collide.Check(Parent, entity, at))
                    return entity;
            return null;
        }

        public T CollideFirstOutside<T>(Vector2 at) where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif

            foreach (var entity in Parent.Scene.Tracker.Entities[typeof(T)])
                if (!Collide.Check(Parent, entity) && Collide.Check(Parent, entity, at))
                    return entity as T;
            return null;
        }

        public T CollideFirstOutsideByComponent<T>(Vector2 at) where T : CollidableComponent
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked CollidableComponents when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.CollidableComponents.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked CollidableComponent type");
#endif

            foreach (var component in Parent.Scene.Tracker.CollidableComponents[typeof(T)])
                if (!Collide.Check(Parent, component) && Collide.Check(Parent, component, at))
                    return component as T;
            return null;
        }

        #endregion

        #region Collide All

        public List<Entity> CollideAll(BitTag tag)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif
            return Collide.All(Parent, Parent.Scene[tag]);
        }

        public List<Entity> CollideAll(BitTag tag, Vector2 at)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif
            return Collide.All(Parent, Parent.Scene[tag], at);
        }

        public List<Entity> CollideAll<T>() where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif

            return Collide.All(Parent, Parent.Scene.Tracker.Entities[typeof(T)]);
        }

        public List<Entity> CollideAll<T>(Vector2 at) where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif

            return Collide.All(Parent, Parent.Scene.Tracker.Entities[typeof(T)], at);
        }

        public List<Entity> CollideAll<T>(Vector2 at, List<Entity> into) where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif

            into.Clear();
            return Collide.All(Parent, Parent.Scene.Tracker.Entities[typeof(T)], into, at);
        }

        public List<T> CollideAllByComponent<T>() where T : CollidableComponent
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked CollidableComponents when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.CollidableComponents.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked CollidableComponent type");
#endif

            List<T> list = new List<T>();
            foreach (var component in Parent.Scene.Tracker.CollidableComponents[typeof(T)])
                if (Collide.Check(Parent, component))
                    list.Add(component as T);
            return list;
        }

        public List<T> CollideAllByComponent<T>(Vector2 at) where T : CollidableComponent
        {
            Vector2 old = Parent.Position;
            Parent.Position = at;
            var ret = CollideAllByComponent<T>();
            Parent.Position = old;
            return ret;
        }

        #endregion

        #region Collide Do

        public bool CollideDo(BitTag tag, Action<Entity> action)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif

            bool hit = false;
            foreach (var other in Parent.Scene[tag])
            {
                if (CollideCheck(other))
                {
                    action(other);
                    hit = true;
                }
            }
            return hit;
        }

        public bool CollideDo(BitTag tag, Action<Entity> action, Vector2 at)
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against a tag list when it is not a member of a Scene");
#endif

            bool hit = false;
            var was = Parent.Position;
            Parent.Position = at;

            foreach (var other in Parent.Scene[tag])
            {
                if (CollideCheck(other))
                {
                    action(other);
                    hit = true;
                }
            }

            Parent.Position = was;
            return hit;
        }

        public bool CollideDo<T>(Action<T> action) where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif

            bool hit = false;
            foreach (var other in Parent.Scene.Tracker.Entities[typeof(T)])
            {
                if (CollideCheck(other))
                {
                    action(other as T);
                    hit = true;
                }
            }
            return hit;
        }

        public bool CollideDo<T>(Action<T> action, Vector2 at) where T : Entity
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked Entities when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.Entities.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked Entity type");
#endif

            bool hit = false;
            var was = Parent.Position;
            Parent.Position = at;

            foreach (var other in Parent.Scene.Tracker.Entities[typeof(T)])
            {
                if (CollideCheck(other))
                {
                    action(other as T);
                    hit = true;
                }
            }

            Parent.Position = was;
            return hit;
        }

        public bool CollideDoByComponent<T>(Action<T> action) where T : CollidableComponent
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked CollidableComponents when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.CollidableComponents.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked CollidableComponent type");
#endif

            bool hit = false;
            foreach (var component in Parent.Scene.Tracker.CollidableComponents[typeof(T)])
            {
                if (CollideCheck(component))
                {
                    action(component as T);
                    hit = true;
                }
            }
            return hit;
        }

        public bool CollideDoByComponent<T>(Action<T> action, Vector2 at) where T : CollidableComponent
        {
#if DEBUG
            if (Parent.Scene == null)
                throw new Exception("Can't collide check an Entity against tracked CollidableComponents when it is not a member of a Scene");
            else if (!Parent.Scene.Tracker.CollidableComponents.ContainsKey(typeof(T)))
                throw new Exception("Can't collide check an Entity against an untracked CollidableComponent type");
#endif

            bool hit = false;
            var was = Parent.Position;
            Parent.Position = at;

            foreach (var component in Parent.Scene.Tracker.CollidableComponents[typeof(T)])
            {
                if (CollideCheck(component))
                {
                    action(component as T);
                    hit = true;
                }
            }

            Parent.Position = was;
            return hit;
        }

        #endregion

        #region Collide Excluded

        /// <summary>
        /// Returns all entities with given tag that are colliding with the entity,
        /// except the specified entites that have a given component.
        /// </summary>
        /// <typeparam name="E">The entity to exclude if it has the component</typeparam>
        /// <typeparam name="C">The excluding scomponent</typeparam>
        public List<Entity> CollideWithAllButEntityWithComponent<E,C>(BitTag tag) where E: Entity where C: Component
        {

            var ls = new List<Entity>();
            var coll = Parent.Scene[tag];
            foreach (var ent in coll)
            {
                if (!Collide.Check(Parent, ent))
                    continue;

                if (ent is E && ent.Has<C>())
                    continue;
                ls.Add(ent);
            }

            return ls;
        }

        public List<Entity> CollideWithAllButEntityWithComponent<E, C>(BitTag tag, Vector2 at) where E : Entity where C : Component
        {
            var was = Parent.Position;
            Parent.Position = at;
            var res = CollideWithAllButEntityWithComponent<E, C>(tag);
            Parent.Position = was;
            return res;
        }

        public bool CollideCheckWithAllButEntityWithComponent<E,C>(BitTag tag) where E:Entity where C: Component
        {
            var ents = CollideWithAllButEntityWithComponent<E, C>(tag);

            if (ents.Count > 0)
                return true;

            return false;
        }

        public bool CollideCheckWithAllButEntityWithComponent<E, C>(BitTag tag, Vector2 at) where E : Entity where C : Component
        {
            var was = Parent.Position;
            Parent.Position = at;
            var res = CollideCheckWithAllButEntityWithComponent<E, C>(tag);
            Parent.Position = was;
            return res;
        }

        /// <summary>
        /// Returns all entities with given tag that dont have a provided component.
        /// </summary>
        public List<Entity> CollideWithAllExcludingComponent<C>(BitTag tag) where C : Component
        {
            var ls = new List<Entity>();
            foreach (var ent in Parent.Scene[tag])
                if (CollideCheck(ent) && !ent.Has<C>())
                    ls.Add(ent);
            return ls;
        }

        public List<Entity> CollideWithAllExcludingComponent<C>(BitTag tag, Vector2 at) where C : Component
        {
            var was = Parent.Position;
            Parent.Position = at;
            var res = CollideWithAllExcludingComponent<C>(tag);
            Parent.Position = was;
            return res;
        }

        public bool CollideCheckWithAllExcludingComponent<C>(BitTag tag) where C : Component
        {
            var ls = CollideWithAllExcludingComponent<C>(tag);
            if (ls.Count > 0)
                return true;
            return false;
        }

        public bool CollideCheckWithAllExcludingComponent<C>(BitTag tag, Vector2 at) where C : Component
        {
            var ls = CollideWithAllExcludingComponent<C>(tag,at);
            if (ls.Count > 0)
                return true;
            return false;
        }

        #endregion

        #region Collide Geometry

        public bool CollidePoint(Vector2 point)
    {
        return Collide.CheckPoint(Parent, point);
    }

    public bool CollidePoint(Vector2 point, Vector2 at)
    {
        return Collide.CheckPoint(Parent, point, at);
    }

    public bool CollideLine(Vector2 from, Vector2 to)
    {
        return Collide.CheckLine(Parent, from, to);
    }

    public bool CollideLine(Vector2 from, Vector2 to, Vector2 at)
    {
        return Collide.CheckLine(Parent, from, to, at);
    }

    public bool CollideRect(Rectangle rect)
    {
        return Collide.CheckRect(Parent, rect);
    }

    public bool CollideRect(Rectangle rect, Vector2 at)
    {
        return Collide.CheckRect(Parent, rect, at);
    }

    #endregion

        #endregion


    }
}
