using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Diagnostics;

namespace Pacman
{
    public class Spookje
    {
        public Beweegstrategie m_beweegstrategie;
        public Enemy m_parentEnemy;
        Image spookje;
        public Maptile m_staatopvakje;

        public int posX;
        public int posY;
        public int spawnPosX;
        public int spawnPosY;
        public int vakjeX;
        public int vakjeY;
        public int spawnVakjeX;
        public int spawnVakjeY;
        public int respawnTime;
        public string m_name;
        public int positieSpookjeX;
        public int positieSpookjeY;

        public bool spookjeDood;
        public Stopwatch spookjeDoodTime;

        public Spookje(Enemy parent, string naam, string fileName, Beweegstrategie beweegstrategie)
        {
            m_beweegstrategie = beweegstrategie;
            m_beweegstrategie.m_parentSpookje = this;
            m_parentEnemy = parent;
            spookje = Image.FromFile(fileName);
            m_staatopvakje = null;

            posX = 0;
            posY = 0;
            spawnPosX = 0;
            spawnPosY = 0;
            vakjeX = 0;
            vakjeY = 0;
            spawnVakjeX = 0;
            spawnVakjeY = 0;
            respawnTime = 5;
            m_name = naam;
            spookjeDood = false;
            spookjeDoodTime = new Stopwatch();

        }

        public void tekenSpookje(Graphics g)
        {         
            Rectangle vierkant = new Rectangle(m_staatopvakje.posVakjeX, m_staatopvakje.posVakjeY, m_parentEnemy.m_parent.zijdeVakje, m_parentEnemy.m_parent.zijdeVakje);
            if (m_parentEnemy.m_parent.powerPellet)
                g.DrawImage(m_parentEnemy.doodSpookje, vierkant);
            else
                g.DrawImage(spookje, vierkant);
        }

        public void MovToVakje(Maptile targetTile)
        {
            if (targetTile == null)
                return;

            Map mapPtr = m_parentEnemy.m_parent;
            if ((mapPtr.canMoveToTile(targetTile.indexVakjeY, targetTile.indexVakjeX) || targetTile.isTileDeur()) && (targetTile != mapPtr.m_Pacman.m_staatopvakje))
            {
                posX = targetTile.posVakjeX;
                posY = targetTile.posVakjeY;

                vakjeX = targetTile.indexVakjeX;
                vakjeY = targetTile.indexVakjeY;

                m_staatopvakje = targetTile;
            }
            else if (targetTile == mapPtr.m_Pacman.m_staatopvakje)
            {
                if (!mapPtr.powerPellet)
                    m_parentEnemy.m_parent.m_parent.ChangeScene(typeof(DoodScene));
                else
                    spookjeIsDood();
                
            }
        }

        public void spookjeIsDood()
        {
            m_staatopvakje = null;
            spookjeDood = true;
            spookjeDoodTime.Restart();
        }

        public void beweegSpookje()
        {
            if (!spookjeDood && m_staatopvakje != null)
            {
                Maptile targettile = m_beweegstrategie.GetNextMaptile();
                MovToVakje(targettile);
            }
        }
    }
}
