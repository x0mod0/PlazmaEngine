using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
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
    internal class Player : Actor
    {

        enum Animations { Starting = 1, Flashing };
        float moveSpeed = 4f;

        public Player(Vector2 position) : base(position)
        {
            // Collider
            Collider = new Hitbox(16, 16, 8, 8);

            // Enable triggers
            EnableTriggering();
        }

        private void SetSprites()
        {
            /// Call this function after the scene has been created
            /// because we are accessing the scene's content manager
            /// to load our animations (if we dont, an exception is 
            /// thrown)

            /*
            // Default sprite (used for debuging)
            var spr = new DefaultPlazmaSprite(16, 16);
            spr.SetColor(Color.Blue);
            Add(spr);
            */

            /// By default, when an animation is created and played it wont loop or
            /// ping pong. When it is played, once it reaches the final frame it 
            /// stops. When it does that its callback OnAnimationFinished is triggered.
            /// If the animation is looping, when a full loop was done, its callback
            /// OnLoopFinished is triggered. The same goes with the pingpong as the
            /// callback OnPingPongFinished is triggered whether a full pingpong was
            /// completed. Additionaly, the sprite containing all the animations will
            /// call its onAnimationCompletedEvent callback each time a pingpong or
            /// animation is completed (except a loop).

            string folder = "sprites\\cubes\\";
            var Content = Scene.Content;
            
            SpriteAnimation<Animations> animStarting = new SpriteAnimation<Animations>();
            animStarting.AddFrame(Content.Load<Texture2D>(folder + "white_base"));
            animStarting.AddFrame(Content.Load<Texture2D>(folder + "black_base"));
            animStarting.AddFrame(Content.Load<Texture2D>(folder + "white_base"));
            animStarting.AddFrame(Content.Load<Texture2D>(folder + "black_base"));
            animStarting.AddFrame(Content.Load<Texture2D>(folder + "white_base"));
            animStarting.AddFrame(Content.Load<Texture2D>(folder + "black_base"));
            
            animStarting.SetFps(2f);
            animStarting.OnAnimationFinished += (Sprite<Animations> spr) =>
            {
                /// spr is the parent Sprite where this animation belongs
                spr.Play(Animations.Flashing);
            };

            // Flashing animation
            SpriteAnimation<Animations> animFlashing = new SpriteAnimation<Animations>();
            animFlashing.AddFrame(new PTexture(Content.Load<Texture2D>(folder + "red_base")));
            animFlashing.AddFrame(new PTexture(Content.Load<Texture2D>(folder + "blue_base")));
            animFlashing.AddFrame(new PTexture(Content.Load<Texture2D>(folder + "green_base")));
            animFlashing.AddFrame(new PTexture(Content.Load<Texture2D>(folder + "yellow_base")));
            animFlashing.SetFps(1f);
            animFlashing.SetLoop(true);
            animFlashing.OnLoopFinished += par =>
            {
//                par.Play(Animations.Flashing);
                Console.WriteLine("Looped!");
            };


            Sprite<Animations> sprite = new Sprite<Animations>(new PTexture(Content.Load<Texture2D>(folder + "white_base"))); // The constructor is just for setup
            sprite.AddAnimation(Animations.Starting, animStarting);
            sprite.AddAnimation(Animations.Flashing, animFlashing);
            sprite.onAnimationCompletedEvent += lastAnim =>
            {
                // You can define even here the behaviour when the animation was changed
                /*
                if (lastAnim == pstates.normal)
                    sprite.Play(pstates.other);
                */
            };

            // Play the starting animation
            if (!sprite.IsAnimationPlaying(Animations.Starting))
                sprite.Play(Animations.Starting);

            // Add the sprite component to the player entity
            this.Add(sprite);
        }

        public override void Added(Scene scene)
        {
            base.Added(scene);
            SetSprites();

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
