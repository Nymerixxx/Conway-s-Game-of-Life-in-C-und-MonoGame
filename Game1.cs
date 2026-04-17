using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
/*
    REGELN:
    1. Eine tote Zelle mit drei lebenden Nachbarn wird in der Folgegeneration neu geboren

    2. Lebende Zellen mit weniger als zwei lebenden Nachbarn sterben in der Folgegeneration an Einsamkeit

    3. Lebende Zellen mit mehr als drei  lebenden Nachbarn sterben in der Folgegeneration an Überbevölkerung

    4. Eine lebende Zelle mit zwei oder drei lebenden Nachbarn bleiben in der Folgegeneration am Leben
 */

namespace GameOfLife
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Input input;
        Pitch pitch;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            this._graphics.PreferredBackBufferWidth = 1800;
            this._graphics.PreferredBackBufferHeight = 900;
        }

        protected override void Initialize()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            input = new Input(this);
            pitch = new Pitch(this, _spriteBatch, input);

            input.UpdateOrder = 1;
            pitch.UpdateOrder = 2;

            this.Components.Add(input);
            this.Components.Add(pitch);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
