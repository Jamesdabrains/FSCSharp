using FSCSharp;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BlastyBird
{
    public class BlastyBirdGame : Game<BlastyBirdGame>
    {
        public Ground Ground { get; }
        
        public BlastyBirdGame() : base("BlastyBird", 1150, 750, Color.SkyBlue)
        {
            var location = new Vector2(WindowWidth * 0.1f, WindowHeight / 2f);
            var bird = new Bird(location);
            GameObjects.Add(bird);

            var groundY = new Vector2(WindowWidth / 2f, WindowHeight * 0.95f);
            Ground = new Ground(groundY);
            GameObjects.Add(Ground);
        }
    }
}
