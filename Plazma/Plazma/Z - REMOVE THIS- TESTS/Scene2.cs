using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Scene2: Scene
    {
        public override void Begin()
        {
            base.Begin();
            Base.Instance.SetClearColor(Color.Green);


        }


    }
}
