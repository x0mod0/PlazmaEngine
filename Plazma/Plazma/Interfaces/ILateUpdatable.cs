using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Interfaces
{
    /// <summary>
    /// Interface that enables entities and components to perform operations after the update events but before they finish
    /// </summary>
    public interface ILateUpdatable
    {
        void LateBeforeUpdate();
        void LateUpdate();
        void LateAfterUpdate();
    }
}
