using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Interfaces
{
    /// <summary>
    /// Interface added to an object so it can be attached to the 'Base' class
    /// </summary>
    public interface IUpdatableController
    {
        /// <summary>
		/// Update is called just before updating the current scene
		/// </summary>
		void Update();

        /// <summary>
        /// Can the controller be removed after being attached
        /// </summary>
        /// <returns></returns>
        bool Removable();


    }
}
