using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;

namespace Pacman
{
    public class Speler
    {
        Map m_parent;
        public Maptile m_staatopvakje;
        
        public string direction;
        public int positiePacmanX;
        public int positiePacmanY;
        public int vakjePacmanY;
        public int vakjePacmanX;
        public int Score;
        public int startPosPacmanX;
        public int startPosPacmanY;
        public int startVakjePacmanX;
        public int startVakjePacmanY;
        public string pacmanLetter;

        public int ghosts = 1;

        Dictionary<string, Image> m_PacmanImg;

        public Speler(Map parent)
        {
            m_parent = parent;
            m_staatopvakje = null;

            m_PacmanImg = new Dictionary<string, Image>();

            m_PacmanImg["PacMan"] = Image.FromFile(m_parent.m_parent.gameFile + "\\Pacman\\Map\\Pacman\\PacMan.png");
            m_PacmanImg["PacManLeft"] = Image.FromFile(m_parent.m_parent.gameFile + "\\Pacman\\Map\\Pacman\\PacManLeft.png");
            m_PacmanImg["PacManUp"] = Image.FromFile(m_parent.m_parent.gameFile + "\\Pacman\\Map\\Pacman\\PacManUp.png");
            m_PacmanImg["PacManRight"] = Image.FromFile(m_parent.m_parent.gameFile + "\\Pacman\\Map\\Pacman\\PacManRight.png");
            m_PacmanImg["PacManDown"] = Image.FromFile(m_parent.m_parent.gameFile + "\\Pacman\\Map\\Pacman\\PacManDown.png");

            direction = "";
            positiePacmanX = 0;
            positiePacmanY = 0;
            vakjePacmanY = 0;
            vakjePacmanX = 0;
            Score = 0;
            startPosPacmanX = 0;
            startPosPacmanY = 0;
            startVakjePacmanX = 0;
            startVakjePacmanY = 0;
            pacmanLetter = "P";
        }

        public void zetSpelerOpMap(Graphics g)
        {
            if (m_staatopvakje == null)
                return;

            Rectangle vierkant = new Rectangle(m_staatopvakje.posVakjeX, m_staatopvakje.posVakjeY, m_parent.zijdeVakje, m_parent.zijdeVakje);
            string imagePacman = "PacMan" + direction;

            g.DrawImage(m_PacmanImg[imagePacman], vierkant);
        }

        public void movePlayerTo(string richting)
        {
            int volgendVakjeX = vakjePacmanX;
            int volgendVakjeY = vakjePacmanY;

            if (richting == "Left")
                volgendVakjeX = vakjePacmanX - 1;
            else if (richting == "Right")
                volgendVakjeX = vakjePacmanX + 1;
            else if (richting == "Up")
                volgendVakjeY = vakjePacmanY - 1;
            else if (richting == "Down")
                volgendVakjeY = vakjePacmanY + 1;

            Maptile volgendvakje = m_parent.getMapTile(volgendVakjeY, volgendVakjeX);
            Spookje spookjeOpVolgendVakje = m_parent.m_enemy.staatspookjeopmaptile(volgendvakje);

            if (volgendvakje != null)
            {
                if (m_parent.canMoveToTile(volgendVakjeY, volgendVakjeX))
                {
                    if (spookjeOpVolgendVakje != null)
                        raiseScore("SPOOKJE");
                    else
                        raiseScore(m_parent.m_tiles[volgendVakjeY, volgendVakjeX].letter);

                    if (m_parent.m_tiles[volgendVakjeY, volgendVakjeX].letter == "O" || m_parent.m_tiles[volgendVakjeY, volgendVakjeX].letter == "B")
                        m_parent.aantalDotsOpMap--;

                    m_parent.m_tiles[vakjePacmanY, vakjePacmanX].letter = "-";

                    vakjePacmanX = volgendvakje.indexVakjeX;
                    vakjePacmanY = volgendvakje.indexVakjeY;

                    m_staatopvakje = volgendvakje;

                    positiePacmanX = volgendvakje.posVakjeX;
                    positiePacmanY = volgendvakje.posVakjeY;

                    direction = richting;
                }
            }
            else
                m_parent.checkTunnel(this, richting);
            
            m_parent.m_parent.checkCollisions();
        }

        public void raiseScore(string letter)
        {
            //pac-dot      = 10pts O->map :D
            //power-pallet = 50pts B->map :D
            //1st ghost    = 200pts :D
            //2nd ghost    = 400pts :D
            //3rd ghost    = 800pts :D
            //4th ghost    = 1600pts :D
            //cherry       = 100pts
            //strawberry   = 300pts
            //orange       = 500pts
            //apple        = 700pts
            //melon        = 1000pts
            //Galaxian     = 2000pts
            //Bell         = 3000pts
            //Key          = 5000pts

            if (letter == "O")
            {
                Score = Score + 10;
            }
            else if (letter == "B")
            {
                Score = Score + 50;
                m_parent.powerPellet = true;
                m_parent.powerPelletTime.Restart();
            }
            else if (letter == "SPOOKJE" && m_parent.powerPellet == true)
            {
                Score = Score + (200 * ghosts);

                if (ghosts <= 4 && m_parent.powerPellet)
                    ghosts = ghosts * 2;
                else
                    ghosts = 1;
            }

        }
    }
}
