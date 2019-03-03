using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Scene2: Level
    {
        Actor player;
        int moveSpeed = 4;

        public override void Begin()
        {
            base.Begin();
            Camera.Zoom = 1f;
            //Camera.Angle = 1;

            // Add the player
            player = new Actor(new Vector2(50, 30));
            var spr = new DefaultPlazmaSprite(16, 16);
            spr.SetColor(Color.Blue);
            player.Add(spr);
            Add(player);
            var playerUpdate = new UpdatableComponent();
            player.Add(playerUpdate);
            playerUpdate.OnUpdate += () =>
            {
                
                player.MoveX(Input.HorizontalAxisKeyboardValue() * moveSpeed, null);
                player.MoveY(Input.VerticalAxisKeyboardValue() * moveSpeed, null);

            };
            player.Collider = new Hitbox(16, 16, 8, 8);

            Camera.CameraTarget.SetTarget(player);
            Camera.CameraTarget.SetLevelViewPadding(128, 64);
            
            AddRoomWallBorder();

            Actor outside = new Actor(new Vector2(Base.Width + 32, Base.Height / 2));
            var spp = new DefaultPlazmaSprite(16, 16);
            spp.SetColor(Color.DarkGoldenrod);
            outside.Add(spp);
            var outUpd = new UpdatableComponent();
            Add(outside);
            outside.Add(outUpd);
            outUpd.OnUpdate += () =>
            {
                string msg = "Van!";
                if (outside.InsideCameraView())
                    msg = "Unutar!";
                Console.WriteLine(msg);
            };

            // Camera locker
            CameraViewLocker locker = new CameraViewLocker(120, 64);
            locker.Position = new Vector2(Base.Width / 2, Base.Height / 2);
            locker.SetLockState(CameraViewLocker.LockState.LockAndCenterView);
            Add(locker);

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
