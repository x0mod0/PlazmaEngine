using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Interfaces
{

    /// <summary>
    /// Objects which are updated independent from any scene should be marked with this interface.
    /// Objects are only updated, not rendered. This doesn't prevent the object from being added to a scene.
    /// If you want objects to be rendered, they should be added to a scene first.
    /// </summary>
    public interface IScenelessObject
    {
        /// <summary>
        /// Called before the Scene update
        /// </summary>
        void BeforeGlobalUpdate();
        /// <summary>
        /// Called after Scene update
        /// </summary>
        void AfterGlobalUpdate();
        /// <summary>
        /// Called before the scene starts rendering (even for background scenes if requested).
        /// If rendering should occur on a specific scene, that should be handled inside the method.
        /// </summary>

        void OnAddedToSystem();
        /// <summary>
        /// Called after the object was removed from the game system
        /// </summary>
        void OnRemovedFromSystem();
    }
}
