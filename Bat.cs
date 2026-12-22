using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBat
{
    class Bat
    {
        private Texture2D sheet;
        private Vector2 position;
        private float speed;
        private int frame;
        private float frameTimer;
        private float rotation;
        private bool spinning;

        public Bat(Texture2D sheet)
        {
            this.sheet = sheet;
            Reset();
        }

        public void Reset()
        {
            position = new Vector2(120, 360);
            speed = 0;
            frame = 0;
            frameTimer = 0;
            rotation = 0;
            spinning = false;
        }

        public void Flap()
        {
            speed = -480f;
        }

        // The part where three frames form an animation
        public void Animate(float dt)
        {
            frameTimer += dt;

            if (frameTimer >= 0.1f)
            {
                frameTimer = 0;
                frame = (frame + 1) % 3;
            }
        }

        public void Update(float dt)
        {
            Animate(dt);

            speed += 1500f * dt;
            position.Y += speed * dt;

            if (position.Y < 17)
            {
                position.Y = 17;
                speed = 0;
            }
        }

        // The part that initiates the bat's turn
        public void StartSpin()
        {
            rotation = 0;
            spinning = true;
        }

        public void UpdateSpin(float dt)
        {
            if (spinning)
            {
                rotation += 12f * dt;

                // Two pi radians is equal to one full rotation—that is, 360 degrees—which allows the bat to complete a full turn.
                if (rotation >= MathHelper.TwoPi)
                {
                    rotation = 0;
                    spinning = false;
                }
            }
        }

        public float GetX()
        {
            return position.X;
        }

        public Rectangle GetHitbox()
        {
            // The center of the bat's hitbox
            return new Rectangle((int)position.X - 25, (int)position.Y - 18, 50, 36);
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            Rectangle source = new Rectangle(frame * 48, 0, 48, 34);

            spriteBatch.Draw(sheet, position, source, Color.White, rotation,
                new Vector2(24, 17), 1.5f, SpriteEffects.None, 0f);
        }
    }
}
