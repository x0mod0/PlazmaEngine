using Plazma.Colliders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    /// <summary>
    /// Extends the functionality of the object making it interact with other objects
    /// </summary>
    public interface ITriggerable
    {

        /// <summary>
        /// Triggered once an Entity enters the object. 
        /// </summary>
        void OnTriggerEnter(Collider collider);
        /// <summary>
        /// Triggered once an Entity is inside the object.
        /// </summary>
        /// <param name="entity"></param>
        void OnTriggerStay(Collider collider);
        /// <summary>
        /// Triggered once an Entity leaves the object.
        /// </summary>
        /// <param name="entity"></param>
        void OnTriggerExit(Collider collider);

    }
}
