using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Plazma
{

    internal class TestGame : Base
    {
        public TestGame()
        {
            
        }

        protected override void Initialize()
        {
            base.Initialize();

            Scene1 scene = new Scene1();
            SetScene(scene);
        }

        protected override void Update(GameTime gameTime)
        {

            base.Update(gameTime);
        }
    }
}
