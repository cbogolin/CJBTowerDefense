using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace CJBTowerDefense
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        //my variables
        private float smoothMove;

        private Texture2D ballTexture;
        private Vector2 ballPos;
        private float ballSpeed;
        //private Enemy enemy;
        private Vector2 screenSize;
        private List<Enemy> enemyList;
        private static Random enemySpawnY;
        private bool ballCanMove;
        private SpriteFont font;
        string enemiesLeft;


        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            graphics.PreferredBackBufferWidth = 1200;  // set this value to the desired width of your window
            graphics.PreferredBackBufferHeight = 900;   // set this value to the desired height of your window
            graphics.ApplyChanges();
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            ballPos = new Vector2(graphics.PreferredBackBufferWidth / 2,
                graphics.PreferredBackBufferHeight / 2);

            screenSize = new Vector2(graphics.PreferredBackBufferWidth, graphics.PreferredBackBufferHeight);

            ballSpeed = 200f;

            enemySpawnY = new Random();

            enemyList = new List<Enemy>();

            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            ballTexture = Content.Load<Texture2D>("ball");
            font = Content.Load<SpriteFont>("Enemies");
            
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            smoothMove = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var kstate = Keyboard.GetState();
            var tempBallPos = ballPos;
            ballCanMove = true;

            //Moving the Ball
            if (kstate.IsKeyDown(Keys.W))
                tempBallPos.Y -= ballSpeed * smoothMove;

            if (kstate.IsKeyDown(Keys.S))
                tempBallPos.Y += ballSpeed * smoothMove;

            if (kstate.IsKeyDown(Keys.A))
                tempBallPos.X -= ballSpeed * smoothMove;

            if (kstate.IsKeyDown(Keys.D))
                tempBallPos.X += ballSpeed * smoothMove;

            //Spawning Enemies
            if(gameTime.TotalGameTime.Milliseconds % 2000 == 0)
            {
                enemyList.Add(new Enemy(new Vector2(10, 450 + enemySpawnY.Next(-200, 200)), 100f, "enemy"));
                enemyList[enemyList.Count-1].Load(Content);
            }

            for (int i = 0; i < enemyList.Count; i++)
            {
                var enemy = enemyList[i];

                if (CollisionCheck(enemy.Pos, tempBallPos, ballTexture.Width/2, enemy.Texture.Width/2))
                {
                    ballCanMove = false;
                    enemyList.RemoveAt(i);
                    i--;
                }
                else
                {
                    enemy.Move(smoothMove, graphics);
                }
            }

            enemiesLeft = $"Enemies Left: {enemyList.Count}";
            

            if (ballCanMove)
                ballPos = tempBallPos;

            ballPos.X = Math.Min(Math.Max(ballTexture.Width / 2, ballPos.X), screenSize.X - ballTexture.Width / 2);
            ballPos.Y = Math.Min(Math.Max(ballTexture.Height / 2, ballPos.Y), screenSize.Y - ballTexture.Height / 2);

            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            spriteBatch.Begin();

            spriteBatch.Draw(
                ballTexture,
                ballPos,
                null,
                Color.White,
                0f,
                new Vector2(ballTexture.Width / 2, ballTexture.Height / 2),
                Vector2.One,
                SpriteEffects.None,
                0f);

            foreach(Enemy enemy in enemyList)
                enemy.Draw(spriteBatch);

            spriteBatch.DrawString(font, enemiesLeft, new Vector2(screenSize.X - 300, screenSize.Y - 100), Color.Black);
            
            spriteBatch.End();

            base.Draw(gameTime);
        }

        private bool CollisionCheck(Vector2 position1, Vector2 position2, int radius1, int radius2)
        {
            if (Math.Sqrt(Math.Pow(Math.Abs(position1.X - position2.X), 2) + Math.Pow(Math.Abs(position1.Y - position2.Y), 2)) < radius1 + radius2)
                return true;
            else
                return false;
        }
    }
}
