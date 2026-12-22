using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBat
{
    class Dripstone
    {
        private Texture2D texture;
        private float topX;
        private float bottomX;
        private int gapTop;
        private bool scored;

        public Dripstone(Texture2D texture, int gapTop)
        {
            this.texture = texture;
            this.gapTop = gapTop;
            topX = 480;
            bottomX = 580;
        }

        public void Update(float dt)
        {
            topX -= 200f * dt;
            bottomX -= 200f * dt;
        }

        public bool IsOffScreen()
        {
            return topX + 80 < 0 && bottomX + 80 < 0;
        }
        private Rectangle GetTopRectangle()
        {
            return new Rectangle((int)topX, gapTop - 600, 80, 600);
        }

        private Rectangle GetBottomRectangle()
        {
            return new Rectangle((int)bottomX, gapTop + 250, 80, 600);
        }

        public bool Hits(Rectangle hitbox)
        {
            // Since we couldn't figure out how to create triangular hitboxes, we made the rectangles a bit smaller and used those instead.
            Rectangle topHitbox = new Rectangle(
                (int)topX + 20, gapTop - 600, 20, 600);

            Rectangle bottomHitbox = new Rectangle(
                (int)bottomX + 20, gapTop + 250, 20, 600);

            return topHitbox.Intersects(hitbox) ||
                bottomHitbox.Intersects(hitbox);
        }
        public bool CheckScored(float batX)
        {
            // The part that detects when the second of the two dripstones is passed and awards points
            if (scored == false && bottomX + 80 < batX)
            {
                scored = true;
                return true;
            }

            return false;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(texture, GetTopRectangle(), null, Color.White, 0f,
                Vector2.Zero, SpriteEffects.FlipVertically, 0f);

            spriteBatch.Draw(texture, GetBottomRectangle(), Color.White);
        }
    }
}
