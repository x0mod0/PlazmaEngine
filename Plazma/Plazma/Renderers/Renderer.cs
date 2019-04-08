using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public abstract class Renderer
    {
        public int depthLayer { get; internal set; } = 0;
        public bool Visible = true;

        public virtual void Update(Scene scene) { }
        public virtual void BeforeRender(Scene scene) { }
        public virtual void Render(Scene scene) { }
        public virtual void AfterRender(Scene scene) { }
    }
}
