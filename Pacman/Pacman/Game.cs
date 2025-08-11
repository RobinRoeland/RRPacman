using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pacman
{
    public enum GameState
    {
        StartScherm,
        BeginLevel,
        Spel,
        LevelDood,
        LevelComplete
    };

    public partial class Game : Form
    {
        public Map m_Map;
        public GameState m_currentGameState;
        public Scene m_activeScene;

        public string gameFile = "D:\\Pacman\\";
        public string LastKey;

        public bool m_gameInitialising;
        private Timer m_TekenTimer;
        private Timer m_UpdateGameTimer;
        private BufferedGraphicsContext m_buffercontext;
        private BufferedGraphics m_grafx;
        private int m_fpsCounter;
        private int m_LastfpsCounter;
        private DateTime m_lastfpstime;
        public int m_level;
                public Game()
        {
            InitializeComponent();
            m_gameInitialising = true;
            m_Map = new Map(this);
            m_currentGameState = GameState.StartScherm;
            m_level = 1;
            LastKey = "";
            ChangeScene(typeof(StartLevelScene));

            m_UpdateGameTimer = new Timer();
            m_UpdateGameTimer.Tick += new EventHandler(UpdateGameOnTimer);

            #region teken buffer
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            m_TekenTimer = new System.Windows.Forms.Timer();
            m_TekenTimer.Tick += new EventHandler(this.OnTimer);
            m_buffercontext = BufferedGraphicsManager.Current;
            m_buffercontext.MaximumBuffer = new Size(this.Width + 1, this.Height + 1);
            m_grafx = m_buffercontext.Allocate(this.CreateGraphics(), new Rectangle(0, 0, this.Width, this.Height));
            resizeGameResolution();
            m_lastfpstime = DateTime.Now;
            m_LastfpsCounter = m_fpsCounter = 0;
            #endregion
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            m_Map.leesMap();
            m_gameInitialising = false;

            m_TekenTimer.Interval = 10;
            m_TekenTimer.Start();

            m_UpdateGameTimer.Interval = m_Map.m_enemy.enemyMovSpeed;
            m_UpdateGameTimer.Start();
        }

        public void ChangeScene(Type typeofscene)
        {
            // maakt een nieuw object instance van het gegeven type in de parameter van iets afgeleid van  scene
            Scene nieuwescene = (Scene)Activator.CreateInstance(typeofscene, new object[] { this });
            if (m_activeScene != null)
                m_activeScene.EindScene();
            m_activeScene = nieuwescene;
            m_activeScene.BeginScene();
        }

        private void UpdateGameOnTimer(object sender, EventArgs e)
        {
            if(m_activeScene != null)
            {
                m_activeScene.UpdateScene();
            }

            if (m_currentGameState == GameState.Spel && !m_gameInitialising)
            {
                if (m_Map.powerPelletTime.Elapsed.TotalSeconds >= 10)
                {
                    m_Map.powerPellet = false;
                    m_Map.powerPelletTime.Stop();
                    m_Map.m_Pacman.ghosts = 1;
                }
                if (m_Map.aantalDotsOpMap == 0)
                    m_Map.resetPacDots();

                // update functie
                // move spookjes
                m_Map.m_enemy.updateRespawnSpookjes();
                m_Map.m_enemy.moveEnemies();
                // check collisions
                checkCollisions();
            }
        }

        private void OnTimer(object sender, EventArgs e)
        {
            DrawToBuffer(m_grafx.Graphics);
            m_grafx.Render(Graphics.FromHwnd(this.Handle));
        }



        private void DrawToBuffer(Graphics g)
        {
            //teken achtergrond
            //m_grafx.Graphics.DrawImage(m_Background, 0, 0, this.Width, this.Height);
            Brush black = new SolidBrush(Color.Black);
            Rectangle r = new Rectangle(0, 0, Width, Height);
            g.FillRectangle(black, r);
            black.Dispose();

            if(m_activeScene != null)
                m_activeScene.DrawScene(g);

            //FPS counter logic
            bool showFPScounter = true;
            m_fpsCounter++;
            DateTime currtime = DateTime.Now;
            TimeSpan elapsedSpan = new TimeSpan(currtime.Ticks - m_lastfpstime.Ticks);
            if (elapsedSpan.TotalMilliseconds >= 1000)
            {
                m_LastfpsCounter = m_fpsCounter;
                m_fpsCounter = 0;
                m_lastfpstime = currtime;
            }
            if (showFPScounter)
            {
                SolidBrush brush = new SolidBrush(Color.Wheat);
                Font drawfont = new Font("MV Boli", 16);
                g.DrawString(m_LastfpsCounter.ToString() + "FPS", drawfont, brush, Width - 100, 0);
                drawfont.Dispose();
                brush.Dispose();
            }

        }

        private void MainMenu_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (m_currentGameState == GameState.Spel)
            {
                string keyPressed;

                keyPressed = e.KeyChar.ToString();
                m_Map.beweegSpeler(keyPressed);
            }
        }

        private void Game_Resize(object sender, EventArgs e)
        {
            m_buffercontext.MaximumBuffer = new Size(this.Width, this.Height);
            if (m_grafx != null)
            {
                m_grafx.Dispose();
                m_grafx = null;
            }
            if (m_buffercontext != null)
            { 
                m_grafx = m_buffercontext.Allocate(this.CreateGraphics(), new Rectangle(0, 0, this.Width, this.Height));

                // Cause the background to be cleared and redraw.
                DrawToBuffer(m_grafx.Graphics);
                //this.Refresh();
                m_grafx.Render(Graphics.FromHwnd(this.Handle));
            }
        }

        public void checkCollisions()
        {
            Maptile pacmanTile = m_Map.m_Pacman.m_staatopvakje;
            Spookje spookje = m_Map.m_enemy.staatspookjeopmaptile(pacmanTile);

            if (spookje != null)
            {
                //spookje staat op tile van pacman
                if (m_Map.powerPellet)
                {
                    //powerpellet actief
                    m_Map.m_Pacman.raiseScore(m_Map.m_tiles[pacmanTile.indexVakjeY, pacmanTile.indexVakjeX].letter);

                    spookje.spookjeIsDood();
                }
                else
                {
                    //dood
                    ChangeScene(typeof(DoodScene));
                    //m_Map.resetspel();
                }
            }

        }

        public void resizeGameResolution()
        {
            this.Width = ((m_Map.aantalVakjesX + 1) * m_Map.zijdeVakje) + m_Map.ofsetVakjeX;
            this.Height = ((m_Map.aantalVakjesY + 1) * m_Map.zijdeVakje) + m_Map.ofsetVakjeY + 20;
        }

        private void Game_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (m_currentGameState == GameState.Spel)
            {
                m_Map.beweegSpeler(e.KeyCode);
            }
        }

        public void IncreaseGameLevel()
        {
            m_level++;
        }
    }
}
