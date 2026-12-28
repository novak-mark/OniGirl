using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace OniGirl;

public abstract class Component
{
    public abstract void Update(GameTime gameTime);

    public abstract void Draw(SpriteBatch spriteBatch);
}