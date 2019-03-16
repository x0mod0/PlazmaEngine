using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Plazma.Colliders;
using Plazma.Utilities.MathUtils;
using Plazma.Utilities.Universal.Easing;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Scene2: Level
    {
        Player player;
        int ang = 1;

        public override void Begin()
        {
            base.Begin();
            
            // Add the player
            player = new Player(new Vector2(50, 30));
            Add(player);
            
            // Add walls
            AddRoomWallBorder();

            // Set the camera stuff
            Camera.Target.Position = new Vector2(Base.Width, Base.Height) / 2;
            Camera.Target.SetLevelViewPadding(128, 64);
            Camera.Target.SetTarget(player,true);
            

            // Camera locker
            CameraViewLocker locker = new CameraViewLocker(120, 64);
            locker.Position = new Vector2(Base.Width / 2, Base.Height / 2);
            locker.SetLockState(CameraViewLocker.LockState.LockAndCenterView);
            Add(locker);

            //Add player vertical follower
            Actor follower = new Actor(new Vector2(Base.Width + 32, Base.Height / 2));
            var spp = new DefaultPlazmaSprite(16, 16);
            spp.SetColor(Color.DarkGoldenrod);
            follower.Add(spp);
            var outUpd = new UpdatableComponent();
            Add(follower);
            follower.Add(outUpd);

            // Particle system
            ParticleSystem ps = new ParticleSystem(40, 20);
            ParticleType pt = new ParticleType();

            //pt.Source = new PTexture(Content.Load<Texture2D>("sprites\\cubes\\white_base"));
            pt.RotationMode = ParticleType.RotationModes.SameAsDirection;
            pt.LifeMax = 50f;
            pt.LifeMin = 2f;
            pt.SizeRange = 10;
            pt.DirectionRange = 360;
            pt.SpeedMin = 10f;
            pt.SpeedMax = 20f;
            pt.ColorMode = ParticleType.ColorModes.Static;
            pt.ScaleOut = true;
            pt.Color = Color.Red;
            ParticleEmitter pe = new ParticleEmitter(ps, pt, player, new Vector2(16,16), new Vector2(20, 20), 60 , 5, 0.05f);
            pe.Visible = true;
            follower.Add(pe);
            // pe.Emit();
            pe.SetEmitType(ParticleEmitter.EmitType.IntervalEmit);
            
            outUpd.OnUpdate += () =>
            {
            
                if (Input.isKeyPressed(Keys.Space))
                {
                    
                }

                follower.Y = player.Y;
                follower.X = Base.Width / 2;
            };
            follower.Depth = 20;

        }

        private void AddRoomWallBorder()
        {
            int size = 16;
            
            for (int i = size / 2; i < Base.Width; i += size)
            {
                var topRow = new Vector2(i, size / 2);
                var sol = new Solid(topRow);
                DefaultPlazmaSprite spr = new DefaultPlazmaSprite(size, size);
                spr.SetColor(Color.Gray);
                sol.Add(spr);
                sol.Collider = new Hitbox(size, size, size / 2, size / 2);
                Add(sol);
                var bottomRow = new Vector2(i, Base.Height - size / 2);
                var sol2 = new Solid(bottomRow);
                DefaultPlazmaSprite spr2 = new DefaultPlazmaSprite(size, size);
                spr2.SetColor(Color.Gray);
                sol2.Add(spr2);
                sol2.Collider = new Hitbox(size, size, size / 2, size / 2);
                Add(sol2);

                // Collisions
                sol.Tag = GAccess.SolidTag;
                sol2.Tag = GAccess.SolidTag;
            }
            for(int i=size/2+size; i< Base.Height; i+=size)
            {
                var left = new Vector2(size / 2, i);
                var sol = new Solid(left);
                DefaultPlazmaSprite spr = new DefaultPlazmaSprite(size, size);
                spr.SetColor(Color.Gray);
                sol.Add(spr);
                sol.Collider = new Hitbox(size, size, size / 2, size / 2);
                Add(sol);
                var right = new Vector2(Base.Width - size / 2, i);
                var sol2 = new Solid(right);
                DefaultPlazmaSprite spr2 = new DefaultPlazmaSprite(size, size);
                spr2.SetColor(Color.Gray);
                sol2.Add(spr2);
                sol2.Collider = new Hitbox(size, size, size / 2, size / 2);
                Add(sol2);

                // Collisions
                sol.Tag = GAccess.SolidTag;
                sol2.Tag = GAccess.SolidTag;
            }
        }
        
    }



}

