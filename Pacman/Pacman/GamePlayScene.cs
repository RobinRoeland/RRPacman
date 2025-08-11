using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pacman
{
    public class GamePlayScene: Scene
    {

        public GamePlayScene(Game game): base(game)
        {
            
        }

        public override void DrawScene(Graphics g)
        {
            m_THEgame.m_Map.tekenMap(g);
            m_THEgame.m_Map.m_enemy.tekenEnemies(g);
            m_THEgame.m_Map.m_Pacman.zetSpelerOpMap(g);
            //m_THEgame.m_Map.debugteken(g);
            m_THEgame.lblScore.Text = "Score:" + m_THEgame.m_Map.m_Pacman.Score;
            m_THEgame.Test1.Text = "Dots:" + m_THEgame.m_Map.aantalDotsOpMap;
        }

        public override void BeginScene()
        {
            m_THEgame.m_currentGameState = GameState.Spel;
        }

        public override void EindScene()
        {

        }

        public override void UpdateScene()
        {

        }
    }
}
