namespace OniGirl;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;



public interface IScene
{
    void LoadContent(ContentManager content, GraphicsDevice gd);
    void Update(GameTime gt);
    void Draw(SpriteBatch b);
}