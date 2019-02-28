using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Interfaces
{
    /// <summary>
    /// Interface that can be attached to Scenes and Entities so they can respond to Updates.
    /// </summary>
    public interface IUpdatable
    {
        void BeforeUpdate();
        void Update();
        void AfterUpdate();
    }
}
