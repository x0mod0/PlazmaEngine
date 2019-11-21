using Plazma.Components;
using System.Collections.Generic;

namespace Plazma
{
    public class CompositeSprite : Component
    {
        #region Fields

        List<Sprite> sprites;
        List<Sprite> toAttach, toDetach;

        #endregion

        #region Ctors

        public CompositeSprite() : base(true, false)
        {
            sprites = new List<Sprite>();
            toAttach = new List<Sprite>();
            toDetach = new List<Sprite>();
        }

        #endregion

        #region Methods

        public override void Update()
        {
            // Attach sprites that are waiting in the queue
            if (toAttach.Count > 0 && Entity!=null)
            {
                var clonedList = new List<Sprite>(toAttach);
                toAttach.Clear();
                foreach (Sprite spr in clonedList)
                    Entity.Add(spr);
                clonedList.Clear();
            }
            
            base.Update();
        }

        public void AddSprite(Sprite sprite)
        {
            sprites.Add(sprite);
            if (Entity == null)
            {
                if (!toAttach.Contains(sprite))
                    toAttach.Add(sprite);
            }
            else
                Entity.Add(sprite);
        }

        public void RemoveSprite(Sprite sprite)
        {
            if (Entity == null)
            {
                if (toAttach.Contains(sprite))
                    toAttach.Remove(sprite);
            }
            else
            {
                Entity.Remove(sprite);
                if (sprites.Contains(sprite))
                    sprites.Remove(sprite);
            }

        }

        #endregion

    }
}
