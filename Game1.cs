using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace FlappyBat
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;
        private Texture2D background;

        private Bat bat;
        private DripstoneManager dripstoneManager;
        private Sounds sounds;
        private UIManager ui;
        private string state = "menu";
        private KeyboardState oldKeys;
        private int score;
        private int winScore = 15;
        private float stateTimer;

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 480;
            graphics.PreferredBackBufferHeight = 800;
            Content.RootDirectory = "Content";
            Window.Title = "Flappy Bat";
        }

        // The part where images, fonts, and sounds are loaded initially
        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            background = Content.Load<Texture2D>("background");
            bat = new Bat(Content.Load<Texture2D>("bat"));
            dripstoneManager = new DripstoneManager(Content.Load<Texture2D>("dripstone"));
            sounds = new Sounds(Content);
            ui = new UIManager(Content.Load<SpriteFont>("Font"));
        }

        protected override void Update(GameTime gameTime)
        {
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;
            stateTimer += dt;

            KeyboardState keys = Keyboard.GetState();
            // The section where the space and esc keys function
            bool pressed = keys.IsKeyDown(Keys.Space) && oldKeys.IsKeyUp(Keys.Space);

            if (keys.IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            if (state == "menu")
            {
                bat.Animate(dt);

                if (pressed)
                {
                    StartGame();
                }
            }
            else if (state == "playing")
            {
                UpdatePlaying(dt, pressed);
            }
            else if (pressed && stateTimer > 0.6f)
            {
                StartGame();
            }

            bat.UpdateSpin(dt);

            oldKeys = keys;
            base.Update(gameTime);
        }
        // Runs the game: the part where everything is controlled—flapping wings, moving objects, awarding points, and handling wins and losses—in short, everything.
        private void UpdatePlaying(float dt, bool pressed)
        {

            if (pressed)
            {
                bat.Flap();
                sounds.PlayFlap();
            }

            bat.Update(dt);
            dripstoneManager.Update(dt);

            int newPoints = dripstoneManager.CountNewPoints(bat.GetX());
            score += newPoints;

            if (newPoints > 0)
            {
                bat.StartSpin();
            }

            Rectangle hitbox = bat.GetHitbox();
            // The part where it’s checked whether the bat collided with something or finished the task
            if (hitbox.Bottom >= 800 || dripstoneManager.Hits(hitbox))
            {
                EndGame("gameover");
            }
            else if (score >= winScore)
            {
                EndGame("won");
            }
        }

        private void StartGame()
        {
            score = 0;
            bat.Reset();
            bat.Flap();
            dripstoneManager.Reset();
            sounds.PlayMusic();
            state = "playing";
            stateTimer = 0;
        }

        private void EndGame(string endState)
        {
            sounds.StopMusic();

            if (endState == "won")
            {
                sounds.PlayWin();
            }
            else
            {
                sounds.PlayHit();
            }

            state = endState;
            stateTimer = 0;
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            spriteBatch.Begin(samplerState: SamplerState.PointClamp);

            spriteBatch.Draw(background, Vector2.Zero, Color.White);
            dripstoneManager.Draw(spriteBatch);
            bat.Draw(spriteBatch);

            if (state == "menu")
            {
                ui.DrawMenu(spriteBatch, winScore);
            }
            else if (state == "playing")
            {
                ui.DrawScore(spriteBatch, score, winScore);
            }
            else
            {
                ui.DrawEnd(spriteBatch, state == "won", score, stateTimer > 0.6f);
            }

            spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
