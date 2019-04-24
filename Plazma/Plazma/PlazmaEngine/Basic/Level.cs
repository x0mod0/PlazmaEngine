using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Level : Scene
    {

        #region Fields

        #region Collections

        protected Dictionary<string, Camera> Cameras;

        #endregion

        #region References

        private Camera _camera;
        public AllRenderer Renderer { get; protected set; }

        #endregion

        #region Values

        public Vector2 TopLeft { get; protected set; }
        public int RoomWidth { get; protected set; }
        public int RoomHeight { get; protected set; }

        #endregion

        #endregion

        #region Constructors, setters and getters
        
        public Level()
        {
            // Initialize with main stuff
            Base.Instance.SetClearColor(Color.Black);
            Renderer = new AllRenderer();
            Add(Renderer);
            Cameras = new Dictionary<string, Camera>();

            // Set default room size
            TopLeft = Vector2.Zero;
            RoomWidth = 360;
            RoomHeight = 180;

            // Add default camera
            Camera defaultCamera = new Camera(Base.Width, Base.Height);
            defaultCamera.CenterOrigin();
            defaultCamera.Zoom = 1f;
            AddNamedCamera("default", defaultCamera);
            SetCamera(defaultCamera);
        }

        public Camera Camera
        {
            get { return _camera; }
            private set
            {
                if (value != null)
                {
                    if (_camera != null && _camera.Target != null)
                        Remove(_camera.Target);
                    _camera = value;
                    Add(_camera.Target);
                    if (Renderer != null)
                        Renderer.Camera = _camera;
                }
            }
        }

        public Vector2 RoomSize
        {
            get
            {
                return new Vector2(RoomWidth, RoomHeight);
            }
        }

        #endregion

        #region Functions

        #region Scene functions

        public List<Actor> GetAllActors()
        {
            return Entities.FindAll<Actor>();
        }

        public T GetFirstActorAs<T>() where T : Actor
        {
            foreach (Actor a in GetAllActors())
            {
                if (a is T)
                    return (a as T);
            }
            return null;
        }

        public void SetWorldSize(int width, int height)
        {
            SetWorldSize(new Vector2(width, height));
        }

        public void SetWorldSize(Vector2 size)
        {
            RoomWidth = (int)size.X;
            RoomHeight = (int)size.Y;
        }

        public void SetTopLeftCorner(Vector2 point)
        {
            TopLeft = point;
        }

        #endregion

        #region Camera functions

        public Camera AddNamedCamera(string name, Camera camera)
        {
            if (Cameras.ContainsKey(name))
            {
                Cameras[name].Angle = camera.Angle;
                Cameras[name].Position = camera.Position;
                Cameras[name].Zoom = camera.Zoom;
                Cameras[name].Origin = camera.Origin;
            }
            else
                Cameras.Add(name, camera);

            return camera;
        }

        public Camera AddNamedCamera(string name, Vector2 size, Vector2 position, float zoom = 1f, float angle = 0f, bool centerOrigin = false)
        {
            Camera cam = new Camera((int)size.X, (int)size.Y);
            cam.Position = position;
            cam.Zoom = zoom;
            cam.Angle = angle;
            if (centerOrigin)
                cam.CenterOrigin();
            AddNamedCamera(name, cam);
            return cam;
        }

        public void SetCamera(string name)
        {
            if (Cameras.ContainsKey(name))
            {
                Cameras.TryGetValue(name, out Camera c);
                if (c != null)
                    Camera = c;
            }
        }

        public void SetCamera(Camera camera)
        {
            if (camera != null)
                Camera = camera;
        }

        public Camera GetCamera(string name)
        {
            if (Cameras.ContainsKey(name))
            {
                Cameras.TryGetValue(name, out Camera c);
                if (c != null)
                    return c;
            }
            return null;
        }

        #endregion

        #endregion

    }

}

/*

Test particle systems and make some texture prefabs to use (8 and/or 16 px)

Add transition system (and learn to use it)
Add DataStores (Nez.Persistence) - name it: DataVault
Add effects (and learn to use them)
    
*/
