using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CJBTowerDefense
{
    public class Enemy
    {
        private float speed;
        private Vector2 pos;
        private string textureName;
        private Texture2D texture;



        public Enemy(Vector2 startPos, float speed, string textureName)
        {
            this.speed = speed;
            pos = startPos;
            this.textureName = textureName;
        }

        public void Load(ContentManager content)
        {
            try
            {
                texture = content.Load<Texture2D>(textureName);
            }
            catch (Exception err)
            {
                Console.WriteLine(err);
            }
        }

        public void Move(float smoothMove, GraphicsDeviceManager graphics)
        {
            pos.X += speed * smoothMove;

            pos.X = Math.Min(Math.Max(texture.Width / 2, pos.X), graphics.PreferredBackBufferWidth - texture.Width / 2);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(
                texture,
                pos,
                null,
                Color.White,
                0f,
                new Vector2(texture.Width / 2, texture.Height / 2),
                new Vector2(1,1),
                SpriteEffects.None,
                0f);
        }

        public Vector2 Pos { get { return pos; } }

        public Texture2D Texture { get { return texture; } }
    }
}
