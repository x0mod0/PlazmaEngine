using Plazma.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class OneWayer : Component
    {

        #region Fields

        #region Enums
        public enum OneWayerDirection { Right = 1, Left, Up, Down };
        #endregion

        public OneWayerDirection Direction { get; protected set; } = OneWayerDirection.Right;

        #endregion

        #region Constructors

        public OneWayer() : base(false, false)
        {
        }
        public OneWayer(OneWayerDirection direction): base(false,false)
        {
            Direction = direction;
        }

        #endregion

        #region Functions

        public void SetDirection(int direction)
        {
            if (direction < 1)
                direction = 1;
            else if (direction > 4)
                direction = 4;
            Direction = (OneWayerDirection)direction;
        }
        public void SetDirection(OneWayerDirection direction)
        {
            Direction = direction;
        }

        public void SetLeftBlockingSide()
        {
            Direction = OneWayerDirection.Left;
        }
        public void SetRightBlockingSide()
        {
            Direction = OneWayerDirection.Right;
        }
        public void SetTopBlockingSide()
        {
            Direction = OneWayerDirection.Up;
        }
        public void SetBottomBlockingSide()
        {
            Direction = OneWayerDirection.Down;
        }

        #endregion

    }
}
