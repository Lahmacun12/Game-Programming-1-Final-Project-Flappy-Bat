using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace FlappyBat
{
    class Sounds
    {
        private SoundEffect flap;
        private SoundEffectInstance hit;
        private SoundEffectInstance win;
        private SoundEffectInstance music;

        public Sounds(ContentManager content)
        {
            flap = content.Load<SoundEffect>("flap");
            hit = content.Load<SoundEffect>("hit").CreateInstance();
            win = content.Load<SoundEffect>("win").CreateInstance();
            music = content.Load<SoundEffect>("music").CreateInstance();
            music.IsLooped = true;
            music.Volume = 0.4f;
        }

        public void PlayFlap()
        {
            flap.Play();
        }

        public void PlayHit()
        {
            hit.Play();
        }

        public void PlayWin()
        {
            win.Play();
        }

        // The part where it mutes all sounds here—except for the music—when we restart the game
        public void PlayMusic()
        {
            hit.Stop();
            win.Stop();
            music.Play();
        }

        public void StopMusic()
        {
            music.Stop();
        }
    }
}
