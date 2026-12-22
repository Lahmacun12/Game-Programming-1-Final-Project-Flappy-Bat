using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBat
{
    class UIManager
    {
        private SpriteFont font;

        public UIManager(SpriteFont font)
        {
            this.font = font;
        }

        private void DrawText(SpriteBatch spriteBatch, string text, float y, float scale, Color color)
        {
            Vector2 size = font.MeasureString(text) * scale;
            Vector2 position = new Vector2((480 - size.X) / 2f, y);

            spriteBatch.DrawString(font, text, position + new Vector2(4, 4), Color.Black, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
            spriteBatch.DrawString(font, text, position, color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        public void DrawMenu(SpriteBatch spriteBatch, int winScore)
        {
            DrawText(spriteBatch, "FLAPPY BAT", 130, 1.6f, Color.Yellow);
            DrawText(spriteBatch, "Reach " + winScore + " points to win!", 230, 0.6f, Color.White);
            DrawText(spriteBatch, "Press SPACE to play", 480, 0.7f, Color.White);
            DrawText(spriteBatch, "SPACE = flap     ESC = quit", 540, 0.45f, Color.White);
        }
        public void DrawScore(SpriteBatch spriteBatch, int score, int winScore)
        {
            DrawText(spriteBatch, score + " / " + winScore, 50, 1.3f, Color.White);
        }

        public void DrawEnd(SpriteBatch spriteBatch, bool won, int score, bool canRestart)
        {
            if (won)
            {
                DrawText(spriteBatch, "YOU WIN!", 200, 1.6f, Color.LimeGreen);
            }
            else
            {
                DrawText(spriteBatch, "GAME OVER", 200, 1.5f, Color.Red);
            }

            DrawText(spriteBatch, "Score: " + score, 320, 0.9f, Color.White);

            if (canRestart)
            {
                DrawText(spriteBatch, "Press SPACE to restart", 500, 0.6f, Color.White);
            }
        }
    }
}
