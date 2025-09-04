using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Dino
{
    internal class Dino
    {
        private Texture2D _texture;
        private Vector2 _position;

        private int _width = 44;
        private int _height = 48;
        private Rectangle rectDino;

        //Jump
        private bool _isJumping = false;
        private float _jumpPower = -12f;
        private Vector2 _velocity = Vector2.Zero;
        private float _gravity = 0.5f;
        private float _groundY = 300f;
        private KeyboardState _previousKeyState;
        private KeyboardState _currentKeyState;


        private int _startX = 936;
        //loop animation
        //thoi gian doi frame
        private float _interval = 0.08f;
        //tong so frame chay
        private int _frameCount = 2;
        //frame hien tai dang ve
        private int _currentFrame = 0;
        //bộ đếm, để xem đến thời gian đổi sang frame khác chưa
        private float _timer = 0f;
        //private float _interval = 100f;
        public Rectangle Bounds => new Rectangle((int)_position.X, (int)_position.Y, _width, _height);

        public Dino(Texture2D textute, Vector2 position)
        {
            _texture = textute;
            _position = position;
        }

        public void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            //loop animated
            _timer += deltaTime;
            if (_timer >= _interval)
            {
                _currentFrame++;
                if(_currentFrame >= _frameCount)
                {
                    _currentFrame = 0;
                }
                _timer = 0f;
            }

            _currentKeyState = Keyboard.GetState();

            if(_previousKeyState.IsKeyDown(Keys.Space) == _currentKeyState.IsKeyUp(Keys.Space))
            {
                //System.Diagnostics.Debug.WriteLine("Space key is pressed!");
                if (!_isJumping)
                {
                    _isJumping = true;
                    _velocity.Y = _jumpPower;
                }
            }
            if (_isJumping)
            {
                _velocity.Y += _gravity; // trong luc keo xuong lai khi bay len
                _position.Y += _velocity.Y; //cap nhat vi tri theo van toc
                _currentFrame = 0;

                if(_position.Y == _groundY)
                {
                    _position.Y = _groundY;
                    _velocity.Y = 0;
                    _isJumping = false;
                }
            }
            _previousKeyState = _currentKeyState;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            int sourceX = _startX + (_currentFrame * _width);
            //System.Diagnostics.Debug.WriteLine("SourceX: " + sourceX);
            rectDino = new Rectangle(sourceX, 0, _width, _height);
            spriteBatch.Draw(_texture, _position, rectDino, Color.White);
        }
    }
}
