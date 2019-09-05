using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Interfaces
{
    /// <summary>
    /// Interface that can be attached to Scenes so they can respond to events and be run in the background
    /// </summary>
    public interface IBgSceneEvents
    {
        /// <summary>
        /// Executed once the scene is added to the background
        /// </summary>
        void OnSceneAddedToBackground();
        
        /// <summary>
        /// Executed once the scene is removed from the background
        /// </summary>
        void OnSceneRemovedFromBackground();
    }
}
