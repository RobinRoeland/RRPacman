using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Pacman
{
    public class Enemy
    {
        public Map m_parent;

        public List<Spookje> m_spookjes = new List<Spookje>();

        public Image doodSpookje;


        public int enemyMovSpeed;
        


        public Enemy(Map parent)
        {
            m_parent = parent;

            doodSpookje = Image.FromFile(m_parent.m_parent.gameFile + "Pacman\\Map\\Enemies\\doodSpookje.png");

            enemyMovSpeed = 300;
        }

        public Spookje maakSpookje(string naam, string fileIMG, Beweegstrategie str)
        {
            Spookje nieuwspookje = geefSpookje(naam);
            if (nieuwspookje != null)
                return nieuwspookje;
            nieuwspookje = new Spookje(this, naam, m_parent.m_parent.gameFile + fileIMG, str);
            m_spookjes.Add(nieuwspookje);
            return nieuwspookje;
        }

        public void removeSpookjes()
        {
            m_spookjes.Clear();
        }

        public Spookje staatspookjeopmaptile(Maptile maptile)
        {
            foreach (Spookje spookje in m_spookjes)
            {
                if (maptile == spookje.m_staatopvakje)
                    return spookje;
            }

            return null;
        }

        public void tekenEnemies(Graphics g)
        {
            foreach (Spookje spookje in m_spookjes)
            {
                if (!spookje.spookjeDood)
                    spookje.tekenSpookje(g);
            }
        }

        public Spookje geefSpookje(string naam)
        {
            foreach (Spookje spookje in m_spookjes)
            {
                if (spookje.m_name == naam)
                {
                    return spookje;
                }
            }

            return null;
        }

        public Spookje geefSpookje(int posX, int posY)
        {
            foreach (Spookje spookje in m_spookjes)
            {
                if (spookje.posX == posX && spookje.posY == posY)
                {
                    return spookje;
                }
            }

            return null;
        }

        public void moveEnemies()
        {
            int a;
            foreach (Spookje spookje in m_spookjes)
            {
                if (spookje.m_name == "Blinky")
                    a = 0;
                spookje.beweegSpookje();
            }
        }

        public void updateRespawnSpookjes()
        {
            foreach (Spookje spookje in m_spookjes)
            {
                if (spookje.spookjeDood && spookje.spookjeDoodTime.Elapsed.TotalSeconds >= spookje.respawnTime)
                {
                    spookje.spookjeDood = false;
                    spookje.spookjeDoodTime.Stop();
                    spookje.spookjeDoodTime.Reset();

                    spookje.m_staatopvakje = m_parent.getMapTile(spookje.spawnVakjeY, spookje.spawnVakjeX);
                    spookje.vakjeX = spookje.spawnVakjeX;
                    spookje.vakjeY = spookje.spawnVakjeY;
                    spookje.posX = spookje.spawnPosX;
                    spookje.posY = spookje.spawnPosY;
                }
            }
        }
    }
}
