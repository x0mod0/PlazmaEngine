using Microsoft.Xna.Framework.Graphics;
using Plazma.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Renderers
{
    /// <summary>
    /// Renderer which renders a list of objects of a speciif type.
    /// </summary>
    /// <typeparam name="T">Type of objects to accept to render</typeparam>
    public class TypeRenderer<T> : Renderer where T:IRenderable
    {

        #region Fields

        protected readonly List<T> renderables;

        public SamplerState SamplerState;
        public Camera Camera;
        public BlendState BlendState;
        public Effect Effect;

        #endregion

        #region Ctors

        public TypeRenderer()
        {
            renderables = new List<T>();
            BlendState = BlendState.AlphaBlend;
            SamplerState = SamplerState.LinearClamp;
            Camera = new Camera();
        }

        #endregion

        #region Rendering

        public override void BeforeRender(Scene scene)
        {

        }

        public override void Render(Scene scene)
        {          

            Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState, SamplerState, DepthStencilState.None, RasterizerState.CullNone, Effect, Camera.Matrix * Base.ScreenMatrix);

            foreach (T obj in renderables)
            {
                if (obj.Visible)
                    obj.Render();
                if (Base.Instance.IsDebugOn)
                    scene.Entities.DebugRender(Camera);
            }

            Draw.SpriteBatch.End();

        }

        public override void AfterRender(Scene scene)
        {

        }

        #endregion

        #region Functions

        public void Add(T renderable)
        {
            if (!renderables.Contains(renderable))
                renderables.Add(renderable);
        }

        public void Remove(T renderable)
        {
            if (renderables.Contains(renderable))
                renderables.Remove(renderable);
        }

        public bool Has(T renderable)
        {
            return renderables.Contains(renderable);
        }

        public void ClearAll()
        {
            renderables.Clear();
        }

        public List<T> GetAll()
        {
            return renderables;
        }

        #endregion

    }
}
