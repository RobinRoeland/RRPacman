using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    public class GhostHouseTile : Maptile
    {

        public GhostHouseTile(string letter, Map map) : base(map)
        {
        }

        public Maptile getVakjeMetDeur()
        {
            if (!isExitPoint())
                return null;

            Maptile maptileLinks = m_parent.getMapTileLeft(this);
            if (maptileLinks.isTileDeur())
                return maptileLinks;

            Maptile maptileRechts = m_parent.getMapTileRight(this);
            if (maptileRechts.isTileDeur())
                return maptileRechts;

            Maptile maptileUp = m_parent.getMapTileUp(this);
            if (maptileUp.isTileDeur())
                return maptileUp;

            Maptile maptileOnder = m_parent.getMapTileDown(this);
            if (maptileOnder.isTileDeur())
                return maptileOnder;

            return null;
        }
    }
}
