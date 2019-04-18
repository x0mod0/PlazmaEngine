using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Utilities.CoroutinesAndTimers;
using Plazma.Utilities.Managers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    internal class Scene1 : Scene
    {

        public override void Begin()
        {
            base.Begin();
            Base.Instance.SetClearColor(Color.Red);

            Base.ViewPadding = -20;

            Base.ScheduleOnce(2, this, t => { Base.Instance.SetScene(new Scene2()); });
            Add(new AllRenderer());

            Entity e = new Entity(new Vector2(20, 20));
            e.Add(new DefaultPlazmaSprite());
            Add(e);

        }
        
    }
}
