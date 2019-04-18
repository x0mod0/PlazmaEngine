using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    /// <summary>
    /// Locks the camera view if the camera target is inside it's range.
    /// </summary>
    [UndisablableEntity]
    public class CameraViewLocker : Entity
    {
        #region Fields
        public enum LockState { LockView = 1, LockAndCenterView };

        LockState lockState; // Should the view be just locked or centered
        Vector2 Size;

        // Fixes a weird bug
        int offsetFix = 16;

        #endregion

        public CameraViewLocker(int width = 320, int height = 180)
        {
            Collidable = false; // Dont interact with this
            Visible = false; // Dont render self
            Size = new Vector2(width, height);
            lockState = LockState.LockView;
        }

        #region Getters and setters

        #region Setters

        public void SetLockState(LockState state)
        {
            lockState = state;
        }
        
        public void SetSize(int width=320, int height = 180)
        {
            Size = new Vector2(width, height);
        }

        #endregion

        #region Getters

        public LockState GetLockState()
        {
            return lockState;
        }

        public Vector2 GetSize()
        {
            return Size;
        }

        public int GetWidth()
        {
            return (int)Size.X;
        }

        public int GetHeight()
        {
            return (int)Size.Y;
        }

        public Vector2 GetHalfSize()
        {
            return GetSize() / 2;
        }

        public int GetHalfWidth()
        {
            return GetWidth() / 2;
        }

        public int GetHalfHeight()
        {
            return GetHeight() / 2;
        }

        public Rectangle CenteredBox
        {
            get
            {
                return new Rectangle(Position.ToPoint() - GetHalfSize().ToPoint(), GetSize().ToPoint());
            }
        }

        public Rectangle NormalBox
        {
            get
            {
                return new Rectangle(Position.ToPoint(), GetSize().ToPoint());
            }
        }
        
        #endregion

        #endregion

        #region Functions
        
        public Vector2 GetLockPosition()
        {
            return Position + new Vector2(offsetFix);
        }

        public bool InsideRegion(Vector2 position)
        {
            return CenteredBox.IsInsideRectangle(position);   
        }

        public override void DebugRender(Camera camera)
        {
            base.DebugRender(camera);
            Draw.HollowRect((CenteredBox.Location + new Point(offsetFix)).ToVector2(), CenteredBox.Width, CenteredBox.Height, Color.DeepPink);
        }

        #endregion

    }
}
