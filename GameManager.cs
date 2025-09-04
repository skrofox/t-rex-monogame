using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Dino
{
    internal class GameManager
    {
        private Dino _dino;
        private Ground _ground1;
        private Ground _ground2;
        public GameManager(){}

        public void Initialize()
        {
            _dino = new Dino(ContentLoader.dinoTexture, new Vector2(100, 300));
            //_ground = new Ground(ContentLoader.groundTexture, new Vector2(50, 300));
            _ground1 = new Ground(ContentLoader.groundTexture, new Vector2(50, 280 + ContentLoader.dinoTexture.Height));
            _ground2 = new Ground(ContentLoader.groundTexture, new Vector2(700, 280 + ContentLoader.dinoTexture.Height));
        }

        public void Update(GameTime gameTime)
        {
            _dino.Update(gameTime);
            _ground1.Update(gameTime);
            _ground2.Update(gameTime);

            // Nếu ground1 ra khỏi màn → đưa nó về sau ground2
            if (_ground1.IsOffScreen())
            {
                _ground1.ResetPosition(_ground2.Position.X + 650);
            }
            // Nếu ground2 ra khỏi màn → đưa nó về sau ground1
            if (_ground2.IsOffScreen())
            {
                _ground2.ResetPosition(_ground1.Position.X + 650);
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            _dino.Draw(spriteBatch);
            _ground1.Draw(spriteBatch);
            _ground2.Draw(spriteBatch);
        }
    }
}
