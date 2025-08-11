using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    public class Beweegstrategie
    {

        public enum Richting
        {
            Stil,
            Links,
            Rechts,
            Boven,
            Onder
        };

        public Richting m_currentRichting;
        public Spookje m_parentSpookje;

        public Beweegstrategie()
        {
            m_currentRichting = Richting.Stil;
            m_parentSpookje = null;
        }

        public virtual Maptile GetNextMaptile()
        {
            Maptile vakjePtr = m_parentSpookje.m_staatopvakje;
            Map mapPtr = m_parentSpookje.m_parentEnemy.m_parent;

            //check if ghost is on exitPoint ghost house
            if (vakjePtr.isExitPoint() && vakjePtr.GetType() == typeof(GhostHouseTile))
            {
                
                GhostHouseTile t = (GhostHouseTile)vakjePtr;
                return t.getVakjeMetDeur();
            }
            else if (vakjePtr.indexVakjeX == 0 || vakjePtr.indexVakjeX == mapPtr.aantalVakjesX - 1 || vakjePtr.indexVakjeY == 0 || vakjePtr.indexVakjeY == mapPtr.aantalVakjesY - 1)
            {
                string richting = "";

                if (m_currentRichting == Richting.Links)
                    richting = "Left";
                else if (m_currentRichting == Richting.Rechts)
                    richting = "Right";
                else if (m_currentRichting == Richting.Boven)
                    richting = "Up";
                else if (m_currentRichting == Richting.Onder)
                    richting = "Down";

                if (richting != "")
                    return m_parentSpookje.m_parentEnemy.m_parent.checkTunnel(m_parentSpookje, richting);
            }

                return null;
        }
    }
}
