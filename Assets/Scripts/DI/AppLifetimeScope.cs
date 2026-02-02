using VContainer;
using VContainer.Unity;

public class AppLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<IResourceManager, ResourceManager>(Lifetime.Singleton);
        builder.Register<IUIManager, UIManager>(Lifetime.Singleton).As<IInitializable>();
        
        builder.RegisterComponentInHierarchy<AppInitializer>();
    }
}