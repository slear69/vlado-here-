using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace TargetGame
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private Texture2D targetTexture;
        private Vector2 targetPosition;
        Texture2D background;

        private MouseState previousMouse;
        private Random random = new Random();

        private int score = 0;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            // Load your target image
            targetTexture = Content.Load<Texture2D>("target");
            background = Content.Load<Texture2D>("backround");
            MoveTarget();
        }

        private void MoveTarget()
        {
            int maxX = GraphicsDevice.Viewport.Width - targetTexture.Width;
            int maxY = GraphicsDevice.Viewport.Height - targetTexture.Height;

            targetPosition = new Vector2(
                random.Next(0, maxX),
                random.Next(0, maxY)
            );
        }

        protected override void Update(GameTime gameTime)
        {
            MouseState mouse = Mouse.GetState();

            if (mouse.LeftButton == ButtonState.Pressed &&
                previousMouse.LeftButton == ButtonState.Released)
            {
                Rectangle targetRect = new Rectangle(
                    (int)targetPosition.X,
                    (int)targetPosition.Y,
                    targetTexture.Width,
                    targetTexture.Height);

                if (targetRect.Contains(mouse.Position))
                {
                    score++;
                    MoveTarget();
                }
            }

            previousMouse = mouse;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            spriteBatch.Begin();

            spriteBatch.Draw(targetTexture, targetPosition, Color.White);
            spriteBatch.Draw(background, targetPosition, Color.White);
            //to lod imeges in your project go in content open content.mgcb click on the box withe the plus and the blac outline finde the imeg and then after choseing it click on the half box with an erow pointing down and after that just change the name to the names on the file no need for wextentions

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}