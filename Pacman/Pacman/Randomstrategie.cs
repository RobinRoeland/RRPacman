using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;

namespace Pacman
{
    public class Randomstrategie : Beweegstrategie
    {
        public Richting lastRichting;
        public Richting lastMovement;
        Random random;

        public Randomstrategie(): base()
        {
            lastRichting = Richting.Stil;
            lastMovement = Richting.Stil;
            random = new Random((int)DateTime.Now.Ticks & 0x0000FFFF);
            Thread.Sleep(20);
        }

        public override Maptile GetNextMaptile()
        {
            Maptile baseTile = base.GetNextMaptile();
            if (baseTile != null)
                return baseTile;
            //StreamWriter sw = new StreamWriter("debug.txt", true);
            //sw.Write(m_parentSpookje.m_name + " : " + m_currentRichting.ToString() + " " + m_parentSpookje.m_staatopvakje.indexVakjeY.ToString() + "-" + m_parentSpookje.m_staatopvakje.indexVakjeX.ToString() + " -> ");

            int randomInt = 0;
            int Y = 0;
            int X = 0;
           
            X = m_parentSpookje.vakjeX;
            Y = m_parentSpookje.vakjeY;
            if (m_currentRichting == Richting.Stil)
            {
                //stil
                List<Richting> richtingLst = new List<Richting>();
                Maptile mtlinks = m_parentSpookje.m_parentEnemy.m_parent.getMapTile(Y, X - 1);
                if (mtlinks != null && lastRichting != Richting.Rechts && mtlinks.canMoveToThisTile())
                {
                    if (!m_parentSpookje.m_staatopvakje.isTileDeur() || (mtlinks.GetType() != typeof(GhostHouseTile)) )
                        richtingLst.Add(Richting.Links);
                    //sw.Write("L");
                }
                Maptile mtrechts = m_parentSpookje.m_parentEnemy.m_parent.getMapTile(Y, X + 1);
                if (mtrechts != null && lastRichting != Richting.Links && mtrechts.canMoveToThisTile())
                {    
                    if (!m_parentSpookje.m_staatopvakje.isTileDeur() || (mtrechts.GetType() != typeof(GhostHouseTile)))
                       richtingLst.Add(Richting.Rechts);
                    //sw.Write("R");
                }
                Maptile mtboven = m_parentSpookje.m_parentEnemy.m_parent.getMapTile(Y - 1, X);
                if (mtboven != null && lastRichting != Richting.Onder && mtboven.canMoveToThisTile())
                {
                    if (!m_parentSpookje.m_staatopvakje.isTileDeur() || (mtboven.GetType() != typeof(GhostHouseTile)))
                        richtingLst.Add(Richting.Boven);
                    //sw.Write("B");
                }
                Maptile mtonder = m_parentSpookje.m_parentEnemy.m_parent.getMapTile(Y + 1, X);
                if (mtonder != null && lastRichting != Richting.Boven && mtonder.canMoveToThisTile())
                {
                    if (!m_parentSpookje.m_staatopvakje.isTileDeur() || (mtonder.GetType() != typeof(GhostHouseTile)))
                        richtingLst.Add(Richting.Onder);
                    //sw.Write("O");
                }
                if (richtingLst.Count() == 0)
                {
                    if (mtlinks.canMoveToThisTile())
                    {    richtingLst.Add(Richting.Links);
                        //sw.Write("L");
                    }
                    if (mtrechts.canMoveToThisTile())
                    {
                        richtingLst.Add(Richting.Rechts);
                        //sw.Write("R");
                    }
                    if (mtboven.canMoveToThisTile())
                    {
                        richtingLst.Add(Richting.Boven);
                        //sw.Write("B");
                    }
                    if (mtonder.canMoveToThisTile())
                    {
                        richtingLst.Add(Richting.Onder);
                        //sw.Write("O");
                    }
                }
                //sw.Write(" count: " + richtingLst.Count().ToString());
                if (richtingLst.Count() == 0)
                    return null;

                
                randomInt = random.Next(0, richtingLst.Count());
                m_currentRichting = richtingLst.ElementAt(randomInt);
                //sw.Write(" decision = " + m_currentRichting.ToString());
                lastRichting = m_currentRichting;
                
            }
            //sw.WriteLine();
            //sw.Close();
            if (!m_parentSpookje.spookjeDood)
            {
                if (m_currentRichting != Richting.Stil)
                {
                    if (m_currentRichting == Richting.Links)
                    {
                        X = X - 1;
                    }
                    //boven
                    else if (m_currentRichting == Richting.Boven)
                    {
                        Y = Y - 1;
                    }
                    //rechts
                    else if (m_currentRichting == Richting.Rechts)
                    {
                        X = X + 1;
                    }
                    //onder
                    else if (m_currentRichting == Richting.Onder )
                    {
                        Y = Y + 1;
                    }
                    Maptile mt = m_parentSpookje.m_parentEnemy.m_parent.getMapTile(Y, X);
                    if (mt == null || !mt.canMoveToThisTile() )
                    {
                        m_currentRichting = Richting.Stil;
                        return null;
                    }
                }
            }
            Maptile nieuwe_mt = m_parentSpookje.m_parentEnemy.m_parent.getMapTile(Y, X);
            if(nieuwe_mt.isIntersection())
                m_currentRichting = Richting.Stil;
            return nieuwe_mt;
        }
    }
}
