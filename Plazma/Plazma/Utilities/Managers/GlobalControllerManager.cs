using Plazma.Interfaces;
using Plazma.Utilities.Universal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Managers
{
    public static class GlobalControllerManager
    {
        static FastList<Type> GlobalControllerTypes;
        static FastList<IUpdatableController> GlobalControllers;

        static GlobalControllerManager()
        {
            GlobalControllerTypes = new FastList<Type>();
            GlobalControllers = new FastList<IUpdatableController>();
        }

        public static void UpdateAll()
        {
            for (int i = 0; i < GlobalControllers.length; i++)
                GlobalControllers[i].Update();
        }

        /// <summary>
        /// Attach an IUpdatableController Controller to the Manager
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public static void AddController<T>() where T: class, IUpdatableController, new()
        {
            var contr = new T();
            if (GlobalControllerTypes.contains(typeof(T)))
            {
                Console.WriteLine("There is already one controller of the given type.");
                return;
            }

            GlobalControllers.add(contr);
            GlobalControllerTypes.add(typeof(T));
        }

        /// <summary>
        /// Attach an already created controller to the manager
        /// </summary>
        /// <typeparam name="T">An IUpdatableController instance</typeparam>
        /// <param name="controller">The created controller</param>
        public static void AddController<T>(T controller) where T:class, IUpdatableController
        {
            if (GlobalControllerTypes.contains(typeof(T)))
            {
                Console.WriteLine("There is already one controller of the given type.");
                return;
            }

            GlobalControllers.add(controller);
            GlobalControllerTypes.add(typeof(T));
        }
        
        /// <summary>
        /// Removes a controller of a specified type, if exists
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns>The success of the removing</returns>
        public static bool RemoveController<T>() where T: class, IUpdatableController
        {
            if (!GlobalControllerTypes.contains(typeof(T)))
            {
                Console.WriteLine("There is no controller of the given type.");
                return false;
            }

            int i = 0;
            for(; i < GlobalControllerTypes.length; i++)
                if (GlobalControllerTypes[i]==typeof(T))
                    break;

            if (i < GlobalControllers.length)
            {
                if (!GlobalControllers[i].Removable())
                    return false;
                GlobalControllers.removeAt(i);
                GlobalControllerTypes.removeAt(i);
            }

            return true;
        }

        /// <summary>
        /// Returns the assigned controller, if found
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T GetController<T>() where T: class, IUpdatableController
        {
            int i = 0;
            for (; i < GlobalControllerTypes.length; i++)
                if (GlobalControllerTypes[i] == typeof(T))
                    break;

            T controller = null;
            if (i < GlobalControllers.length)
                controller = GlobalControllers[i] as T;

            return controller;
        }
    }
}
