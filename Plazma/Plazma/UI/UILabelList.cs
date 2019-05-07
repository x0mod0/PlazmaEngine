using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Plazma.UI
{
    [UndisablableEntity]
    public class UILabelList : UIElement
    {

        #region Fields

        UIRenderer rend;
        Color _color = Color.White;
        Vector2 _scale = Vector2.One;
        Plazma.Text.HorizontalAlign _halign = Text.HorizontalAlign.Center;
        Plazma.Text.VerticalAlign _valign = Text.VerticalAlign.Center;
        List<UILabel> labels;

        public int VerticalSpacing { get; set; } = 5;
        public int HorizontalSpacing { get; set; } = 5;

        #endregion

        #region Constructors

        public UILabelList(UIRenderer renderer, int x, int y) : this(renderer, new Vector2(x, y))
        {
        }
        public UILabelList(UIRenderer renderer, Vector2 position) : base(position)
        {
            labels = new List<UILabel>();
            rend = renderer;
        }

        public override void Added(Scene scene)
        {
            base.Added(scene);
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
            UILabel lbl = new UILabel(position, label);
            Add(lbl);
        }

        public void Add(UILabel lbl)
        {
            lbl.Scale = _scale;
            lbl.HAlign = _halign;
            lbl.VAlign = _valign;
            lbl.Color = _color;
            labels.Add(lbl);
            rend.Add(lbl);
            if (Scene != null)
                Scene.Add(lbl);
        }

        public void Update(int index, string label)
        {
            if (this[index] == null)
                return;
            this[index].Text = label;
        }

        public void Remove(int index)
        {
            if (this[index] == null || Scene == null)
                return;
            rend.Remove(this[index]);
            Scene.Remove(this[index]);
            labels.RemoveAt(index);
        }

        public void ClearAll()
        {
            foreach (UILabel lbl in labels)
            {
                rend.Remove(lbl);
                Scene.Remove(lbl);
            }
            labels.Clear();
        }

        public UILabel this[int position]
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
                pos = Position;
                pos.Y -= VerticalSpacing;
            }
            else
                pos = labels[labels.Count - 1].Position;

            UILabel lbl = new UILabel(pos, label);
            lbl.Position.Y += VerticalSpacing;
            Add(lbl);
        }

        public void StackVertically(UILabel lbl)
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
                pos = Position;
                pos.X -= HorizontalSpacing;
            }
            else
                pos = labels[labels.Count - 1].Position;

            UILabel lbl = new UILabel(pos, label);
            lbl.Position.X += HorizontalSpacing;
            Add(lbl);
        }

        public void StackHorizontally(UILabel lbl)
        {
            if (labels.Count < 1)
            {
                Add(lbl);
                return;
            }

            Vector2 pos = labels[labels.Count - 1].Position;
            pos.X += HorizontalSpacing;
            lbl.Position = pos;
            Add(lbl);
        }

        #endregion

        #region Update all labels

        public void UpdateScales(Vector2 scale)
        {
            _scale = scale;
            foreach (UILabel lbl in labels)
                lbl.Scale = scale;
        }

        public void UpdateHAligns(Plazma.Text.HorizontalAlign halign)
        {
            _halign = halign;
            foreach (UILabel lbl in labels)
                lbl.HAlign = halign;
        }

        public void UpdateVAligns(Plazma.Text.VerticalAlign valign)
        {
            _valign = valign;
            foreach (UILabel lbl in labels)
                lbl.VAlign = valign;
        }

        public void UpdateColors(Color color)
        {
            _color = color;
            foreach (UILabel lbl in labels)
                lbl.Color = color;
        }

        #endregion

        #endregion

    }
}
