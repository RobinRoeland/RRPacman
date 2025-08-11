using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    public class DoodScene : Scene
    {
        private Stopwatch startLevelTimer;
        private int m_startLevelDuration;

        public DoodScene(Game game) : base(game)
        {
            m_startLevelDuration = 4000;
        }

        public override void DrawScene(Graphics g)
        {
            m_THEgame.m_Map.tekenMap(g);
            m_THEgame.m_Map.m_Pacman.zetSpelerOpMap(g);

            Maptile m = m_THEgame.m_Map.getMapTile(11, 9);
            Font f = new Font("Showcard Gothic", 20);
            Brush b = new SolidBrush(Color.Yellow);
            string s = "Level " + m_THEgame.m_level + " Failed!";
            SizeF size = g.MeasureString(s, f);
            g.DrawString(s, f, b, m.centerPosX - (size.Width / 2.0f), m.centerPosY - (size.Height / 2.0f)); 
        }

        public override void BeginScene()
        {
            m_THEgame.m_currentGameState = GameState.LevelDood;
            startLevelTimer = new Stopwatch();
            startLevelTimer.Start();
        }

        public override void EindScene()
        {
            m_THEgame.m_Map.resetspel();
        }

        public override void UpdateScene()
        {
            if (startLevelTimer.ElapsedMilliseconds >= m_startLevelDuration)
            {
                m_THEgame.ChangeScene(typeof(StartLevelScene));
                startLevelTimer.Reset();
            }
        }
    }
}
