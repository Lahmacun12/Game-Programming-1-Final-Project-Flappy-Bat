using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlappyBat
{
    class DripstoneManager
    {
        private List<Dripstone> dripstones = new List<Dripstone>();
        private Texture2D dripstoneTexture;
        private Random random = new Random();
        private float spawnTimer;

        public DripstoneManager(Texture2D dripstoneTexture)
        {
            this.dripstoneTexture = dripstoneTexture;
            Reset();
        }

        public void Reset()
        {
            dripstones.Clear();
            spawnTimer = 1.6f;
        }

        public void Update(float dt)
        {
            spawnTimer += dt;

            if (spawnTimer >= 1.6f)
            {
                dripstones.Add(new Dripstone(dripstoneTexture, random.Next(100, 389)));
                spawnTimer = 0;
            }

            // The part that checks whether it has gone off-screen
            for (int i = dripstones.Count - 1; i >= 0; i--)
            {
                dripstones[i].Update(dt);

                if (dripstones[i].IsOffScreen())
                {
                    dripstones.RemoveAt(i);
                }
            }
        }

        public int CountNewPoints(float batX)
        {
            int points = 0;

            for (int i = 0; i < dripstones.Count; i++)
            {
                if (dripstones[i].CheckScored(batX))
                {
                    points++;
                }
            }
            return points;
        }

        public bool Hits(Rectangle hitbox)
        {
            for (int i = 0; i < dripstones.Count; i++)
            {
                if (dripstones[i].Hits(hitbox))
                {
                    return true;
                }
            }
            return false;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            for (int i = 0; i < dripstones.Count; i++)
            {
                dripstones[i].Draw(spriteBatch);
            }
        }
    }
}
