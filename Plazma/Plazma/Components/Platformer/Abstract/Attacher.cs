using Microsoft.Xna.Framework;
using Plazma.Components;
using Plazma.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Attacher : Component, ILateUpdatable
    {

        #region Fields

        List<Entity> attached;
        List<Vector2> distances;

        #endregion

        #region Constructors

        public Attacher() : base(true, false)
        {
            attached = new List<Entity>();
            distances = new List<Vector2>();
        }

        #endregion

        #region Overriden

        public void LateAfterUpdate()
        {
        }
        public void LateBeforeUpdate()
        {
        }

        public void LateUpdate()
        {
            
            foreach (var ent in attached)
            {
                int index = attached.IndexOf(ent);
                if (ent is Solid || ent is Actor)
                {
                    var mov = Entity.Position + distances[index] - ent.Position;
                    if (ent is Actor)
                    {
                        (ent as Actor).MoveX(mov.X, null);
                        (ent as Actor).MoveY(mov.Y, null);
                    }
                    else
                        (ent as Solid).Move(mov.X,mov.Y);
                }
                else
                    ent.Position = Entity.Position + distances[index];
            }
        }

        #endregion

        #region Functions

        public void RegisterEntity(Entity entity)
        {
            if (entity == null || entity == Entity || attached.Contains(entity))
                return;

            attached.Add(entity);
            var dist = entity.Position - Entity.Position;
            distances.Add(dist);
        }

        public void UnRegisterEntity(Entity entity)
        {
            if (entity == null || entity == Entity || !attached.Contains(entity))
                return;

            int index = attached.IndexOf(entity);
            distances.RemoveAt(index);
            attached.RemoveAt(index);
        }

        #endregion

    }
}
