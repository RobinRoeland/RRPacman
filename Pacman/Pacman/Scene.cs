using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Pacman
{
    public class Scene
    {
        public Game m_THEgame;

        public Scene(Game game)
        {
            m_THEgame = game;
        }

        public virtual void DrawScene(Graphics g)
        {

        }

        public virtual void BeginScene()
        {

        }

        public virtual void EindScene()
        {

        }

        public virtual void UpdateScene()
        {
            
        }
    }
}
