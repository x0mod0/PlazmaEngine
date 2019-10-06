using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Plazma.Renderers;

namespace Plazma.UI
{
    /*
    [UndisablableEntity]
    public class UILabelListOLD : UIElement
    {

        #region Fields

        Color _color = Color.White;
        Vector2 _scale = Vector2.One;
        Plazma.Text.HorizontalAlign _halign = Text.HorizontalAlign.Left;
        Plazma.Text.VerticalAlign _valign = Text.VerticalAlign.Top;
        List<UILabelOLD> labels;
        List<UILabelOLD> toAdd;

        public new int Width { get; private set; } = 0;
        public new int Height { get; private set; } = 0;

        public int VerticalSpacing { get; set; } = 5;
        public int HorizontalSpacing { get; set; } = 5;

        #endregion

        #region Constructors

        public UILabelListOLD(int x, int y) : this(new Vector2(x, y))
        {
        }
        public UILabelListOLD(Vector2 position) : base(position)
        {
            labels = new List<UILabelOLD>();
            toAdd = new List<UILabelOLD>();
        }

        public override void Awake(Scene scene)
        {
            base.Awake(scene);
            // Add all the labels that weren't added when the room started
            
            foreach (UILabel lbl in labels)
                if (lbl.Scene == null)
                    scene.Add(lbl);
                    
        }

        #endregion

        #region Functions

        #region Basic Functions

        public void Add(string label, Vector2 position)
        {
            UILabelOLD lbl = new UILabelOLD(position, label);
            Add(lbl);
        }

        public void Add(string label, int x, int y)
        {
            Add(label, new Vector2(x, y));
        }

        public void Add(UILabelOLD lbl)
        {
            lbl.Scale = _scale;
            lbl.HAlign = _halign;
            lbl.VAlign = _valign;
            lbl.Color = _color;
            labels.Add(lbl);
            if (renderer != null)
            {
                renderer.Add(lbl);
                RecalculateSize();
            }
            else
                toAdd.Add(lbl);
            
        }

        public void Update(int index, string label)
        {
            if (this[index] == null)
                return;
            this[index].Text = label;
            RecalculateSize();
        }

        public void Remove(int index)
        {
            if (this[index] == null || Scene == null)
                return;
            renderer.Remove(this[index]);
            Scene.Remove(this[index]);
            labels.RemoveAt(index);
            RecalculateSize();
        }

        public void ClearAll()
        {
            foreach (UILabelOLD lbl in labels)
            {
                renderer.Remove(lbl);
                Scene.Remove(lbl);
            }
            labels.Clear();
            RecalculateSize();
        }

        public UILabelOLD this[int position]
        {
            get
            {
                if (position < 0 || position > labels.Count - 1)
                    return null;
                return labels[position];
            }
        }

        #endregion
        
        #region Stacking Functions

        public void StackVertically(string label)
        {
            Vector2 pos = Vector2.Zero;
            if (labels.Count < 1)
            {
                pos = Position + new Vector2(HorizontalSpacing, VerticalSpacing);
                pos.Y -= VerticalSpacing;
            }
            else
                pos = labels[labels.Count - 1].Position;

            UILabelOLD lbl = new UILabelOLD(pos, label);
            lbl.Position.Y += VerticalSpacing;
            Add(lbl);
            
        }

        public void StackVertically(UILabelOLD lbl)
        {
            if (labels.Count < 1)
            {
                Add(lbl);
                return;
            }

            Vector2 pos = labels[labels.Count - 1].Position;
            pos.Y += VerticalSpacing;
            lbl.Position = pos;
            Add(lbl);
        }

        public void StackHorizontally(string label)
        {
            Vector2 pos = Vector2.Zero;
            if (labels.Count < 1)
            {
                pos = Position + new Vector2(HorizontalSpacing, VerticalSpacing);
                pos.X -= HorizontalSpacing;
            }
            else
                pos = labels[labels.Count - 1].Position + new Vector2(labels[labels.Count-1].TextWidth, 0);

            UILabelOLD lbl = new UILabelOLD(pos, label);
            lbl.Position.X += HorizontalSpacing;
            Add(lbl);
        }

        public void StackHorizontally(UILabelOLD lbl)
        {
            if (labels.Count < 1)
            {
                Add(lbl);
                return;
            }

            Vector2 pos = labels[labels.Count - 1].Position + new Vector2(labels[labels.Count - 1].TextWidth, 0);
            pos.X += HorizontalSpacing;
            lbl.Position = pos;
            Add(lbl);
        }

        #endregion

        #region Update all labels

        public void UpdateScales(Vector2 scale)
        {
            _scale = scale;
            foreach (UILabelOLD lbl in labels)
                lbl.Scale = scale;

            RecalculateSize();
        }

        public void UpdateHAligns(Plazma.Text.HorizontalAlign halign)
        {
            _halign = halign;
            foreach (UILabelOLD lbl in labels)
                lbl.HAlign = halign;

            RecalculateSize();
        }

        public void UpdateVAligns(Plazma.Text.VerticalAlign valign)
        {
            _valign = valign;
            foreach (UILabelOLD lbl in labels)
                lbl.VAlign = valign;

            RecalculateSize();
        }

        public void UpdateColors(Color color)
        {
            _color = color;
            foreach (UILabelOLD lbl in labels)
                lbl.Color = color;
        }

        #endregion

        #region Private functions

        private void RecalculateSize()
        {
            Width = 0;
            Height = 0;

            if (labels.Count > 1)
            {
                float maxWid = 0;
                float maxHei = 0;

                foreach (UILabelOLD lbl in labels)
                {
                    if (Position.X + maxWid < lbl.X + lbl.TextWidth)
                        maxWid = (lbl.X + lbl.TextWidth) - Position.X;

                    if (Position.Y + maxHei < lbl.Y + lbl.TextHeight)
                        maxHei = (lbl.Y + lbl.TextHeight) - Position.Y;
                }

                Width = (int)maxWid;
                Height = (int)maxHei;
            }
            else if (labels.Count == 1)
            {
                Width = labels[0].TextWidth;
                Height = labels[0].TextHeight;
            }

            Width += 2*HorizontalSpacing;
            Height += 2*VerticalSpacing;
        }

        #endregion

        #endregion

        #region Overriden

        public override void Update()
        {
            base.Update();
            
            if (renderer != null && toAdd.Count > 0)
            {
                foreach (UILabelOLD lbl in toAdd)
                    renderer.Add(lbl);
                toAdd.Clear();
                RecalculateSize();
            }
        }

        public override void DebugRender(Camera camera)
        {
            base.DebugRender(camera);

            if (!Base.Instance.IsUIDebugOn)
                return;

            Draw.HollowRect(Position, Width - HorizontalSpacing, Height - VerticalSpacing, Color.IndianRed);
        }

        internal override void RemoveChildrenFromRenderer(GUILayerRenderer rend)
        {
            // Remove all labels first
            foreach (UILabelOLD lbl in labels)
                rend.Remove(lbl);
        }

        #endregion

    }
    */
}
