using Plazma.Renderers;
using Plazma.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Managers
{
    /// <summary>
    /// Handles GUI renderers and GUIObjects for each of the renderers as well draws them accordingly.
    /// Each renderer represents it's own depth. Smaller depths mean objects are closer to screen.
    /// </summary>
    public class GUIManager
    {

        #region Fields and ctors

        #region References

        readonly Scene Scene;
        
        #endregion

        #region Collections

        /// <summary>
        /// List of layers and list of GUIObjects for each layer
        /// </summary>
        readonly PriorityList<GUILayerRenderer> layerData;
        internal Dictionary<UIElement, int> elementLayers;

        List<(UIElement, int)> toAdd;
        List<UIElement> toAwake, toRemove;
        HashSet<UIElement> adding, removing;
        #endregion

        public GUIManager(Scene scene)
        {
            Scene = scene;

            layerData = new PriorityList<GUILayerRenderer>();
            toAwake = new List<UIElement>();
            toAdd = new List<(UIElement, int)>();
            toRemove = new List<UIElement>();
            adding = new HashSet<UIElement>();
            removing = new HashSet<UIElement>();
            elementLayers = new Dictionary<UIElement, int>();
        }

        #endregion

        #region Main Functions

        /// <summary>
        /// Adds a new UIElement to a given layer.
        /// </summary>
        /// <param name="guiObject">The gui object to add</param>
        /// <param name="layer">The depth of the layer (default is zero).</param>
        public void Add(UIElement guiObject, int layer = 0)
        {
            if (guiObject == null)
                return;

            if (elementLayers.Keys.Contains(guiObject))
                return;

            toAdd.Add( (guiObject, layer) );
        }

        /// <summary>
        /// Removes a UIElement from the GUI
        /// </summary>
        /// <param name="guiObject">The object to remove</param>
        /// <param name="layer">If no layer is provided, a search is done to find and remove the object (slower)</param>
        public void Remove(UIElement guiObject, int? layer = null)
        {
            if (guiObject == null)
                return;

            if (!elementLayers.ContainsKey(guiObject))
                return;

            toRemove.Add(guiObject);
        }

        /// <summary>
        /// Gets the layer ID of the provided object (if it exists).
        /// </summary>
        public int? GetLayerID(UIElement guiObject)
        {
            if (guiObject == null)
                return null;
            var depths = layerData.GetAllPriorities();

            foreach (int depth in depths)
            {
                var renderer = layerData.GetElements(depth)[0];
                if (renderer.Has(guiObject))
                    return depth;
            }
            return null;
        }

        public void MoveToLayer(UIElement guiObject, int newLayer)
        {
            if (guiObject == null)
                return;
            int? _id = GetLayerID(guiObject);
            if (_id == null || (_id != null && (int)_id == newLayer)) // No object was found or same layer
                return;
            Remove(guiObject, _id);
            Add(guiObject, newLayer);
        }

        public void MoveToLayer(UIElement guiObject, int fromLayer, int toLayer)
        {
            if (guiObject == null || fromLayer == toLayer)
                return;
            Remove(guiObject, fromLayer);
            Add(guiObject, toLayer);
        }

        #endregion

        #region Internal functions

        internal void UpdateLists()
        {

            #region Adding
            if (toAdd.Count > 0)
            {
                for (int i = 0; i < toAdd.Count; i++)
                {
                    var elem = toAdd[i];
                    if (!elementLayers.ContainsKey(elem.Item1))
                    {
                        elementLayers.Add(elem.Item1,elem.Item2);

                        if (!layerData.HasPriority(elem.Item2))
                            layerData.Add(elem.Item2, new GUILayerRenderer());
                        var rend = layerData.GetElements(elem.Item2)[0];

                        // Add the element to the renderer and vice versa
                        rend.Add(elem.Item1);
                        elem.Item1.SetRenderer(rend);

                        if (Scene != null)
                            elem.Item1.Added(Scene);
                    }
                }
            }
            #endregion

            #region Removing
            if (toRemove.Count > 0)
            {
                for (int i = 0; i < toRemove.Count; i++)
                {
                    var elem = toRemove[i];
                    if (elementLayers.ContainsKey(elem))
                    {

                        int layer = elementLayers[elem];
                        var rend = layerData.GetElements(layer)[0];
                        rend.Remove(elem);
                        elem.SetRenderer(null);
                        elementLayers.Remove(elem);
                        if (Scene != null)
                            elem.Removed(Scene);
                    }
                }

                toRemove.Clear();
                removing.Clear();
            }
            #endregion

            #region Awaking

            if (toAdd.Count > 0)
            {
                foreach (var tpl in toAdd)
                    toAwake.Add(tpl.Item1);
                toAdd.Clear();
                adding.Clear();

                foreach (var elem in toAwake)
                    if (elem.Scene == Scene)
                        elem.Awake(Scene);
                toAwake.Clear();
            }
            
            #endregion

        }

        internal void BeforeUpdate()
        {
            var depths = layerData.GetAllPriorities();

            // Call Before Update for all elements
            foreach (int depth in depths)
                foreach (var el in layerData.GetElements(depth)[0].GetAll())
                    if (el.Active)
                        el.BeforeUpdate();
        }

        internal void Update()
        {
            var depths = layerData.GetAllPriorities();

            // Call Before Update for all elements
            foreach (int depth in depths)
                foreach (var el in layerData.GetElements(depth)[0].GetAll())
                    if (el.Active)
                        el.Update();
        }

        internal void AfterUpdate()
        {
            var depths = layerData.GetAllPriorities();

            // Call Before Update for all elements
            foreach (int depth in depths)
                foreach (var el in layerData.GetElements(depth)[0].GetAll())
                    if (el.Active)
                        el.AfterUpdate();
        }

        internal void Render()
        {
            var depths = layerData.GetAllPriorities();

            foreach (int depth in depths)
            {
                var renderer = layerData.GetElements(depth)[0];
                renderer.BeforeRender(Scene);
                renderer.Render(Scene);
                renderer.AfterRender(Scene);
            }
        }

        #endregion

        #region Other functions

        public int Count { get { return elementLayers.Count; } }

        #endregion

    }
}
