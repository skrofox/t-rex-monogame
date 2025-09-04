using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Dino
{
    public static class ContentLoader
    {
        public static Texture2D dinoTexture;
        public static Texture2D groundTexture;
        
        public static SpriteFont font;

        public static void LoadContent(ContentManager Content)
        {
            dinoTexture = Content.Load<Texture2D>("100-offline-sprite");
            groundTexture = Content.Load<Texture2D>("100-offline-sprite");
            font = Content.Load<SpriteFont>("arialfont");
        }
    }
}
