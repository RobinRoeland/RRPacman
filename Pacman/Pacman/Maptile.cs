using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Pacman
{
    public class Maptile
    {
        public Map m_parent;

        
        public int indexVakjeX;
        public int indexVakjeY;
        public int posVakjeX;
        public int posVakjeY;
        public string letter;
        public int centerPosX;
        public int centerPosY;

        public Maptile(Map parent)
        {
            indexVakjeX = -1;
            indexVakjeY = -1;
            m_parent = parent;
            posVakjeX = 0;
            posVakjeY = 0;
            letter = "";
            
        }

        public void tekenPacDot(Graphics g)
        {
            SolidBrush DotOpMap = new SolidBrush(Color.LightPink);

                if (letter == "O" && this != m_parent.m_Pacman.m_staatopvakje)
                {
                    g.FillEllipse(DotOpMap, centerPosX - 5, centerPosY - 5, m_parent.zijdeVakje - 30, m_parent.zijdeVakje - 30);
                }

                if (letter == "B")
                {
                    g.FillEllipse(DotOpMap, centerPosX - 10, centerPosY - 10, m_parent.zijdeVakje - 20, m_parent.zijdeVakje - 20);
                }
        }

        public void zetPos(int X, int Y)
        {
            posVakjeX = X;
            posVakjeY = Y;

            centerPosX = posVakjeX + (m_parent.zijdeVakje / 2);
            centerPosY = posVakjeY + (m_parent.zijdeVakje / 2);
        }

        public bool canMoveToThisTile()
        {
            return m_parent.canMoveToTile(indexVakjeY,indexVakjeX);
        }

        public bool isIntersection()
        {
            return m_parent.isIntersection(this);
        }

        public bool isMaptileEmpty()
        {
            if(letter == "X")
                return false;

            foreach (Spookje spookje in m_parent.m_enemy.m_spookjes)
            {
                if (this == spookje.m_staatopvakje)
                    return false;
            }

            if (this == m_parent.m_Pacman.m_staatopvakje)
                return false;

            return true;
        }

        public bool isTileDeur()
        {
            return letter == "D";
        }

        public bool isExitPoint()
        {
            Maptile mtboven = m_parent.getMapTileUp(this);
            Maptile mtonder = m_parent.getMapTileDown(this);
            Maptile mtlinks = m_parent.getMapTileLeft(this);
            Maptile mtrechts = m_parent.getMapTileRight(this);

            if ((mtboven != null && mtboven.isTileDeur()) || (mtonder != null && mtonder.isTileDeur()) || (mtlinks != null && mtlinks.isTileDeur()) || (mtrechts != null && mtrechts.isTileDeur()))
                return true;

            return false;
        }
    }
}