using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    /// <summary>
    /// Static class containing constants and values for global access.
    /// </summary>
    public static class GAccess
    {

        #region Game Tags

        public static BitTag PlayerTag = new BitTag("player");
        public static BitTag SolidTag = new BitTag("solid");
        public static BitTag JumpThrough = new BitTag("jumpThrough");

        #endregion

        #region Static Vars

        public static int ObjectID = 0;

        #endregion

    }
}
