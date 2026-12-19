using FSCSharp;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BlastyBird
{
    public class Bird : VisibleGameObject
    {
        #region Constructors
        public Bird(Vector2 location)
        {
            Location = location;
            var tilesTexture = Raylib.LoadTexture("Resources/The Yellow BirdS.png");
            var frames = new List<Vector2>();
             for (var x = 17; x <= 187; x +=56)
                {
                    frames.Add(new Vector2(x, 12));
                }
            var size = new Vector2(34, 24);
            Body = new AnimatedTilesSprite(tilesTexture, frames.ToArray(), size, 0.13f, 2.7f);
            Body.StartAnimation(true);

            var deadSprite = Raylib.LoadTexture("Resources/DeadBird.png");
            DeadBody = new Sprite(deadSprite, 2.7f);
        }
        #endregion

        #region Overrides
        public override void Draw(float delta)
        {
            //Body.DrawAllTiles();
            if (GameOverMode) DeadBody.Draw(Location);
            else Body.DrawAnimation(Location, delta);
        }

        public override void Update(float delta)
        {
           YVelocity += 10; //akin to the 9.8 m/s earth gravity is AND the original Flappy Bird
 
            
            Location = Location.Move(Go.Down, YVelocity * delta);
            if (Game.KeyboardManager.IsKeyPressed(KeyboardKey.Space))
            {
                YVelocity = -320;
                BlastyBirdGame.Current.PlaySound("Resources/sfx_wing.wav");
            }

            if (!GameOverMode) Location = Location.Move(Go.Down, YVelocity * delta);

            var bottomOfTheBirdY = Location.Y + Body.Size.Y / 2;
            if (!GameOverMode && bottomOfTheBirdY > (BlastyBirdGame.Current.Ground.GroundY.Y-50)) //50 to account for the sprite center yea
            {
                GameOverMode = true;
                BlastyBirdGame.Current.PlaySound("Resources/sfx_crash.wav");
                throw new GameOverException("You doth crashed into thine ground, thou feeble ways shalt not be reminisced upon!", 1f);
            }
        }
        #endregion

        #region Properties
        public Vector2 Location{ get; set;}
        public AnimatedTilesSprite Body { get; set; }
        public float YVelocity { get; set; }
        public bool GameOverMode { get; set; }
        public Sprite DeadBody { get; set; }
        #endregion
    }
}
