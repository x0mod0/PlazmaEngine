using Microsoft.Xna.Framework;
using Plazma.Components;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Plazma
{

    public class Tracker
    {

        #region Static
        private static bool initialized = false;
        private static List<Assembly> manualAssemblyToCheckAndAdd = new List<Assembly>(); // List of manually added assemblies
        
        public static List<Assembly> Assemblies { get; private set;}
        public static Dictionary<Type, List<Type>> TrackedEntityTypes { get; private set; }
        public static Dictionary<Type, List<Type>> TrackedComponentTypes { get; private set; }
        public static Dictionary<Type, List<Type>> TrackedCollidableComponentTypes { get; private set; }
        public static HashSet<Type> StoredEntityTypes { get; private set; }
        public static HashSet<Type> StoredComponentTypes { get; private set; }
        public static HashSet<Type> StoredCollidableComponentTypes { get; private set; }

        
        /// <summary>
        /// Initializes the Tracker logic. Note that this should be called only once, at the game start.
        /// </summary>
        public static void Initialize()
        {
            if (initialized)
                return;

            // Initialize the collections
            initialized = true;
            Assemblies = new List<Assembly>();
            TrackedEntityTypes = new Dictionary<Type, List<Type>>();
            TrackedComponentTypes = new Dictionary<Type, List<Type>>();
            TrackedCollidableComponentTypes = new Dictionary<Type, List<Type>>();
            StoredEntityTypes = new HashSet<Type>();
            StoredComponentTypes = new HashSet<Type>();
            StoredCollidableComponentTypes = new HashSet<Type>();

            #region Prepare all the used assemblies
            /*
            If classes from multiple assemblies are needed for a project, add their assemblies in the try-catch
            to enable recognition and make tracking possible.
            */

            List<Type> allTypes = new List<Type>();            
            // Load game assembly and Plazma assembly
            try
            {

                /*
                GetEntryAssembly() on android returns null, but we can get the assembly in a different way
                which will return to us the assembly of Mono.Android which we don't really need (which is done
                in the way in the commented line.
                So, to get our android assembly, we need to add it manually using the method AddAssemblyManually().
                */
                //Assembly entryAssembly = Assembly.GetEntryAssembly() ?? new StackTrace().GetFrames().Last().GetMethod().Module.Assembly;
                Assembly entryAssembly = Assembly.GetEntryAssembly();

                if (entryAssembly != null && !Assemblies.Contains(entryAssembly))
                {
                    Assemblies.Add(entryAssembly);
                    foreach (Type t in entryAssembly.GetTypes())
                        if (!allTypes.Contains(t))
                            allTypes.Add(t);
                }

                // Check and add assemblies which were added manually
                foreach (Assembly asm in manualAssemblyToCheckAndAdd)
                {
                    if (asm == null)
                        continue;
                    if (!Assemblies.Contains(asm))
                    {
                        Assemblies.Add(asm);
                        foreach (Type t in asm.GetTypes())
                            if (!allTypes.Contains(t))
                                allTypes.Add(t);
                    }
                }

                // The "Plazma" assembly could fail, so make it load last
                Assembly plazma = Assembly.Load("Plazma");
                if (!Assemblies.Contains(plazma))
                {
                    Assemblies.Add(plazma);
                    foreach (Type t in plazma.GetTypes())
                        if (!allTypes.Contains(t))
                            allTypes.Add(t);
                }

            }
            catch (Exception ex)
            {
                // Plazma assembly could not be loaded
                ErrorLogger.WriteAndOpen(ex);
            }

            #endregion

            #region Find all the tracking types
            /*
            Every Entity and Component marked with the [Tracked] or [Tracked(true)] attribute is an class of interest for the tracker.
            The first one marks the instance as tracked without it's children classes, and the second one marks all the classes inheriting
            this class as tracked. 
            If you want some of the child classes not to be tracked, use the [UntrackFromInheritance] or [UntrackFromInheritance(true)]
            attribute. The first one untracks only the marked class, while the latter one untracks all classes inheriting from the marked.
            You can mix and match the given attributes to track/untrack multiple and specific classes with a single command.
            */

            Dictionary<Type,List<Type>> untracked = new Dictionary<Type, List<Type>>(); // Dictionary of all the untracked types
            List<Type> removeFromUntrackedList = new List<Type>();
            // First track items
            foreach (var type in allTypes)
            {
                var attrs = type.GetCustomAttributes(typeof(Tracked), false);
                if (attrs.Length > 0)
                {
                    bool inherited = (attrs[0] as Tracked).Inherited;

                    if (typeof(Entity).IsAssignableFrom(type))
                    {
                        if (!type.IsAbstract)
                        {
                            if (!TrackedEntityTypes.ContainsKey(type))
                                TrackedEntityTypes.Add(type, new List<Type>());
                            TrackedEntityTypes[type].Add(type);
                        }

                        StoredEntityTypes.Add(type);

                        if (inherited)
                        {
                            foreach (var subclass in GetSubclasses(type))
                            {
                                // Check if we should untrack the items
                                var untrackObj = subclass.GetCustomAttributes(typeof(UntrackFromInheritance), false);
                                bool shouldTrack = true;
                                if (untrackObj.Length > 0)
                                {
                                    shouldTrack = false;
                                    bool untrackChildren = (untrackObj[0] as UntrackFromInheritance).UntrackChildren;
                                    if (untrackChildren)
                                    {
                                        List<Type> lst = new List<Type>();
                                        foreach (Type tp in GetSubclasses(subclass))
                                        {
                                            var atr = tp.GetCustomAttributes(typeof(Tracked), false);
                                            // If child is tracked, dont add it to the untrack list 
                                            if (atr.Length > 0)
                                            {
                                                if ((atr[0] as Tracked).Inherited) // If the we are also tracking the children of the class
                                                    foreach (var tmptp in GetSubclasses(tp))
                                                        if (!removeFromUntrackedList.Contains(tmptp)) // If it is not in the removeFromUntrackedList
                                                            removeFromUntrackedList.Add(tmptp); // Add it, so it can be removed from the untracked list
                                            }
                                            else // Else, we can add the child to the untracked list
                                                lst.Add(tp); 
                                        }
                                            
                                        untracked.Add(subclass, lst);
                                    }
                                }
                                
                                if (!subclass.IsAbstract && shouldTrack)
                                {
                                    if (!TrackedEntityTypes.ContainsKey(subclass))
                                        TrackedEntityTypes.Add(subclass, new List<Type>());
                                    TrackedEntityTypes[subclass].Add(type);
                                }
                            }
                        }
                    }
                    else if (typeof(Components.Component).IsAssignableFrom(type))
                    {
                        if (!type.IsAbstract)
                        {
                            if (!TrackedComponentTypes.ContainsKey(type))
                                TrackedComponentTypes.Add(type, new List<Type>());
                            TrackedComponentTypes[type].Add(type);
                        }

                        StoredComponentTypes.Add(type);

                        if (inherited)
                        {
                            foreach (var subclass in GetSubclasses(type))
                            {
                                // Check if we should untrack the items
                                var untrackObj = subclass.GetCustomAttributes(typeof(UntrackFromInheritance), false);
                                bool shouldTrack = true;
                                if (untrackObj.Length > 0)
                                {
                                    shouldTrack = false;
                                    bool untrackChildren = (untrackObj[0] as UntrackFromInheritance).UntrackChildren;
                                    if (untrackChildren)
                                    {
                                        List<Type> lst = new List<Type>();
                                        foreach (Type tp in GetSubclasses(subclass))
                                        {
                                            var atr = tp.GetCustomAttributes(typeof(Tracked), false);
                                            // If child is tracked, dont add it to the untrack list 
                                            if (atr.Length > 0)
                                            {
                                                if ((atr[0] as Tracked).Inherited) // If the we are also tracking the children of the class
                                                    foreach (var tmptp in GetSubclasses(tp))
                                                        if (!removeFromUntrackedList.Contains(tmptp)) // If it is not in the removeFromUntrackedList
                                                            removeFromUntrackedList.Add(tmptp); // Add it, so it can be removed from the untracked list
                                            }
                                            else // Else, we can add the child to the untracked list
                                                lst.Add(tp);
                                        }

                                        untracked.Add(subclass, lst);
                                    }
                                }

                                if (!subclass.IsAbstract && shouldTrack)
                                {
                                    if (!TrackedComponentTypes.ContainsKey(subclass))
                                        TrackedComponentTypes.Add(subclass, new List<Type>());
                                    TrackedComponentTypes[subclass].Add(type);
                                }
                            }
                        }

                        if (typeof(CollidableComponent).IsAssignableFrom(type))
                        {
                            if (!type.IsAbstract)
                            {
                                if (!TrackedCollidableComponentTypes.ContainsKey(type))
                                    TrackedCollidableComponentTypes.Add(type, new List<Type>());
                                TrackedCollidableComponentTypes[type].Add(type);
                            }

                            StoredCollidableComponentTypes.Add(type);

                            if (inherited)
                            {
                                foreach (var subclass in GetSubclasses(type))
                                {
                                    // Check if we should untrack the items
                                    var untrackObj = subclass.GetCustomAttributes(typeof(UntrackFromInheritance), false);
                                    bool shouldTrack = true;
                                    if (untrackObj.Length > 0)
                                    {
                                        shouldTrack = false;
                                        bool untrackChildren = (untrackObj[0] as UntrackFromInheritance).UntrackChildren;
                                        if (untrackChildren)
                                        {
                                            List<Type> lst = new List<Type>();
                                            foreach (Type tp in GetSubclasses(subclass))
                                            {
                                                var atr = tp.GetCustomAttributes(typeof(Tracked), false);
                                                // If child is tracked, dont add it to the untrack list 
                                                if (atr.Length > 0)
                                                {
                                                    if ((atr[0] as Tracked).Inherited) // If the we are also tracking the children of the class
                                                        foreach (var tmptp in GetSubclasses(tp))
                                                            if (!removeFromUntrackedList.Contains(tmptp)) // If it is not in the removeFromUntrackedList
                                                                removeFromUntrackedList.Add(tmptp); // Add it, so it can be removed from the untracked list
                                                }
                                                else // Else, we can add the child to the untracked list
                                                    lst.Add(tp);
                                            }

                                            untracked.Add(subclass, lst);
                                        }
                                    }

                                    if (!subclass.IsAbstract && shouldTrack)
                                    {
                                        if (!TrackedCollidableComponentTypes.ContainsKey(subclass))
                                            TrackedCollidableComponentTypes.Add(subclass, new List<Type>());
                                        TrackedCollidableComponentTypes[subclass].Add(type);
                                    }
                                }
                            }
                        }
                    }
                    else
                        throw new Exception("Type '" + type.Name + "' cannot be Tracked because it does not derive from Entity or Components.Component");


                }
            }

            // First remove later added items from the untracked list
            if (removeFromUntrackedList.Count > 0)
            {
                List<Type> toRemove = new List<Type>();
                foreach (var kv in untracked)
                {
                    toRemove.Clear();
                    foreach (Type tp in kv.Value)
                        if (removeFromUntrackedList.Contains(tp))
                            toRemove.Add(tp);
                    foreach (Type tp in toRemove)
                        kv.Value.Remove(tp);
                }
            }

            // Now untrack items
            if (untracked.Count > 0)
            {
                foreach (var tmp in untracked)
                {
                    foreach (Type tp in tmp.Value)
                    {
                        if (TrackedEntityTypes.ContainsKey(tp))
                        {
                            TrackedEntityTypes[tp].Clear();
                            TrackedEntityTypes.Remove(tp);
                        }
                    }
                }
            }

            #endregion

        }

        internal static void AddAssemblyManually(Assembly assembly)
        {
            manualAssemblyToCheckAndAdd.Add(assembly);
        }


        private static List<Type> GetSubclasses(Type type)
        {
            List<Type> matches = new List<Type>();

            foreach (Assembly a in Assemblies)
            {
                foreach (var check in a.GetTypes())
                    if (type != check && type.IsAssignableFrom(check))
                        matches.Add(check);
            }
            
            return matches;
        }

        #endregion

        #region Fields

        public Dictionary<Type, List<Entity>> Entities { get; private set; }
        public Dictionary<Type, List<Components.Component>> Components { get; private set; }
        public Dictionary<Type, List<CollidableComponent>> CollidableComponents { get; private set; }

        #endregion

        public Tracker()
        {
            Entities = new Dictionary<Type, List<Entity>>(TrackedEntityTypes.Count);
            foreach (var type in StoredEntityTypes)
                Entities.Add(type, new List<Entity>());

            Components = new Dictionary<Type, List<Components.Component>>(TrackedComponentTypes.Count);
            foreach (var type in StoredComponentTypes)
                Components.Add(type, new List<Components.Component>());

            CollidableComponents = new Dictionary<Type, List<CollidableComponent>>(TrackedComponentTypes.Count);
            foreach (var type in StoredCollidableComponentTypes)
                CollidableComponents.Add(type, new List<CollidableComponent>());
        }

        #region Tracking check

        public bool IsEntityTracked<T>() where T : Entity
        {
            return Entities.ContainsKey(typeof(T));
        }

        public bool IsComponentTracked<T>() where T : Components.Component
        {
            return Components.ContainsKey(typeof(T)) || CollidableComponents.ContainsKey(typeof(T));
        }

        #endregion

        #region Get/ Count Entities/Components

        public T GetEntity<T>() where T : Entity
        {
#if DEBUG
            if (!IsEntityTracked<T>())
                throw new Exception("Entity type '" + typeof(T).Name + "' is not marked with the Tracked attribute!");
#endif

            var list = Entities[typeof(T)];
            if (list.Count == 0)
                return null;
            else
                return list[0] as T;
        }

        public T GetNearestEntity<T>(Vector2 nearestTo) where T : Entity
        {
            var list = GetEntities<T>();

            T nearest = null;
            float nearestDistSq = 0;

            foreach (T entity in list)
            {
                float distSq = Vector2.DistanceSquared(nearestTo, entity.Position);

                if (nearest == null || distSq < nearestDistSq)
                {
                    nearest = entity;
                    nearestDistSq = distSq;
                }
            }

            return nearest;
        }

        public List<Entity> GetEntities<T>() where T : Entity
        {
#if DEBUG
            if (!IsEntityTracked<T>())
                throw new Exception("Entity type '" + typeof(T).Name + "' is not marked with the Tracked attribute!");
#endif

            return Entities[typeof(T)];
        }

        public List<Entity> GetEntitiesCopy<T>() where T : Entity
        {
            return new List<Entity>(GetEntities<T>());
        }

        public IEnumerator<T> EnumerateEntities<T>() where T : Entity
        {
#if DEBUG
            if (!IsEntityTracked<T>())
                throw new Exception("Entity type '" + typeof(T).Name + "' is not marked with the Tracked attribute!");
#endif

            foreach (var e in Entities[typeof(T)])
                yield return e as T;
        }

        public int CountEntities<T>() where T : Entity
        {
#if DEBUG
            if (!IsEntityTracked<T>())
                throw new Exception("Entity type '" + typeof(T).Name + "' is not marked with the Tracked attribute!");
#endif

            return Entities[typeof(T)].Count;
        }

        public T GetComponent<T>() where T : Components.Component
        {
#if DEBUG
            if (!IsComponentTracked<T>())
                throw new Exception("Components.Component type '" + typeof(T).Name + "' is not marked with the Tracked attribute!");
#endif

            var list = Components[typeof(T)];
            if (list.Count == 0)
                return null;
            else
                return list[0] as T;
        }

        public T GetNearestComponent<T>(Vector2 nearestTo) where T : Components.Component
        {
            var list = GetComponents<T>();

            T nearest = null;
            float nearestDistSq = 0;

            foreach (T component in list)
            {
                float distSq = Vector2.DistanceSquared(nearestTo, component.Entity.Position);

                if (nearest == null || distSq < nearestDistSq)
                {
                    nearest = component;
                    nearestDistSq = distSq;
                }
            }

            return nearest;
        }

        public List<Components.Component> GetComponents<T>() where T : Components.Component
        {
#if DEBUG
            if (!IsComponentTracked<T>())
                throw new Exception("Components.Component type '" + typeof(T).Name + "' is not marked with the Tracked attribute!");
#endif

            return Components[typeof(T)];
        }

        public List<Components.Component> GetComponentsCopy<T>() where T : Components.Component
        {
            return new List<Components.Component>(GetComponents<T>());
        }

        public IEnumerator<T> EnumerateComponents<T>() where T : Components.Component
        {
#if DEBUG
            if (!IsComponentTracked<T>())
                throw new Exception("Components.Component type '" + typeof(T).Name + "' is not marked with the Tracked attribute!");
#endif

            foreach (var c in Components[typeof(T)])
                yield return c as T;
        }

        public int CountComponents<T>() where T : Components.Component
        {
#if DEBUG
            if (!IsComponentTracked<T>())
                throw new Exception("Components.Component type '" + typeof(T).Name + "' is not marked with the Tracked attribute!");
#endif

            return Components[typeof(T)].Count;
        }

        #endregion

        #region Add/Remove Entity/Component

        internal void EntityAdded(Entity entity)
        {
            var type = entity.GetType();
            List<Type> trackAs;

            if (TrackedEntityTypes.TryGetValue(type, out trackAs))
                foreach (var track in trackAs)
                    Entities[track].Add(entity);
        }

        internal void EntityRemoved(Entity entity)
        {
            var type = entity.GetType();
            List<Type> trackAs;

            if (TrackedEntityTypes.TryGetValue(type, out trackAs))
                foreach (var track in trackAs)
                    Entities[track].Remove(entity);
        }

        internal void ComponentAdded(Components.Component component)
        {
            var type = component.GetType();
            List<Type> trackAs;

            if (TrackedComponentTypes.TryGetValue(type, out trackAs))
                foreach (var track in trackAs)
                    Components[track].Add(component);
            if (TrackedCollidableComponentTypes.TryGetValue(type, out trackAs))
                foreach (var track in trackAs)
                    CollidableComponents[track].Add(component as CollidableComponent);
        }

        internal void ComponentRemoved(Components.Component component)
        {
            var type = component.GetType();
            List<Type> trackAs;

            if (TrackedComponentTypes.TryGetValue(type, out trackAs))
                foreach (var track in trackAs)
                    Components[track].Remove(component);
            if (TrackedCollidableComponentTypes.TryGetValue(type, out trackAs))
                foreach (var track in trackAs)
                    CollidableComponents[track].Remove(component as CollidableComponent);
        }
        #endregion

        #region Logging

        public void LogEntities()
        {
            if (Entities.Count == 0)
                Base.Commands.Log("n/a", Color.Red);
            else
            {
                foreach (var kv in Entities)
                {
                    string output = kv.Key.Name + " : " + kv.Value.Count;
                    Base.Commands.Log(output);
                }
            }
        }

        public void LogComponents()
        {
            if (Components.Count == 0)
                Base.Commands.Log("n/a", Color.Red);
            else
            {
                foreach (var kv in Components)
                {
                    string output = kv.Key.Name + " : " + kv.Value.Count;
                    Base.Commands.Log(output);
                }
            }
        }

        public void LogCollidableComponents()
        {
            if (CollidableComponents.Count == 0)
                Base.Commands.Log("n/a", Color.Red);
            else
            {
                foreach (var kv in CollidableComponents)
                {
                    string output = kv.Key.Name + " : " + kv.Value.Count;
                    Base.Commands.Log(output);
                }
            }
        }

        #endregion

    }
    
}
