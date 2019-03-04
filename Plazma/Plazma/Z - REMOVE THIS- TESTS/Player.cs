using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Plazma.Utilities.Universal.Easing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Player : Actor
    {

        float moveSpeed = 4f;

        public Player(Vector2 position): base(position)
        {
            // Collider
            Collider = new Hitbox(16, 16, 8, 8);

            // Sprite
            var spr = new DefaultPlazmaSprite(16, 16);
            spr.SetColor(Color.Blue);
            Add(spr);
        }

        public override void Added(Scene scene)
        {
            base.Added(scene);
            
            var playerInputLogic = new UpdatableComponent();
            playerInputLogic.OnUpdate += () =>
            {
                if (Base.Commands.Open)
                    return;

                MoveX(Input.HorizontalAxisKeyboardValue() * moveSpeed, null);
                MoveY(Input.VerticalAxisKeyboardValue() * moveSpeed, null);

                if (Input.isKeyPressed(Keys.O))
                    Tween.Position(this, new Vector2(Base.Width, this.Y), 2, EaseFunctions.ExpoInOut, Tween.TweenMode.YoyoLooping);

            };
            Add(playerInputLogic);

        }

    }
}
