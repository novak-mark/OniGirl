namespace OniGirl;
using System.Collections.Generic;
using System.ComponentModel;

public class SceneManager
{
    private Stack<IScene> sceneStack;

    
    

    public SceneManager()
    {
        sceneStack = new();
    }

    public void AddScene(IScene scene)
    {   
        scene.Load();
        sceneStack.Push(scene);
    }

    public IScene GetCurrentScene()
    {
        return sceneStack.Peek();
    }

    public void Remove()
    {
        sceneStack.Pop();
    }

    
}