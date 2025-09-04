using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Dino
{
    internal class Ground
    {
        private Texture2D _texture;
        private Vector2 _position;
        private float _speed = 300f;

        private int _width = 650;
        private int _height = 10;

        public Vector2 Position => _position;
        public int Width => _width;

        public Ground(Texture2D texture, Vector2 startPosition)
        {
            _texture = texture;
            _position = startPosition;
        }

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            _position.X -= _speed * deltaTime;

        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Rectangle groundRect = new Rectangle(2, _texture.Height - 10, _width, _height);
            spriteBatch.Draw(_texture, _position, groundRect, Color.White);
        }

        public bool IsOffScreen()
        {
            return _position.X <= -_width;
        }

        public void ResetPosition(float newX)
        {
            _position.X = newX;
        }
    }
}
