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

        }
        #endregion

        #region Overrides
        public override void Draw(float delta)
        {
            //Body.DrawAllTiles();
            Body.DrawAnimation(Location, delta);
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
        }
        #endregion

        #region Properties
        public Vector2 Location{ get; set;}
        public AnimatedTilesSprite Body { get; set; }
        public float YVelocity { get; set; }
        #endregion
    }
}
