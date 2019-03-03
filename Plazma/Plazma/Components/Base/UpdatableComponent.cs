using Plazma.Components;
using Plazma.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class UpdatableComponent : Component, IUpdatable
    {
        #region Fields

        // Update Actions
        public Action OnBeforeUpdate;
        public Action OnUpdate;
        public Action OnAfterUpdate;

        #endregion

        public UpdatableComponent() : base(true, false)
        {
        }

        #region Behaviours

        /// <summary>
        /// Called after the update event.
        /// </summary>
        public virtual void AfterUpdate()
        {
            OnAfterUpdate?.Invoke();
        }

        /// <summary>
        /// Called before the update event.
        /// </summary>
        public virtual void BeforeUpdate()
        {
            OnBeforeUpdate?.Invoke();
        }

        /// <summary>
        /// Called along with the instance update method
        /// </summary>
        public override void Update()
        {
            base.Update();
            OnUpdate?.Invoke();
        }

        #endregion

        #region Functions
        
        #endregion

    }
}
