using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Timers;
using System.Windows.Forms;
using System.Diagnostics;

namespace Pacman
{
    public class Map
    {
        public Game m_parent;

        public System.Timers.Timer timerSpeler;
        public Speler m_Pacman;
        public Maptile[,] m_tiles;
        public List<Maptile> m_ghostHouse;
        public Enemy m_enemy;

        public bool firstLoad;
        public bool firstLoadCharacters;
        public int zijdeVakje;
        public int ofsetVakjeX;
        public int ofsetVakjeY;
        public string muur;
        public string deur;
        public int aantalPacdotsEnPellets;
        public int aantalDotsOpMap;
        public Color colorWall;
        public Color colorWallLines;

        public bool powerPellet;
        public Stopwatch powerPelletTime;

        public int aantalVakjesX;
        public int aantalVakjesY;
        
        public Map(Game parent)
        {
            m_parent = parent;

            firstLoad = true;
            firstLoadCharacters = true;
            zijdeVakje = 40;
            ofsetVakjeX = 20;
            ofsetVakjeY = m_parent.lblScore.Top + m_parent.lblScore.Height + 2;
            m_Pacman = new Speler(this);
            m_enemy = new Enemy(this);
            aantalVakjesX = 0;
            aantalVakjesY = 0;
            aantalPacdotsEnPellets = 0;
            muur = "X";
            colorWall = Color.DarkBlue;
            colorWallLines = Color.Yellow;
            deur = "D";
            powerPellet = false;
            powerPelletTime = new Stopwatch();

            leesMap();
            
        }

        public void tekenMap(Graphics g)
        {
            int lijndikte = 2;
            int deurDikte = 15;

            SolidBrush mapBrushX = new SolidBrush(colorWall);
            Pen mapPenLines = new Pen(colorWallLines, lijndikte);
            SolidBrush mapBrushO = new SolidBrush(Color.Black);
            SolidBrush mapBrushD = new SolidBrush(Color.AliceBlue);

            Rectangle vierkant = new Rectangle(0, 0, zijdeVakje, zijdeVakje);
            Rectangle deur = new Rectangle(0, 0, zijdeVakje, deurDikte);

            for (int i = 0; i < aantalVakjesY; i++)
            {
                for (int d = 0; d < aantalVakjesX; d++)
                {
                    Maptile t = m_tiles[i, d];

                    if (t == null)
                    {
                        continue;
                    }

                    vierkant.X = t.posVakjeX;
                    vierkant.Y = t.posVakjeY;

                    if (t.letter == "X")
                    {
                        g.FillRectangle(mapBrushX, vierkant);

                        //linkerkant
                        if ((d != 0 && getMapTileLeft(t).letter != "X") || d == 0)
                            g.DrawLine(mapPenLines, t.posVakjeX, t.posVakjeY, t.posVakjeX, t.posVakjeY + zijdeVakje);

                        //rechterkant
                        if ((t.indexVakjeX != aantalVakjesX - 1 && getMapTileRight(t).letter != "X") || t.indexVakjeX == aantalVakjesX - 1)
                            g.DrawLine(mapPenLines, t.posVakjeX + zijdeVakje - lijndikte / 2, t.posVakjeY, t.posVakjeX + zijdeVakje - lijndikte / 2, t.posVakjeY + zijdeVakje);

                        //bovenkant
                        if ((t.indexVakjeY != 0 && getMapTileUp(t).letter != "X") || t.indexVakjeY == 0)
                            g.DrawLine(mapPenLines, t.posVakjeX, t.posVakjeY, t.posVakjeX + zijdeVakje, t.posVakjeY);

                        //onderkant
                        if ((t.indexVakjeY != aantalVakjesY - 1 && getMapTileDown(t).letter != "X") || t.indexVakjeY == aantalVakjesY - 1)
                            g.DrawLine(mapPenLines, t.posVakjeX, t.posVakjeY + zijdeVakje - lijndikte / 2, t.posVakjeX + zijdeVakje, t.posVakjeY + zijdeVakje - lijndikte / 2);
                    }
                    else if (t.letter == "O" || t.letter == "-" || t.letter == "B" || t.letter == "G" || t.letter == "E")
                    {
                        g.FillRectangle(mapBrushO, vierkant);

                        t.tekenPacDot(g);
                    }
                    else if (t.letter == "D" && (m_parent.m_currentGameState == GameState.Spel || m_parent.m_currentGameState == GameState.BeginLevel))
                    {
                        if (m_enemy.staatspookjeopmaptile(t) == null)
                        {
                            //Deur Verticaal
                            if ((t.indexVakjeY != aantalVakjesY - 1 && getMapTileDown(t).letter == "X") && (t.indexVakjeX != 0 && getMapTileUp(t).letter == "X"))
                            {
                                deur.X = t.posVakjeX + ((zijdeVakje / 2) - (deurDikte / 2));
                                deur.Y = t.posVakjeY;
                                deur.Width = deurDikte;
                                deur.Height = zijdeVakje;
                            }
                            //Deur Horizontaal
                            else if ((t.indexVakjeX != aantalVakjesX - 1 && getMapTileRight(t).letter == "X") && (t.indexVakjeY != 0 && getMapTileLeft(t).letter == "X"))
                            {
                                deur.X = t.posVakjeX;
                                deur.Y = t.posVakjeY + ((zijdeVakje / 2) - (deurDikte / 2)) - 1;
                                deur.Width = zijdeVakje;
                                deur.Height = deurDikte;
                            }

                            g.FillRectangle(mapBrushD, deur);
                        }   
                    }
                }
            }
        }
    
        public void debugteken(Graphics g)
        {
            SolidBrush mapBrushD = new SolidBrush(Color.AliceBlue);
            Font font = new Font("Arial", 16);

            for (int i = 0; i < aantalVakjesY; i++)
            {
                for (int d = 0; d < aantalVakjesX; d++)
                {
                    Maptile t = m_tiles[i, d];

                    if (t == null)
                    {
                        continue;
                    }

                    g.DrawString(t.letter, font, mapBrushD, t.centerPosX, t.centerPosY);
                }
            }
        }
    
        public void leesMap()
        {
            string mapVoorSR = m_parent.gameFile + "\\Pacman\\Map\\MapOriginalPacMan.txt";

            StreamReader sr = new StreamReader(mapVoorSR);
            int aantalRijen = 0;
            int aantalKolommen = 0;

            while (!sr.EndOfStream)
            {
                string lijn = sr.ReadLine();
                if (lijn == "[Characters]")
                    break;

                aantalRijen++;

                if (lijn.Length > aantalKolommen)
                {
                    aantalKolommen = lijn.Length;
                }
            }
            sr.Close();
            m_tiles = new Maptile[aantalRijen, aantalKolommen];
            m_ghostHouse = new List<Maptile>();
            aantalVakjesX = aantalKolommen;
            aantalVakjesY = aantalRijen;

            StreamReader sr2 = new StreamReader(mapVoorSR);
            int i = 0;

            while (!sr2.EndOfStream)
            {
                string stream = sr2.ReadLine();
                if (stream != "[Characters]")
                {
                    for (int d = 0; d < stream.Length; d++)
                    {
                        string srChar = stream.Substring(d, 1);
                        Maptile t;
                        if (srChar != "G" && srChar != "E")
                            t = new Maptile(this);
                        else
                        {
                            t = new GhostHouseTile(srChar, this);
                            m_ghostHouse.Add(t);
                        }

                        if ((srChar == "O" || srChar == "B") && firstLoad)
                            aantalPacdotsEnPellets++;

                        aantalDotsOpMap = aantalPacdotsEnPellets;
                        t.letter = srChar;
                        t.indexVakjeX = d;
                        t.indexVakjeY = i;
                        m_tiles[i, d] = t;
                    }

                    i++;
                }
                else
                    break;
            }
            m_enemy.removeSpookjes();

            initPos();

            
            while (!sr2.EndOfStream)
            {
                string stream = sr2.ReadLine();
                string[] info = stream.Split(';');
                initPos(info);
            }

            sr2.Close();

            foreach (Maptile maptile in m_tiles)
            {
                if (maptile == m_Pacman.m_staatopvakje)
                { 
                    if( maptile.letter == "O")
                    {
                        maptile.letter = "-";
                        m_Pacman.direction = "";

                        if (firstLoad)
                            aantalPacdotsEnPellets--;
                    }
                    else if (maptile.letter == "B")
                    {
                        maptile.letter = "-";
                        m_Pacman.direction = "";

                        if (firstLoad)
                            aantalPacdotsEnPellets--;
                    }
                }
            }

            firstLoad = false;
        }

        public void initPos()
        {
            int posX = ofsetVakjeX;
            int posY = ofsetVakjeY;

            Rectangle vierkant = new Rectangle(posX, posY, zijdeVakje, zijdeVakje);

            for (int i = 0; i < aantalVakjesY; i++)
            {
                for (int d = 0; d < aantalVakjesX; d++)
                {
                    Maptile t = m_tiles[i, d];

                    if (t == null)
                    {
                        continue;
                    }
                    
                    posY = i * zijdeVakje + ofsetVakjeY;
                    vierkant.Y = posY;
                    posX = d * zijdeVakje + ofsetVakjeX;
                    vierkant.X = posX;

                    t.zetPos(posX, posY);
                }
            }
        }

        public void initPos(string[] info)
        {

            int posX = ofsetVakjeX;
            int posY = ofsetVakjeY;

            string naam = info[0];
            string IMGfile = info[2];

            string[] vakjeXY = info[1].Split(',');

            Rectangle vierkant = new Rectangle(posX, posY, zijdeVakje, zijdeVakje);

            try
            {
                int vakjeY = int.Parse(vakjeXY[0]);
                int vakjeX = int.Parse(vakjeXY[1]);
                
                //naam
                if (naam != "")
                {
                    

                    if (naam != "Pacman" )
                    {
                        Spookje spookje = m_enemy.maakSpookje(naam, IMGfile, new Randomstrategie());
                        spookje.posX = posX;
                        spookje.posY = posY;

                        spookje.vakjeX = vakjeX;
                        spookje.vakjeY = vakjeY;
                        spookje.spawnVakjeX = vakjeX;
                        spookje.spawnVakjeY = vakjeY;

                        spookje.m_staatopvakje = getMapTile(vakjeY, vakjeX);
                    }
                    else 
                    {
                        //pacman
                        m_Pacman.positiePacmanX = posX;
                        m_Pacman.positiePacmanY = posY;

                        m_Pacman.vakjePacmanX = vakjeX;
                        m_Pacman.vakjePacmanY = vakjeY;

                        m_Pacman.m_staatopvakje = getMapTile(vakjeY, vakjeX);

                    }
                }

                posX = posX + zijdeVakje;
                vierkant.X = posX;
                posY = posY + zijdeVakje;
                vierkant.Y = posY;
            }
            catch{} 
        }

        //old movement
        public void beweegSpeler(string keyPressed)
        {

            if (keyPressed.ToUpper() == "4" )
            {
                
                m_parent.LastKey = keyPressed;

                m_Pacman.movePlayerTo("Left");
                
            }
            else if (keyPressed.ToUpper() == "8")
            {              
                
                m_parent.LastKey = keyPressed;

                m_Pacman.movePlayerTo("Up");
               
            }
            else if (keyPressed.ToUpper() == "6")
            {  
               
                m_parent.LastKey = keyPressed;

                m_Pacman.movePlayerTo("Right");
                
            }
            else if (keyPressed.ToUpper() == "2")
            {

                m_parent.LastKey = keyPressed;

                m_Pacman.movePlayerTo("Down");
                
            }
        }

        //new movement
        public void beweegSpeler(Keys keyPressed)
        {

            if (keyPressed == Keys.Left)
            {

                //m_parent.LastKey = keyPressed;

                m_Pacman.movePlayerTo("Left");

            }
            else if (keyPressed == Keys.Up)
            {

                //m_parent.LastKey = keyPressed;

                m_Pacman.movePlayerTo("Up");

            }
            else if (keyPressed == Keys.Right)
            {

                //m_parent.LastKey = keyPressed;

                m_Pacman.movePlayerTo("Right");

            }
            else if (keyPressed == Keys.Down)
            {

                //m_parent.LastKey = keyPressed;

                m_Pacman.movePlayerTo("Down");

            }
        }

        public bool canMoveToTile(int Y, int X)
        {
            try
            {
                if (X >= 0 && (m_tiles[Y, X].letter == muur || m_tiles[Y, X].letter == deur))
                    return false;
            }
            catch
            {
                return false;
            }
            
            return true;
        }

        public void resetspel()
        {
            m_parent.m_gameInitialising = true;
            m_Pacman.Score = 0;
            aantalDotsOpMap = 0;
            m_Pacman.direction = "";
            m_Pacman.positiePacmanX = m_Pacman.startPosPacmanX;
            m_Pacman.positiePacmanY = m_Pacman.startPosPacmanY;
            powerPellet = false;
            firstLoadCharacters = true;
            leesMap();
            m_parent.m_gameInitialising = false;
        }

        public void resetPacDots()
        {
            m_parent.ChangeScene(typeof(LevelCompleteScene));
        }

        public Maptile getMapTile(int Y, int X)
        {
            if (Y < 0 || Y >= aantalVakjesY)
                return null;
            if (X < 0 || X >= aantalVakjesX)
                return null;
            return m_tiles[Y, X];
        }

        public Maptile getMapTileLeft(Maptile mapTile)
        {
            int Y = mapTile.indexVakjeY;
            int X = mapTile.indexVakjeX - 1;
            return getMapTile(Y, X);
        }

        public Maptile getMapTileRight(Maptile mapTile)
        {
            int Y = mapTile.indexVakjeY;
            int X = mapTile.indexVakjeX + 1;
            return getMapTile(Y, X);
        }

        public Maptile getMapTileUp(Maptile mapTile)
        {
            int Y = mapTile.indexVakjeY - 1;
            int X = mapTile.indexVakjeX;
            return getMapTile(Y,X);
        }

        public Maptile getMapTileDown(Maptile mapTile)
        {
            int Y = mapTile.indexVakjeY + 1;
            int X = mapTile.indexVakjeX;
            return getMapTile(Y, X);
        }

        public bool isIntersection(Maptile mt)
        {
            int aantalRichtingen = 0;

            Maptile mtlinks = getMapTile(mt.indexVakjeY, mt.indexVakjeX - 1);
            if (mtlinks != null && mtlinks.letter != muur)
                aantalRichtingen++;
            Maptile mtrechts = getMapTile(mt.indexVakjeY, mt.indexVakjeX + 1);
            if (mtrechts != null && mtrechts.letter != muur)
                aantalRichtingen++;
            Maptile mtboven = getMapTile(mt.indexVakjeY - 1, mt.indexVakjeX);
            if (mtboven != null && mtboven.letter != muur)
                aantalRichtingen++;
            Maptile mtonder = getMapTile(mt.indexVakjeY + 1, mt.indexVakjeX);
            if (mtonder != null && mtonder.letter != muur)
                aantalRichtingen++;

            if (aantalRichtingen > 2)
            {
                return true;
            }

            return false;
        }

        public Maptile getFreeGhostHouseTile()
        {
            List<Maptile> tmpList = new List<Maptile>();

            foreach (Maptile maptile in m_ghostHouse)
            {
                tmpList.Add(maptile);
            }

            Random random = new Random();
            while (tmpList.Count() > 0)
            {
                int randomGetal = random.Next(0, tmpList.Count());
                Maptile test = tmpList[randomGetal];

                if (test.isMaptileEmpty())
                    return test;

                tmpList.RemoveAt(randomGetal);
            }

            return null;
        }

        public void checkTunnel(Speler pacman, string richting)
        {
            if (pacman.vakjePacmanX == 0 && richting == "Left")
            {
                //tunnel
                if (m_tiles[pacman.vakjePacmanY, aantalVakjesX - 1].letter != muur)
                {
                    pacman.vakjePacmanX = aantalVakjesX - 1;

                    pacman.m_staatopvakje = getMapTile(pacman.vakjePacmanY, pacman.vakjePacmanX);

                    pacman.positiePacmanX = (zijdeVakje * aantalVakjesX) - ofsetVakjeX;
                    pacman.direction = richting;
                }
            }
            else if (pacman.vakjePacmanX == aantalVakjesX - 1 && richting == "Right")
            {
                //tunnel
                if (m_tiles[pacman.vakjePacmanY, 0].letter != muur)
                {
                    pacman.vakjePacmanX = 0;

                    pacman.m_staatopvakje = getMapTile(pacman.vakjePacmanY, pacman.vakjePacmanX);

                    pacman.positiePacmanX = zijdeVakje - ofsetVakjeX;
                    pacman.direction = richting;
                }
            }
            else if (pacman.vakjePacmanY == 0 && richting == "Up")
            {
                //tunnel
                if (m_tiles[aantalVakjesY - 1, pacman.vakjePacmanX].letter != muur)
                {
                    pacman.vakjePacmanY = aantalVakjesY - 1;

                    pacman.m_staatopvakje = getMapTile(pacman.vakjePacmanY, pacman.vakjePacmanX);

                    pacman.positiePacmanY = (zijdeVakje * aantalVakjesY) - ofsetVakjeY;
                    pacman.direction = richting;
                }
            }
            else if (pacman.vakjePacmanY == aantalVakjesY - 1 && richting == "Down")
            {
                //tunnel
                if (m_tiles[0, pacman.vakjePacmanX].letter != muur)
                {
                    pacman.vakjePacmanY = 0;

                    pacman.m_staatopvakje = getMapTile(pacman.vakjePacmanY, pacman.vakjePacmanX);

                    pacman.positiePacmanY = zijdeVakje - ofsetVakjeY;
                    pacman.direction = richting;
                }
            }
        }

        public Maptile checkTunnel(Spookje spookje, string richting)
        {

            if (spookje.vakjeX == 0 && richting == "Left")
            {
                //tunnel
                if (m_tiles[spookje.vakjeY, aantalVakjesX - 1].letter != muur)
                {
                    spookje.vakjeX = aantalVakjesX - 1;

                    Maptile volgondVakje = getMapTile(spookje.vakjeY, spookje.vakjeX);

                    spookje.positieSpookjeX = (zijdeVakje * aantalVakjesX) - ofsetVakjeX;

                    return volgondVakje;
                }
            }
            else if (spookje.vakjeX == aantalVakjesX - 1 && richting == "Right")
            {
                //tunnel
                if (m_tiles[spookje.vakjeY, 0].letter != muur)
                {
                    spookje.vakjeX = 0;

                    Maptile volgondVakje = getMapTile(spookje.vakjeY, spookje.vakjeX);

                    spookje.positieSpookjeX = zijdeVakje - ofsetVakjeX;

                    return volgondVakje;
                }
            }
            else if (spookje.vakjeY == 0 && richting == "Up")
            {
                //tunnel
                if (m_tiles[aantalVakjesY - 1, spookje.vakjeX].letter != muur)
                {
                    spookje.vakjeY = aantalVakjesY - 1;

                    Maptile volgondVakje = getMapTile(spookje.vakjeY, spookje.vakjeX);

                    spookje.positieSpookjeY = (zijdeVakje * aantalVakjesY) - ofsetVakjeY;

                    return volgondVakje;
                }
            }
            else if (spookje.vakjeY == aantalVakjesY - 1 && richting == "Down")
            {
                //tunnel
                if (m_tiles[0, spookje.vakjeX].letter != muur)
                {
                    spookje.vakjeY = 0;

                    Maptile volgondVakje = getMapTile(spookje.vakjeY, spookje.vakjeY);

                    spookje.positieSpookjeY = zijdeVakje - ofsetVakjeY;

                    return volgondVakje;
                }
            }

            return null;
        }
    }
}