using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    /*
    /// <summary>
    /// Add this to the scene to add view independent entites (entities remain in the same position of the screen).
    /// (Handles adding and removing entities from scene.)
    /// </summary>
    [Obsolete]
    public class UIRenderer : Renderer
    {

        #region Fields

        public BlendState BlendState;
        public SamplerState SamplerState;
        public Effect Effect;
        public Camera Camera;

        private List<Entity> entities;

        #endregion

        #region Constructors

        public UIRenderer(int layerDepth = 10000)
        {
            BlendState = BlendState.AlphaBlend;
            SamplerState = SamplerState.LinearClamp;
            Camera = new Camera();
            entities = new List<Entity>();
            depthLayer = layerDepth;
        }

        #endregion

        #region Overriden

        public override void BeforeRender(Scene scene)
        {
        }
        public override void AfterRender(Scene scene)
        {
        }

        public override void Render(Scene scene)
        {
            Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState, SamplerState, DepthStencilState.None, RasterizerState.CullNone, Effect, Camera.Matrix * Base.ScreenMatrix);
            
            foreach (var entity in entities)
                if (entity.Visible)
                    entity.Render();

            if (Base.Commands.Open && Base.Instance.IsUIDebugOn)
                foreach (var entity in entities)
                    entity.DebugRender(Camera);

            Draw.SpriteBatch.End();
        }
        
        #endregion

        #region Functions
        
        // Text
        public void Add(string text, Vector2 position)
        {
            Add(text, position, Color.White, Draw.DefaultFont);
        }
        public void Add(string text, Vector2 position, Color color)
        {
            Add(text, position, color, Draw.DefaultFont);
        }
        public void Add(string text, Vector2 position, Color color, SpriteFont font)
        {
            Entity ent = new Entity();
            Text txt = new Text(font, text, position, color);

            ent.Add(txt);
            Add(ent);
        }
        
        // Sprites
        public void Add(DefaultPlazmaSprite sprite, Vector2 position)
        {
            Entity ent = new Entity();
            ent.Position = position;
            ent.Add(sprite);
            Add(ent);
        }
        public void Add(Image image, Vector2 position)
        {
            Entity ent = new Entity();
            ent.Position = position;
            ent.Add(image);
            Add(ent);
        }
        public void Add(Sprite sprite, Vector2 position)
        {
            Entity ent = new Entity();
            ent.Position = position;
            ent.Add(sprite);
            Add(ent);
        }
        public void Add<T>(Sprite<T> spriteAnim, Vector2 position) where T: struct, System.IComparable, System.IFormattable
        {
            Entity en = new Entity();
            en.Position = position;
            en.Add(spriteAnim);
            Add(en);
        }

        // Entities
        public void Add(Entity ent)
        {
            if (!entities.Contains(ent))
            {
                var prevScene = ent.Scene;
                ent.SetScene(Base.Scene);
                ent.Depth += depthLayer;
                ent.SetScene(prevScene);
                entities.Add(ent);
            }
        }
        public void Remove(Entity ent)
        {
            if (entities.Contains(ent))
                entities.Remove(ent);
        }

        // UI Elements
        public void Add(UIElement elem)
        {
            if (!entities.Contains(elem))
            {
                //var prevScene = elem.Scene;
                Base.Scene.Add(elem);
                elem.SetScene(Base.Scene);
                elem.Depth += depthLayer;
                Base.Schedule(0.0001f, false, t => { elem.SetRenderer(this); });
                //elem.SetScene(prevScene);
                entities.Add(elem);
            }
        }
        public void Remove(UIElement elem)
        {
            if (entities.Contains(elem))
            {
                elem.RemoveChildrenFromRenderer(this);
                entities.Remove(elem);
            }
        }

        #endregion

    }
    */
}
