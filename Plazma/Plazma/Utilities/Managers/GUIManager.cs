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
        List<UIElement> silentRemove;
        #endregion

        public GUIManager(Scene scene)
        {
            Scene = scene;

            layerData = new PriorityList<GUILayerRenderer>();
            toAwake = new List<UIElement>();
            toAdd = new List<(UIElement, int)>();
            toRemove = new List<UIElement>();
            elementLayers = new Dictionary<UIElement, int>();
            silentRemove = new List<UIElement>();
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

            if (elementLayers.Keys.Contains(guiObject) && !silentRemove.Contains(guiObject))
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

        private void ToSilentRemoveList(UIElement guiObject)
        {
            if (guiObject == null)
                return;
            if (!silentRemove.Contains(guiObject))
                silentRemove.Add(guiObject);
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
            ToSilentRemoveList(guiObject);
            Add(guiObject, newLayer);
        }

        public void MoveToLayer(UIElement guiObject, int fromLayer, int toLayer)
        {
            if (guiObject == null || fromLayer == toLayer)
                return;
            ToSilentRemoveList(guiObject);
            Add(guiObject, toLayer);
        }



        #endregion

        #region Internal functions

        void SilentRemove(UIElement uiElement)
        {
            if (elementLayers.ContainsKey(uiElement))
            {
                int layer = elementLayers[uiElement];
                var rend = layerData.GetElements(layer)[0];
                elementLayers.Remove(uiElement);

                rend.Remove(uiElement);
                // Then remove the current object
                uiElement.SetRenderer(null);
            }
        }

        internal void RemoveAll()
        {
            layerData.ClearAll();
            elementLayers.Clear();
            toAdd.Clear();
            toRemove.Clear();
            toAwake.Clear();
            silentRemove.Clear();
        }

        internal void UpdateLists()
        {

            if (silentRemove.Count > 0)
            {
                var silentRemoveCopy = new List<UIElement>(silentRemove);
                silentRemove.Clear();
                foreach (var obj in silentRemoveCopy)
                    SilentRemove(obj);
                silentRemoveCopy.Clear();
            }

            // Create copies of the lists as we might add/remove new data in
            // the Added/Removed methods of the objects we are adding/removing
            var toAddCopy = new List<(UIElement,int)>();
            toAddCopy.AddRange(toAdd);
            toAdd.Clear();

            var toRemoveCopy = new List<UIElement>();
            toRemoveCopy.AddRange(toRemove);
            toRemove.Clear();

            #region Adding
            if (toAddCopy.Count > 0)
            {
                for (int i = 0; i < toAddCopy.Count; i++)
                {
                    var elem = toAddCopy[i];
                    if (!elementLayers.ContainsKey(elem.Item1))
                    {
                        elementLayers.Add(elem.Item1,elem.Item2);

                        if (!layerData.HasPriority(elem.Item2)) {
                            var rnd = new GUILayerRenderer
                            {
                                depthLayer = elem.Item2,
                                GUI = this
                            };
                            layerData.Add(elem.Item2, rnd);
                        }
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
            if (toRemoveCopy.Count > 0)
            {
                
                for (int i = 0; i < toRemoveCopy.Count; i++)
                {
                    var elem = toRemoveCopy[i];
                    if (elementLayers.ContainsKey(elem))
                    {
                        int layer = elementLayers[elem];
                        var rend = layerData.GetElements(layer)[0];
                        elementLayers.Remove(elem);

                        if (Scene != null)
                            elem.Removed(Scene);

                        rend.Remove(elem);
                        // Then remove the current object
                        elem.SetRenderer(null);
                    }
                }
            }
            #endregion

            #region Awaking

            if (toAddCopy.Count > 0)
            {
                foreach (var tpl in toAddCopy)
                    toAwake.Add(tpl.Item1);
                toAddCopy.Clear();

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
            {

                // Prevent changing of list first
                var data = new List<UIElement>();
                var rend = layerData.GetElements(depth);
                if (rend != null)
                {
                    if (rend[0] != null)
                    {
                        var origData = rend[0].GetAll();
                        if (origData != null)
                            data.AddRange(origData);
                    }
                }

                // Then update instances
                foreach (var el in data)
                    if (el.Active)
                        el.Update();
            }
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
