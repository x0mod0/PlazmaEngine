using Plazma.Interfaces.CoroutinesAndTimers;
using Plazma.Utilities.CoroutinesAndTimers;
using Plazma.Utilities.Managers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public static class Scheduler
    {
        #region Fields

        static TimerManager timerManager;
        static CoroutineManager coroutineManager;

        #endregion

        static Scheduler()
        {
            // Create the required controllers
            timerManager = new TimerManager();
            coroutineManager = new CoroutineManager();

            // Add the controllers to the list so they can be updated
            GlobalControllerManager.AddController(timerManager);
            GlobalControllerManager.AddController(coroutineManager);

        }

        #region Scheduling and coroutines

        public static ITimer ScheduleOnce(float timeInSeconds, Action<ITimer> action)
        {
            return timerManager.schedule(timeInSeconds, false, null, action);
        }

        public static ITimer ScheduleOnce(float timeInSeconds, object context, Action<ITimer> action)
        {
            return timerManager.schedule(timeInSeconds, false, context, action);
        }

        public static ITimer Schedule(float timeInSeconds, bool repeats, Action<ITimer> action)
        {
            return timerManager.schedule(timeInSeconds, repeats, null, action);
        }

        public static ITimer Schedule(float timeInSeconds, bool repeats, object context, Action<ITimer> action)
        {
            return timerManager.schedule(timeInSeconds, repeats, context, action);
        }

        public static ICoroutine StartCoroutine(IEnumerator enumerator)
        {
            return coroutineManager.startCoroutine(enumerator);
        }

        #endregion

        #region Executing actions over time

        /// <summary>
        ///  Perform an action over a given time.
        /// </summary>
        public static IEnumerator DoOverTime(float time, Action action)
        {
            float elapsed = 0f;
            while (elapsed <= time)
            {
                if (action != null)
                    action.Invoke();
                yield return null;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action over a given time.
        /// </summary>
        public static IEnumerator DoOverTime<T>(float time, Action<T> action, T arg)
        {
            float elapsed = 0f;
            while (elapsed <= time)
            {
                if (action != null)
                    action.Invoke(arg);
                yield return null;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action over a given time.
        /// </summary>
        public static IEnumerator DoOverTime<T1, T2>(float time, Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            float elapsed = 0f;
            while (elapsed <= time)
            {
                if (action != null)
                    action.Invoke(arg1, arg2);
                yield return null;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action over a given time.
        /// </summary>
        public static IEnumerator DoOverTime<T1, T2, T3>(float time, Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            float elapsed = 0f;
            while (elapsed <= time)
            {
                if (action != null)
                    action.Invoke(arg1, arg2, arg3);
                yield return null;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action with a return type over a given time.
        /// </summary>
        public static IEnumerable<R> DoOverTime<R>(float time, Func<R> action)
        {
            float elapsed = 0f;
            R result = default;
            while (elapsed <= time)
            {
                if (action != null)
                    result = action.Invoke();
                yield return result;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action with a return type over a given time.
        /// </summary>
        public static IEnumerable<R> DoOverTime<T, R>(float time, Func<T, R> action, T arg)
        {
            float elapsed = 0f;
            R result = default;
            while (elapsed <= time)
            {
                if (action != null)
                    result = action.Invoke(arg);
                yield return result;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action with a return type over a given time.
        /// </summary>
        public static IEnumerable<R> DoOverTime<T1, T2, R>(float time, Func<T1, T2, R> action, T1 arg1, T2 arg2)
        {
            float elapsed = 0f;
            R result = default;
            while (elapsed <= time)
            {
                if (action != null)
                    result = action.Invoke(arg1, arg2);
                yield return result;
                elapsed += Base.DeltaTime;
            }
        }

        /// <summary>
        ///  Perform an action with a return type over a given time.
        /// </summary>
        public static IEnumerable<R> DoOverTime<T1, T2, T3, R>(float time, Func<T1, T2, T3, R> action, T1 arg1, T2 arg2, T3 arg3)
        {
            float elapsed = 0f;
            R result = default;
            while (elapsed <= time)
            {
                if (action != null)
                    result = action.Invoke(arg1, arg2, arg3);
                yield return result;
                elapsed += Base.DeltaTime;
            }
        }

        #endregion

        #region Executing actions after number of frames has passed

        /// <summary>
        ///  Perform an action after specified number of frames have passed
        /// </summary>
        public static IEnumerator DoAfterFrames(int frames, Action action)
        {
            int pf = 0;
            while (pf < frames)
            {
                yield return null;
                pf++;
            }
            action.Invoke();
        }

        /// <summary>
        ///  Perform an action after specified number of frames have passed
        /// </summary>
        public static IEnumerator DoAfterFrames<T>(float frames, Action<T> action, T arg)
        {
            int pf = 0;
            while (pf < frames)
            {
                yield return null;
                pf++;
            }
            action.Invoke(arg);
        }

        /// <summary>
        ///  Perform an action after specified number of frames have passed
        /// </summary>
        public static IEnumerator DoAfterFrames<T1, T2>(float frames, Action<T1, T2> action, T1 arg1, T2 arg2)
        {
            int pf = 0;
            while (pf < frames)
            {
                yield return null;
                pf++;
            }
            action.Invoke(arg1,arg2);
        }

        /// <summary>
        ///  Perform an action after specified number of frames have passed
        /// </summary>
        public static IEnumerator DoAfterFrames<T1, T2, T3>(float frames, Action<T1, T2, T3> action, T1 arg1, T2 arg2, T3 arg3)
        {
            int pf = 0;
            while (pf < frames)
            {
                yield return null;
                pf++;
            }
            action.Invoke(arg1, arg2,arg3);
        }

        #endregion

        #region Other

        /// <summary>
        /// Yielding this will result in waiting an amount of time
        /// </summary>
        public static object WaitForSeconds(float time)
        {
            return Coroutine.WaitForSeconds(time);
        }

        #endregion

    }
}
