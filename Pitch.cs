using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameOfLife
{
    class Pitch : DrawableGameComponent
{
        const int PITCH_WIDTH = 800;
        const int PITCH_HEIGHT = 800;

        const int UPDATE_INTERVAL = 33;

        bool[,,] cells;
        Rectangle[,] rects;

        SpriteBatch spriteBatch;
        Texture2D livingCellTexture;
        Input Input;

        public Pitch(Game game, SpriteBatch spriteBatch, Input input) : base(game)
        {
            cells = new bool [2, PITCH_WIDTH + 2, PITCH_HEIGHT + 2];
            rects = new Rectangle[PITCH_WIDTH, PITCH_HEIGHT];

            this.spriteBatch = spriteBatch;
            this.Input = input;
        }

        protected override void LoadContent()
        {
            livingCellTexture = new Texture2D(GraphicsDevice, 1, 1);
            Color[] colors = new Color[1];
            colors[0] = Color.White;

            livingCellTexture.SetData(0, new Rectangle(0, 0, 1, 1), colors, 0, 1);

            base.LoadContent();
        }

        int millisecondsSinceLastUpdate = 0;
        int currentIndex = 0, futureIndex = 1;

        int oldWidth, oldHeight;

        public override void Update(GameTime gameTime)
        {
            if (Input.SpaceTrigger)
            {
                createRandomCells(20);
            }

            if (Input.ResetTrigger)
            {
                resetCells();
            }

            if (Input.Figure1Trigger)
            {
                figure1();
            }


            #region Spiellogik
            millisecondsSinceLastUpdate += gameTime.ElapsedGameTime.Milliseconds;

            if (millisecondsSinceLastUpdate >= UPDATE_INTERVAL)
            {
                millisecondsSinceLastUpdate = 0;

                for (int y = 1; y < PITCH_HEIGHT + 1; y++) 
                {
                    for (int x = 1; x < PITCH_WIDTH + 1; x++)
                    {
                        int neighboursCount = 0;
                        
                        //linke Zelle
                        if (cells[currentIndex, x-1,y])
                        {
                            neighboursCount++;
                        }
                        //rechte Zelle
                        if (cells[currentIndex,x + 1,y])
                        {
                            neighboursCount++;
                        }
                        //obere Zelle
                        if (cells[currentIndex, x, y -1 ])
                        {
                            neighboursCount++;
                        }
                        //untere Zelle
                        if (cells[currentIndex, x, y + 1])
                        {
                            neighboursCount++;
                        }
                        //links Oben
                        if (cells[currentIndex, x -1 , y - 1])
                        {
                            neighboursCount++;
                        }
                        //links Unten
                        if (cells[currentIndex, x - 1, y + 1])
                        {
                            neighboursCount++;
                        }
                        //rechts Unten
                        if (cells[currentIndex, x + 1, y + 1])
                        {
                            neighboursCount++;
                        }
                        //rechts Oben
                        if (cells[currentIndex, x + 1, y - 1])
                        {
                            neighboursCount++;
                        }

                        if (neighboursCount == 3)
                        {
                            cells[futureIndex, x, y] = true;
                        }
                        else if (neighboursCount < 2)
                        {
                            cells[futureIndex, x, y] = false;
                        }
                        else if (neighboursCount > 3)
                        {
                            cells[futureIndex, x, y] = false;
                        }
                        else if (neighboursCount == 2 && cells[currentIndex, x, y])
                        {
                            cells[futureIndex, x, y] = true;
                        }
                    }
                }

                if (currentIndex == 0)
                {
                    currentIndex = 1;
                    futureIndex = 0;
                }
                else
                {
                    currentIndex = 0;
                    futureIndex = 1;
                }
            }
            #endregion

            #region Rechtecksberechnung

            int width = GraphicsDevice.Viewport.Width;
            int height = GraphicsDevice.Viewport.Height;

            if (oldWidth != width || oldHeight != height)
            {

                int cellWidth = width / PITCH_WIDTH;
                int cellHeight = height / PITCH_HEIGHT;

                int cellSize = Math.Min(cellWidth, cellHeight);

                int offsetX = (width - (cellSize * PITCH_WIDTH)) / 2;
                int offsetY = (height - (cellSize * PITCH_HEIGHT)) / 2;

                for (int y = 0; y < PITCH_HEIGHT; y++)
                {
                    for (int x = 0; x < PITCH_WIDTH; x++)
                    {
                        rects[x, y] = new Rectangle(offsetX + x * cellSize, offsetY + y * cellSize, cellSize, cellSize);
                    }

                }

                oldHeight = height;
                oldWidth = width;

            }
            #endregion
            base.Update(gameTime);
        }

        private void figure1()
        {
            for (int y = 1; y < PITCH_HEIGHT + 1; y++)
            {
                for (int x = 1; x < PITCH_WIDTH + 1; x++)
                {
                    if (x == y || PITCH_WIDTH - x == y)
                    {
                        cells[currentIndex, x, y] = true;
                    }
                }
            }
        }

        private void resetCells()
        {

            for (int y = 1; y < PITCH_HEIGHT + 1; y++)
            {
                for (int x = 1; x < PITCH_WIDTH + 1; x++)
                {
                    cells[currentIndex, x, y] = false;
                }
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            for (int y = 1; y < PITCH_HEIGHT + 1; y++)
            {
                for(int x = 1; x < PITCH_WIDTH + 1; x++) 
                {
                    if (cells[currentIndex, y, x])
                    {
                        spriteBatch.Draw(livingCellTexture, rects[x - 1, y - 1], Color.White);
                    }
                }
            }

            spriteBatch.End();
            base.Draw(gameTime);
        }

        private void createRandomCells(int probability)
        {
            Random r = new Random();

            for (int x = 1; x < PITCH_WIDTH + 1; x++)
            {
                for (int y = 1; y < PITCH_HEIGHT + 1; y++)
                {
                    if (r.Next(0, probability) == 0)
                    {
                        cells[currentIndex, x, y] = true;
                    }
                    else
                        cells[currentIndex, x, y] = false;
                }
            }

        }
    }
}
