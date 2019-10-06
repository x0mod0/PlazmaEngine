using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Interfaces
{
    public interface IRenderable
    {
        
        bool Visible { get; set; }

        void Render();
    }
}
