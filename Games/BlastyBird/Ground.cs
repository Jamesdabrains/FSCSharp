using FSCSharp;
using Raylib_cs;
using System.Numerics;

namespace BlastyBird;

public class Ground : VisibleGameObject
{
    #region Constructors
    public Ground(Vector2 groundY)
    {
        GroundY = groundY;
        var texture = Raylib.LoadTexture("Resources/FlappyGround.png");
        GroundSprite = new Sprite(texture, 2f);
    }
    #endregion
    
    #region Overrides
    public override void Update(float delta)
    {
        //do nothing
    }
    public override void Draw(float delta)
    {
        GroundSprite.Draw(GroundY);
    }
    #endregion

    #region Properties
    public Vector2 GroundY { get; }
    public Sprite GroundSprite { get; }
    #endregion
}