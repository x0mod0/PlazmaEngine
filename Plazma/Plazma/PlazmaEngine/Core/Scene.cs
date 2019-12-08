using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input.Touch;
using Plazma.Interfaces;
using Plazma.UI;
using Plazma.Utilities;
using Plazma.Utilities.Managers;
using Plazma.Utilities.Other;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Plazma
{
    public class Scene : IUpdatable, IEnumerable<Entity>, IEnumerable
    {

        #region Fields

        #region Scene vars

        public readonly List<TouchLocation> LocalTouches = new List<TouchLocation>(4);

        public RenderTarget2D SceneTexture; // Scene is drawn to this texture

        public bool Paused;
        public bool Focused { get; protected set; }
        public float TimeActive;
        public float RawTimeActive;

        #endregion

        #region Actions

        public event Action OnEndOfBeforeUpdate;
        public event Action OnEndOfUpdate;
        public event Action OnEndOfAfterUpdate;
        public event Action OnEndOfFrame;

        #endregion

        #region Collections
        Dictionary<int, double> actualDepthLookup;
        #endregion

        #region References

        /// <summary>
        /// Used to check whether a time interval has passed since the scene start.
        /// </summary>
        public SceneIntervals IntervalCheck { get; protected set; }
        /// <summary>
        /// The collection of entities.
        /// </summary>
        public EntityList Entities { get; private set; }
        /// <summary>
        /// The collection of all renderers (not including GUI renderers)
        /// </summary>
        public RendererList Renderers { get; private set; }
        /// <summary>
        /// Entity used for special tasks.
        /// </summary>
        public Entity HelperEntity { get; private set; }
        /// <summary>
        /// Keeps track of all entities inside the scene.
        /// </summary>
        public Tracker Tracker { get; private set; }
        /// <summary>
        /// List of tags of entities inside this scene
        /// </summary>
        public TagLists TagLists { get; private set; }
        /// <summary>
        /// Collection of functions that are used by the scene to check collisions.
        /// </summary>
        public SceneCollisionChecker CheckCollision;
        /// <summary>
        /// The collection of all gui renderers, represented as layers
        /// </summary>
        public GUIManager GUI;
        /// <summary>
        /// Collection of project content
        /// </summary>
        public readonly PContentManager Content;

        #endregion

        #region Camera

        private Camera _camera;

        public Camera Camera
        {
            get { return _camera; }
            protected set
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

        public DefaultRenderer Renderer { get; protected set; }


        #endregion

        #endregion

        #region Constructors, setters and getters

        public Scene()
        {
            Paused = false;
            Focused = false;
            TimeActive = 0f;
            RawTimeActive = 0f;

            Content = new PContentManager();
            Tracker = new Tracker();
            TagLists = new TagLists();
            IntervalCheck = new SceneIntervals(this);
            Entities = new EntityList(this);
            Renderers = new RendererList(this);
            GUI = new GUIManager(this);
            CheckCollision = new SceneCollisionChecker(this);

            actualDepthLookup = new Dictionary<int, double>();
            HelperEntity = new Entity();
            Add(HelperEntity);

            SceneTexture = new RenderTarget2D(Base.Graphics.GraphicsDevice, Base.ViewWidth, Base.ViewHeight);
        }

        public void SetActualDepth(Entity entity)
        {
            const double theta = .000001f;

            double add = 0;
            if (actualDepthLookup.TryGetValue(entity.depth, out add))
                actualDepthLookup[entity.depth] += theta;
            else
                actualDepthLookup.Add(entity.depth, theta);
            entity.actualDepth = entity.depth - add;

            //Mark lists unsorted
            Entities.MarkUnsorted();
            for (int i = 0; i < BitTag.TotalTags; i++)
                if (entity.TagCheck(1 << i))
                    TagLists.MarkUnsorted(i);
        }

        /// <summary>
        /// Quick access to entire tag lists of Entities. Result will never be null
        /// </summary>
        /// <param name="tag">The tag list to fetch</param>
        /// <returns></returns>
        public List<Entity> this[BitTag tag]
        {
            get
            {
                return TagLists[tag.ID];
            }
        }

        #endregion

        #region Virtuals

        #region Lifecycle

        public virtual void Begin()
        {
            Focused = true;
            foreach (Entity entity in Entities)
                entity.OnSceneBegin();
        }

        public virtual void End()
        {
            Focused = false;

            foreach (Entity entity in Entities)
                entity.OnSceneEnd();

            Content.Dispose();
            SceneTexture.Dispose();
            CleanUp();
        }

        /// <summary>
        /// Clean all resources
        /// </summary>
        private void CleanUp()
        {
            GUI.RemoveAll();
            GUI = null;
            Entities.ForceRemoveAll();
            Entities = null;
            // Null the references
            IntervalCheck.SetScene(null);
            IntervalCheck = null;
        }

        /// <summary>
        /// Called when the current scene is reset. Note that this function is called first and then all the instance functions.
        /// </summary>
        public virtual void OnReset()
        {
        }

        #endregion

        #region Updatable

        /// <summary>
        /// Method that is called before the BeforeUpdate() to consume the data sent
        /// from different scenes working in the background, if any.
        /// </summary>
        /// <param name="data">List of data bundles from different background scenes.
        /// (Note: To get from which scene was the DataBundle sent, check the key 'fromScene')</param>
        public virtual void GetDataFromBgScenes(List<DataBundle> data)
        {
        }

        /// <summary>
        /// Method that is called before Update() used mainly for early preparations.
        /// </summary>
        public virtual void BeforeUpdate()
        {
            if (!Paused)
                TimeActive += Base.DeltaTime;
            RawTimeActive += Base.RawDeltaTime;

            if (Input.Touch.IsConnected)
            {
                LocalTouches.Clear();
                foreach (var globalTouch in Input.Touch.GlobalTouches)
                {
                    var localTouch = Input.Touch.TranslateToScene(globalTouch, this);
                    if (localTouch != null)
                        LocalTouches.Add(localTouch.Value);
                }
            }

            Entities.UpdateLists();
            TagLists.UpdateLists();
            Renderers.UpdateLists();
            GUI.UpdateLists();

            if (!Paused)
                Entities.BeforeUpdate();

            if (!Paused)
                GUI.BeforeUpdate();

            if (!Paused)
                Entities.LateBeforeUpdate();

            // Then call the assigned action on the end of before update
            if (OnEndOfBeforeUpdate != null)
            {
                OnEndOfBeforeUpdate();
                OnEndOfBeforeUpdate = null;
            }
        }

        /// <summary>
        /// The main scene loop goes here.
        /// </summary>
        public virtual void Update()
        {

            if (!Paused)
            {
                Entities.Update();
                Renderers.Update();
                GUI.Update();
            }

            if (!Paused)
                Entities.LateUpdate();

            // Then call the assigned action on the end of update
            if (OnEndOfUpdate != null)
            {
                OnEndOfUpdate();
                OnEndOfUpdate = null;
            }
        }

        /// <summary>
        /// Method that is called after the Update() used for all kinds of stuff before the
        /// scene is drawn.
        /// </summary>
        public virtual void AfterUpdate()
        {
            // Call the assigned action on the end of after update
            if (OnEndOfAfterUpdate != null)
            {
                OnEndOfAfterUpdate();
                OnEndOfAfterUpdate = null;
            }

            // If the scene isn't paused, call after update method for active entities
            if (!Paused)
                Entities.AfterUpdate();

            if (!Paused)
                GUI.AfterUpdate();

            if (!Paused)
                Entities.LateAfterUpdate();

            // Then call the assigned action on the end of the frame
            if (OnEndOfFrame != null)
            {
                OnEndOfFrame();
                OnEndOfFrame = null;
            }
        }

        /// <summary>
        /// Method that is called just before the frame ends. Used to send data to different
        /// background scenes.
        /// </summary>
        /// <returns>A list of data bundles for every scene. (Note: The destination scene in
        /// the DataBundle should be marked with the key 'toScene'.)</returns>
        public virtual List<DataBundle> SendDataToBgScenes()
        {
            List<DataBundle> data = new List<DataBundle>();

            return data;
        }

        #endregion

        #region Renderable

        public virtual void BeforeRender()
        {
            Renderers.BeforeRender();
        }

        public virtual void Render()
        {
            Renderers.Render();
        }

        public virtual void AfterRender()
        {
            Renderers.AfterRender();
        }

        /// <summary>
        /// Event called at the end of the drawing lifecycle before the GUI is drawn.
        /// Mainly intended for post-processing effects.
        /// </summary>
        public virtual void PostProcessing()
        {
        }

        /// <summary>
        /// Event called at the end of the drawing lifecycle after the GUI is drawn.
        /// Mainly intended for post-processing effects with GUI elements.
        /// </summary>
        public virtual void PostProcessingFinalize()
        {
        }

        #endregion

        #region Graphics Creation/Reseting

        public virtual void HandleGraphicsCreate()
        {
            Entities.HandleGraphicsCreate();
        }

        public virtual void HandleGraphicsReset()
        {
            Entities.HandleGraphicsReset();
        }

        #endregion

        #region Focus

        public virtual void GainFocus()
        {

        }

        public virtual void LoseFocus()
        {

        }

        #endregion

        #endregion

        #region Functions

        #region IEnumerables

        /// <summary>
        /// Allows you to iterate through all Entities in the Scene
        /// </summary>
        /// <returns></returns>
        public IEnumerator<Entity> GetEnumerator()
        {
            return Entities.GetEnumerator();
        }

        /// <summary>
        /// Allows you to iterate through all Entities in the Scene
        /// </summary>
        /// <returns></returns>
        IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Renderer Functions

        internal void RenderGUI()
        {
            GUI.Render();
        }

        /// <summary>
        /// Shortcut function to add a Renderer to the Renderer list
        /// </summary>
        /// <param name="renderer">The Renderer to add</param>
        public void Add(Renderer renderer)
        {
            Renderers.Add(renderer);
        }

        /// <summary>
        /// Shortcut function to remove a Renderer from the Renderer list
        /// </summary>
        /// <param name="renderer">The Renderer to remove</param>
        public void Remove(Renderer renderer)
        {
            Renderers.Remove(renderer);
        }

        #region Shortcuts for basic drawing of primitives without the need of entities

        /// <summary>
        /// After this is called you can start drawing to the batch. You MUST close it
        /// after finished drawing by calling EndBasicDrawing() function.
        /// </summary>
        public void StartBasicDrawing()
        {
            Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp, DepthStencilState.None, RasterizerState.CullNone, null, Base.ScreenMatrix);
        }

        /// <summary>
        /// Closes the drawing batch previously opened with StartBasicDrawing().
        /// </summary>
        public void EndBasicDrawing()
        {
            Draw.SpriteBatch.End();
        }

        #endregion

        #endregion

        #region Entity Functions

        #region Add/Remove functions

        #region UI element adding/removing

        /// <summary>
        /// Add a UI element to the screen to layer 0
        /// </summary>
        public void Add(UIElement uiElement)
        {
            Add(uiElement, 0);
        }

        /// <summary>
        /// Add a UI element to a specific layer.
        /// </summary>
        public void Add(UIElement uiElement, int layer)
        {
            if (GUI != null)
                GUI.Add(uiElement, layer);
        }

        /// <summary>
        /// Tries to find and remove the provided UIElement
        /// </summary>
        /// <param name="uiElement"></param>
        public void Remove(UIElement uiElement)
        {
            if (GUI != null)
                GUI.Remove(uiElement, null);
        }

        /// <summary>
        /// Removes the UIElement from the given layer, if it exists.
        /// </summary>
        public void Remove(UIElement uiElement, int layer)
        {
            if (GUI != null)
                GUI.Remove(uiElement, layer);
        }

        #endregion


        /// <summary>
        /// Shortcut function for adding an Entity to the Scene's Entities list
        /// </summary>
        /// <param name="entity">The Entity to add</param>
        public void Add(Entity entity)
        {
            Entities.Add(entity);
        }

        /// <summary>
        /// Shortcut function for removing an Entity from the Scene's Entities list
        /// </summary>
        /// <param name="entity">The Entity to remove</param>
        public void Remove(Entity entity)
        {
            Entities.Remove(entity);
        }

        /// <summary>
        /// Shortcut function for adding a set of Entities from the Scene's Entities list
        /// </summary>
        /// <param name="entities">The Entities to add</param>
        public void Add(IEnumerable<Entity> entities)
        {
            Entities.Add(entities);
        }

        /// <summary>
        /// Shortcut function for removing a set of Entities from the Scene's Entities list
        /// </summary>
        /// <param name="entities">The Entities to remove</param>
        public void Remove(IEnumerable<Entity> entities)
        {
            Entities.Remove(entities);
        }

        /// <summary>
        /// Shortcut function for adding a set of Entities from the Scene's Entities list
        /// </summary>
        /// <param name="entities">The Entities to add</param>
        public void Add(params Entity[] entities)
        {
            Entities.Add(entities);
        }

        /// <summary>
        /// Shortcut function for removing a set of Entities from the Scene's Entities list
        /// </summary>
        /// <param name="entities">The Entities to remove</param>
        public void Remove(params Entity[] entities)
        {
            Entities.Remove(entities);
        }

        #endregion

        #region Get Entities by tag

        public List<Entity> GetEntitiesByTagMask(int mask)
        {
            List<Entity> list = new List<Entity>();
            foreach (var entity in Entities)
                if ((entity.Tag & mask) != 0)
                    list.Add(entity);
            return list;
        }

        public List<Entity> GetEntitiesExcludingTagMask(int mask)
        {
            List<Entity> list = new List<Entity>();
            foreach (var entity in Entities)
                if ((entity.Tag & mask) == 0)
                    list.Add(entity);
            return list;
        }

        #endregion

        #region Get Entities

        public List<T> GetEntitiesOfType<T>() where T: Entity
        {
            List<T> list = new List<T>();

            foreach (var ent in Entities)
                if (ent is T)
                    list.Add(ent as T);

            return list;
        }

        public T GetFirstEntityAs<T>() where T : Entity
        {
            foreach (Entity e in Entities)
            {
                if (e is T)
                    return (e as T);
            }
            return null;
        }

        #endregion

        #region Get Entities inside Bounds
        
        public List<T> GetEntitiesInsideBounds<T>(RectBounds bounds, bool includeBounds = true) where T: Entity
        {
            List<T> ents = new List<T>();

            var allTs = GetEntitiesOfType<T>().Where(ob=>ob.Active).ToList();

            foreach (T oneT in allTs)
                if (bounds.Contains(oneT.Collider.ColliderToRectBounds, includeBounds))
                    ents.Add(oneT);
                
            return ents;
        }

        public List<T> GetEntitiesInsideBounds<T>(int x1,int y1, int x2, int y2, bool includeBounds = true) where T: Entity
        {
            return GetEntitiesInsideBounds<T>(new RectBounds(x1, y1, x2, y2), includeBounds);
        }
        
        public List<Entity> GetEntitiesInsideBounds(RectBounds bounds, bool includeBounds=true)
        {
            return GetEntitiesInsideBounds<Entity>(bounds, includeBounds);
        }

        public List<Entity> GetEntitiesInsideBounds(int x1, int y1, int x2, int y2, bool includeBounds = true)
        {
            return GetEntitiesInsideBounds<Entity>(new RectBounds(x1, y1, x2, y2), includeBounds);
        }
        #endregion

        #endregion

        #region Other

        /// <summary>
        /// Resets the current scene
        /// </summary>
        public void ResetScene()
        {
            // Call first the scene reset function
            OnReset();

            // Then call the reset function for each entity in the scene
            foreach (var ent in Entities)
                ent.OnSceneReset();
        }

        public T GetAs<T>() where T: Scene
        {
            if (this is T)
                return this as T;
            else
                return null;
        }

        #endregion

        #endregion

    }
}
