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
            var tilesTexture = Raylib.LoadTexture("Resources/TheYellowBirdS.png");
            var frames = new List<Vector2>();
            for (var y = 12; y <= 12; y += 1) //arbitrary number if I put zero it fills up ram at unprecedented speeds WHYYYYY
            {
                for (var x = 16; x <= 152; x +=56)
                {
                    frames.Add(new Vector2(x, y));
                }
            }
            var size = new Vector2(34, 24);
            Body = new AnimatedTilesSprite(tilesTexture, frames.ToArray(), size, 0.1f, 0.5f);
            Body.StartAnimation(true);

        }
        #endregion

        #region Overrides
        public override void Draw(float delta)
        {
            Body.DrawAllTiles();
        }

        public override void Update(float delta)
        {
            
        }
        #endregion

        #region Properties
        public Vector2 Location{ get; set;}
        public AnimatedTilesSprite Body { get; set; }
        #endregion
    }
}
