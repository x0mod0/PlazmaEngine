using Plazma.Interfaces;
using Plazma.Interfaces.CoroutinesAndTimers;
using Plazma.Utilities.Universal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.CoroutinesAndTimers
{
    public class TimerManager : IUpdatableController
    {
        List<Timer> _timers = new List<Timer>();


        void IUpdatableController.Update()
        {
            for (var i = _timers.Count - 1; i >= 0; i--)
            {
                // tick our timer. if it returns true it is done so we remove it
                if (_timers[i].tick())
                {
                    _timers[i].unload();
                    _timers.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// schedules a one-time or repeating timer that will call the passed in Action
        /// </summary>
        /// <param name="timeInSeconds">Time in seconds.</param>
        /// <param name="repeats">If set to <c>true</c> repeats.</param>
        /// <param name="context">Context.</param>
        /// <param name="onTime">On time.</param>
        internal ITimer schedule(float timeInSeconds, bool repeats, object context, Action<ITimer> onTime)
        {
            var timer = Pool<Timer>.obtain();
            timer.initialize(timeInSeconds, repeats, context, onTime);
            _timers.Add(timer);

            return timer;
        }

        public bool Removable()
        {
            return false;
        }
    }
}
