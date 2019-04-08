using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Other
{
    public class RendererList
    {
        private List<int> renderDepths;
        private Dictionary<int, List<Renderer>> rendererArchive; // Used for drawing
        public List<Renderer> Renderers; // Used for easy updating renderers

        private List<Renderer> adding;
        private List<Renderer> removing;
        private Scene scene;

        internal RendererList(Scene scene)
        {
            this.scene = scene;

            Renderers = new List<Renderer>();
            adding = new List<Renderer>();
            removing = new List<Renderer>();

            renderDepths = new List<int>();
            rendererArchive = new Dictionary<int, List<Renderer>>();
        }

        #region Behaviours

        #region Updating

        internal void UpdateLists()
        {
            if (adding.Count > 0)
                foreach (var renderer in adding)
                {
                    Renderers.Add(renderer);
                    Add(renderer, renderer.depthLayer);
                }   
            adding.Clear();

            if (removing.Count > 0)
                foreach (var renderer in removing)
                {
                    Renderers.Remove(renderer);
                    Add(renderer, renderer.depthLayer);
                }
            removing.Clear();
            
            renderDepths.Sort(new Comparison<int>((i1, i2) => i2.CompareTo(i1)));
        }

        internal void Update()
        {
            foreach (var renderer in Renderers)
                renderer.Update(scene);
        }

        #endregion

        #region Rendering

        internal void BeforeRender()
        {
            foreach (int id in renderDepths)
            {
                var ls = rendererArchive[id];
                foreach (var r in ls)
                {
                    if (!r.Visible)
                        continue;
                    Draw.Renderer = r;
                    r.BeforeRender(scene);
                }

            }
        }

        internal void Render()
        {
            foreach (int id in renderDepths)
            {
                var ls = rendererArchive[id];
                foreach (var r in ls)
                {
                    if (!r.Visible)
                        continue;
                    Draw.Renderer = r;
                    r.Render(scene);
                }

            }
        }

        internal void AfterRender()
        {
            foreach (int id in renderDepths)
            {
                var ls = rendererArchive[id];
                foreach (var r in ls)
                {
                    if (!r.Visible)
                        continue;
                    Draw.Renderer = r;
                    r.AfterRender(scene);
                }

            }

        }

        #endregion

        #endregion
        
        #region Private functions

        private void Add(Renderer renderer, int layer = 0)
        {
            if (renderer == null)
                return;

            if (!renderDepths.Contains(layer)) {
                renderDepths.Add(layer);
                rendererArchive.Add(layer, new List<Renderer>());
            }
            
            rendererArchive.TryGetValue(layer, out List<Renderer> lst);
            if (lst != null)
            {
                if (!lst.Contains(renderer))
                    rendererArchive[layer].Add(renderer);
            }
            
        }

        private void Remove(Renderer renderer, int layer)
        {
            if (!renderDepths.Contains(layer) || renderer==null)
                return;

            rendererArchive.TryGetValue(layer, out List<Renderer> lst);
            if (lst != null)
            {
                if (lst.Contains(renderer))
                    rendererArchive[layer].Remove(renderer);
                if (lst.Count == 0)
                {
                    renderDepths.Remove(layer);
                    rendererArchive[layer] = null;
                    rendererArchive.Remove(layer);
                }
            }

        }

        #endregion

        #region Functions

        public void Add(Renderer renderer)
        {
            adding.Add(renderer);
        }

        public void Remove(Renderer renderer)
        {
            removing.Add(renderer);
        }

        public void Move(Renderer renderer, int to)
        {
            if (renderer == null || renderer.depthLayer==to)
                return;
            // Check the source layer
            int from = renderer.depthLayer;
            rendererArchive.TryGetValue(from, out List<Renderer> lst);
            if (lst == null)
                return;
            if (lst.Contains(renderer))
                rendererArchive[from].Remove(renderer);
            // Check the destination layer
            rendererArchive.TryGetValue(to, out lst);
            if (lst == null)
                return;
            if (!lst.Contains(renderer))
            {
                renderer.depthLayer = to;
                rendererArchive[to].Add(renderer);
            }
        }

        #endregion

    }
}
