using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    public class LevelCompleteScene : Scene
    {
        private Stopwatch startLevelTimer;
        private int m_startLevelDuration;
        private Stopwatch ChangeColorSW;
        private int ChangeColorSWElapse;

        public LevelCompleteScene(Game game) : base(game)
        {
            m_startLevelDuration = 3000;
            ChangeColorSWElapse = 300;
        }

        public override void DrawScene(Graphics g)
        {
            m_THEgame.m_Map.tekenMap(g);
            m_THEgame.m_Map.m_Pacman.zetSpelerOpMap(g);

            Maptile m = m_THEgame.m_Map.getMapTile(11, 9);
            Font f = new Font("Showcard Gothic", 20);
            Brush b = new SolidBrush(Color.Yellow);
            string s = "Level " + m_THEgame.m_level + " Complete!";
            SizeF size = g.MeasureString(s, f);
            g.DrawString(s, f, b, m.centerPosX - (size.Width / 2.0f), m.centerPosY - (size.Height / 2.0f));
        }

        public override void BeginScene()
        {
            m_THEgame.m_currentGameState = GameState.LevelComplete;
            startLevelTimer = new Stopwatch();
            startLevelTimer.Start();
            ChangeColorSW = new Stopwatch();
            ChangeColorSW.Start();
        }

        public override void EindScene()
        {
            m_THEgame.IncreaseGameLevel();
            m_THEgame.m_Map.leesMap();
            m_THEgame.m_Map.powerPellet = false;
        }

        public override void UpdateScene()
        {
            if (ChangeColorSW.ElapsedMilliseconds >= ChangeColorSWElapse)
                ChangeWallColors();

            if (startLevelTimer.ElapsedMilliseconds >= m_startLevelDuration)
            {
                m_THEgame.ChangeScene(typeof(StartLevelScene));
                startLevelTimer.Reset();
            }
        }

        private void ChangeWallColors()
        {
            if (m_THEgame.m_Map.colorWall == Color.DarkBlue)
            {
                m_THEgame.m_Map.colorWall = Color.FromArgb(223, 223, 223);
                m_THEgame.m_Map.colorWallLines = Color.FromArgb(205, 205, 205);
            }
            else if(m_THEgame.m_Map.colorWall == Color.FromArgb(223, 223, 223))
            {
                m_THEgame.m_Map.colorWall = Color.DarkBlue;
                m_THEgame.m_Map.colorWallLines = Color.Yellow;
            }

            ChangeColorSW.Restart();
        }
    }
}
