using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Plazma.Colliders;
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

        public Player(Vector2 position) : base(position)
        {
            // Collider
            Collider = new Hitbox(16, 16, 8, 8);

            // Enable triggers
            EnableTriggering();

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

        public override void OnTriggerEnter(Collider collider)
        {
            base.OnTriggerEnter(collider);
            Console.WriteLine("Entered collision!");
        }

        public override void OnTriggerStay(Collider collider)
        {
            base.OnTriggerStay(collider);
            Console.WriteLine("Inside collision!");
        }

        public override void OnTriggerExit(Collider collider)
        {
            base.OnTriggerExit(collider);
            Console.WriteLine("Exited collision!");
        }

    }
}
