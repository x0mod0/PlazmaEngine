using Microsoft.Xna.Framework;
using Plazma.Components;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class PathFollower : Component
    {
        #region Fields

        #region Enums

        public enum EndOfPathAction { Stop = 1, Reset, Reverse };

        #endregion

        List<Vector2> points;
        EndOfPathAction atEnd;
        int goToPoint;
        float speed;
        int direction; // used if we are reversing the path
        bool getResetPosition; // used if we are reseting the path

        #endregion

        #region Constructors

        public PathFollower() : base(false, false)
        {
            points = new List<Vector2>();
            goToPoint = 0;
            speed = 0f;
            atEnd = EndOfPathAction.Stop;
            direction = 1;
            getResetPosition = false;
        }

        #endregion

        #region Overriden

        public override void DebugRender(Camera camera)
        {
            base.DebugRender(camera);
            if (Entity == null || points.Count < 2)
                return;

            // Draw the path
            for (int i = 0; i < points.Count - 1; i++)
                Draw.Line(points[i], points[i + 1], Color.Purple);
        }

        public override void Update()
        {
            base.Update();
            Entity.Position += GetMovementVector();
        }

        #endregion

        #region Functions

        public void AutoUpdatePosition()
        {
            Active = true;
        }

        public void AddPathPoint(int x, int y)
        {
            AddPathPoint(new Vector2(x, y));
        }
        public void AddPathPoint(Vector2 point)
        {
            points.Add(point);
        }

        public void RemovePathPoint(int x, int y)
        {
            RemovePathPoint(new Vector2(x, y));
        }
        public void RemovePathPoint(Vector2 point)
        {
            foreach (var p in points)
                if (p.X == point.X && p.Y == point.Y)
                    points.Remove(p);
        }

        public void SetMoveSpeed(float spd)
        {
            speed = spd;
        }

        public void SetEndPathAction(EndOfPathAction action)
        {
            atEnd = action;
        }

        public Vector2 GetMovementVector()
        {
            var oldPos = Entity.Position;
            var newPos = MoveTowardsPoint();

            var diff = newPos - oldPos;
            return diff;
        }
        private Vector2 MoveTowardsPoint()
        {
            if (getResetPosition)
            {
                // We reset from the first point
                getResetPosition = false;
                return points[0];
            }

            Vector2 pos = Entity.Position;

            // If we have no path points, return entity position
            // goToPoint should be only -1 when we dont want it to move anymore
            if (points.Count < 1 || goToPoint == -1)
                return pos;

            Vector2 dest = points[goToPoint];
            Vector2 movementAmount = Calc.Approach(pos, dest, speed);

            // If we're at the destination, move to next point
            if (movementAmount == dest)
            {
                goToPoint += direction;

                switch (atEnd)
                {
                    case EndOfPathAction.Reset:
                        if (goToPoint == points.Count)
                        {
                            goToPoint = 0;
                            getResetPosition = true;
                        }
                        break;
                    case EndOfPathAction.Reverse:
                        if ((direction == 1 && goToPoint == points.Count - 1) || (direction == -1 && goToPoint == 0))
                            direction *= -1;
                        break;
                    case EndOfPathAction.Stop:
                    default:
                        if (goToPoint == points.Count)
                            goToPoint = -1;
                        break;
                }
            }

            return movementAmount;
        }

        #endregion

    }
}
