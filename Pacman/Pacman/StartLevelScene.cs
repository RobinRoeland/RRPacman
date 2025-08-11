using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Pacman
{
    public class StartLevelScene : Scene
    {
        private int m_startLevelDuration;
        private Stopwatch startLevelTimer;

        public StartLevelScene(Game game) : base(game)
        {
            m_startLevelDuration = 4000;
        }

        public override void DrawScene(Graphics g)
        {
            m_THEgame.m_Map.tekenMap(g);
            m_THEgame.m_Map.m_enemy.tekenEnemies(g);
            m_THEgame.m_Map.m_Pacman.zetSpelerOpMap(g);
            Maptile m = m_THEgame.m_Map.getMapTile(11, 9);
            Font f = new Font("Showcard Gothic",20);
            Brush b =  new SolidBrush(Color.Yellow);

            string s = "Ready? Level " + m_THEgame.m_level + "!";
            SizeF size = g.MeasureString(s, f);

            g.DrawString(s, f, b, m.centerPosX - (size.Width / 2.0f), m.centerPosY - (size.Height / 2.0f));
        }

        public override void BeginScene()
        {
            m_THEgame.m_currentGameState = GameState.BeginLevel;
            startLevelTimer = new Stopwatch();
            startLevelTimer.Start();
        }
        
        public override void EindScene()
        {

        }

        public override void UpdateScene()
        {
            if (startLevelTimer.ElapsedMilliseconds >= m_startLevelDuration)
            {
                m_THEgame.ChangeScene(typeof(GamePlayScene));
                startLevelTimer.Reset();
            }
        }
    }
}
