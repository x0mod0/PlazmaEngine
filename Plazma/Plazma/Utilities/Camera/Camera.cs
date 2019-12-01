using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Utilities;
using System;

namespace Plazma
{

    /// <summary>
    /// The camera that displays the portion of the screen. There should be at least one for a screen to be rendered.
    /// </summary>
    public class Camera
    {
        #region Fields

        private Matrix matrix = Matrix.Identity;
        private Matrix inverse = Matrix.Identity;
        private bool changed;

        private Vector2 position = Vector2.Zero;
        private Vector2 zoom = Vector2.One;
        private Vector2 orientation = Vector2.One;
        private Vector2 origin = Vector2.Zero;
        private float angle = 0;
        internal bool cameraShaking = false;

        public Viewport Viewport;
        public readonly CameraTarget Target;
        public readonly CameraModifier Modify;

        #endregion

        public Camera()
        {
            Viewport = new Viewport();
            Viewport.Width = Base.Width;
            Viewport.Height = Base.Height;
            UpdateMatrices();

            Target = new CameraTarget(this);
            Modify = new CameraModifier(this);
        }

        public Camera(int width, int height)
        {
            Viewport = new Viewport();
            Viewport.Width = width;
            Viewport.Height = height;
            UpdateMatrices();

            Target = new CameraTarget(this);
            Modify = new CameraModifier(this);
        }

        #region Helpers

        public override string ToString()
        {
            return "Camera:\n\tViewport: { " + Viewport.X + ", " + Viewport.Y + ", " + Viewport.Width + ", " + Viewport.Height +
                " }\n\tPosition: { " + position.X + ", " + position.Y +
                " }\n\tOrigin: { " + origin.X + ", " + origin.Y +
                " }\n\tZoom: { " + zoom.X + ", " + zoom.Y +
                " }\n\tAngle: " + angle;
        }

        private void UpdateMatrices()
        {
            matrix = Matrix.Identity *
                    Matrix.CreateTranslation(new Vector3(-new Vector2((int)Math.Floor(position.X), (int)Math.Floor(position.Y)), 0)) *
                    Matrix.CreateRotationZ(angle) *
                    Matrix.CreateScale(new Vector3(Zoom*Orientation.X, Zoom*Orientation.Y, 1)) *
                    Matrix.CreateTranslation(new Vector3(new Vector2((int)Math.Floor(origin.X), (int)Math.Floor(origin.Y)), 0));

            inverse = Matrix.Invert(matrix);

            changed = false;
        }

        public void CopyFrom(Camera other)
        {
            position = other.position;
            origin = other.origin;
            angle = other.angle;
            zoom = other.zoom;
            changed = true;
        }

        #endregion

        #region Getters and setters

        #region Matrices

        public Matrix Matrix
        {
            get
            {
                if (changed)
                    UpdateMatrices();
                return matrix;
            }
        }

        public Matrix Inverse
        {
            get
            {
                if (changed)
                    UpdateMatrices();
                return inverse;
            }
        }

        public Vector2 Position
        {
            get { return position; }
            set
            {
                changed = true;
                position = value;
            }
        }

        public Vector2 Origin
        {
            get { return origin; }
            set
            {
                changed = true;
                origin = value;
            }
        }

        #endregion

        #region Properties

        public float X
        {
            get { return position.X; }
            set
            {
                changed = true;
                position.X = value;
            }
        }

        public float Y
        {
            get { return position.Y; }
            set
            {
                changed = true;
                position.Y = value;
            }
        }

        public float Zoom
        {
            get { return zoom.X; }
            internal set
            {
                changed = true;
                zoom.X = zoom.Y = value;
            }
        }

        public float Angle
        {
            get { return angle; }
            internal set
            {
                changed = true;
                angle = value;
            }
        }

        public float Left
        {
            get
            {
                if (changed)
                    UpdateMatrices();
                return Vector2.Transform(Vector2.Zero, Inverse).X;
            }

            set
            {
                if (changed)
                    UpdateMatrices();
                X = Vector2.Transform(Vector2.UnitX * value, Matrix).X;
            }
        }

        public float Right
        {
            get
            {
                if (changed)
                    UpdateMatrices();
                return Vector2.Transform(Vector2.UnitX * Viewport.Width, Inverse).X;
            }

            set
            {
                throw new NotImplementedException();
            }
        }

        public float Top
        {
            get
            {
                if (changed)
                    UpdateMatrices();
                return Vector2.Transform(Vector2.Zero, Inverse).Y;
            }

            set
            {
                if (changed)
                    UpdateMatrices();
                Y = Vector2.Transform(Vector2.UnitY * value, Matrix).Y;
            }
        }

        public float Bottom
        {
            get
            {
                if (changed)
                    UpdateMatrices();
                return Vector2.Transform(Vector2.UnitY * Viewport.Height, Inverse).Y;
            }

            set
            {
                throw new NotImplementedException();
            }
        }

        public Vector2 ViewportSize
        {
            get
            {
                return new Vector2(Viewport.Width, Viewport.Height);
            }
        }

        public Vector2 Orientation
        {
            get
            {
                return orientation;
            }
            internal set
            {
                changed = true;
                orientation = value;
            }
        }

        #endregion

        public Rectangle CameraBox
        {
            get
            {
                return new Rectangle((int)Left, (int)Top, (int)(Right - Left), (int)(Bottom - Top));
            }
        }

        #endregion

        #region Utils

        #region Position manipulation

        public void CenterOrigin()
        {
            origin = new Vector2((float)Viewport.Width / 2, (float)Viewport.Height / 2);
            changed = true;
        }

        public void RoundPosition()
        {
            position.X = (float)Math.Round(position.X);
            position.Y = (float)Math.Round(position.Y);
            changed = true;
        }

        #endregion

        #region Position conversion

        public Vector2 ScreenToCamera(Vector2 position)
        {
            return Vector2.Transform(position, Inverse);
        }

        public Vector2 CameraToScreen(Vector2 position)
        {
            return Vector2.Transform(position, Matrix);
        }

        #endregion

        #region Approaching

        public void Approach(Vector2 position, float ease)
        {
            Position += (position - Position) * ease;
        }

        public void Approach(Vector2 position, float ease, float maxDistance)
        {
            Vector2 move = (position - Position) * ease;
            if (move.Length() > maxDistance)
                Position += Vector2.Normalize(move) * maxDistance;
            else
                Position += move;
        }

        public void InstantPosition()
        {
            if (Target == null)
                return;

            Target.InstantPosition();
        }

        #endregion

        #region Other

        public bool InsideCameraView(Entity entity)
        {
            if (entity.Collider == null)
                return InsideCameraView(entity.Position);

            return entity.ColliderToRect().IsInsideRectangle(CameraBox);
        }

        public bool InsideCameraView(Entity entity, int edgeTolerance)
        {
            if (entity.Collider == null)
                return InsideCameraView(entity.Position, edgeTolerance);

            Rectangle rect = CameraBox;
            rect.X -= edgeTolerance;
            rect.Width += edgeTolerance;
            rect.Y -= edgeTolerance;
            rect.Height += edgeTolerance;

            return entity.ColliderToRect().IsInsideRectangle(rect);
        }

        public bool InsideCameraView(Vector2 position)
        {
            return CameraBox.IsInsideRectangle(position);
        }

        public bool InsideCameraView(Vector2 position, int edgeTolerance)
        {
            Rectangle rect = CameraBox;
            rect.X -= edgeTolerance;
            rect.Width += edgeTolerance;
            rect.Y -= edgeTolerance;
            rect.Height += edgeTolerance;

            return rect.IsInsideRectangle(position);
        }

        #endregion

        #endregion

    }
}
