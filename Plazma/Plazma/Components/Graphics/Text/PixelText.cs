using Microsoft.Xna.Framework;
using Plazma.Components;
using Plazma.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class PixelText : Component
    {
        #region Fields

        private struct Char
        {
            public Vector2 Offset;
            public PixelFontCharacter CharData;
            public Rectangle Bounds;
        }
        
        private List<Char> characters = new List<Char>();
        private PixelFont font;
        private PixelFontSize size;
        private string text;
        private bool dirty;
        public Vector2 Position = new Vector2();
        public Color Color = Color.White;
        public Vector2 Scale = Vector2.One;
        public int Width { get; private set; }
        public int Height { get; private set; }

        #endregion

        #region Getters and setters

        public PixelFont Font
        {
            get { return font; }
            set
            {
                if (value != font)
                    dirty = true;
                font = value;
            }
        }

        public float Size
        {
            get { return size.Size; }
            set
            {
                if (value != size.Size)
                    dirty = true;
                size = font.Get(value);
            }
        }

        public string Text
        {
            get { return text; }
            set
            {
                if (value != text)
                    dirty = true;
                text = value;
            }
        }

        #endregion

        public PixelText(PixelFont font, string text, Color color)
            : base(false, true)
        {
            Font = font;
            Text = text;
            Color = color;
            Text = text;
            size = Font.Sizes[0];
            Refresh();
        }

        public void Refresh()
        {
            dirty = false;
            characters.Clear();

            var widest = 0;
            var lines = 1;
            var offset = Vector2.Zero;

            for (int i = 0; i < text.Length; i++)
            {
                // new line
                if (text[i] == '\n')
                {
                    offset.X = 0;
                    offset.Y += size.LineHeight;
                    lines++;
                }

                // add char
                var fontChar = size.Get(text[i]);
                if (fontChar != null)
                {
                    characters.Add(new Char()
                    {
                        Offset = offset + new Vector2(fontChar.XOffset, fontChar.YOffset),
                        CharData = fontChar,
                        Bounds = fontChar.Texture.ClipRect,
                    });

                    if (offset.X > widest)
                        widest = (int)offset.X;
                    offset.X += fontChar.XAdvance;
                }
            }

            Width = widest;
            Height = lines * size.LineHeight;
        }

        public override void Render()
        {
            if (dirty)
                Refresh();

            for (var i = 0; i < characters.Count; i++)
                characters[i].CharData.Texture.Draw(Position + characters[i].Offset, Vector2.Zero, Color);
        }

    }
}
