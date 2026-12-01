using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MindAttic.Storage;
using NUnit.Framework;

namespace MindAttic.Storage.Tests;

/// <summary>
/// AddMedia on the supported local-disk path (M.MDIA-T4): a scoped LocalDiskMediaStore as IMediaStore,
/// with the caller's options applied or the MediaStoreOptions defaults. Azure registration is frozen and not covered.
/// </summary>
[TestFixture]
public class ServiceCollectionExtensionsTests
{
    static ServiceCollection NewServices()
    {
        var services = new ServiceCollection();
        var dbName = $"di-{Guid.NewGuid():N}";
        services.AddDbContext<TestMediaContext>(o => o.UseInMemoryDatabase(dbName));
        return services;
    }

    [Test]
    public void AddMedia_RegistersScopedLocalDiskStoreAsIMediaStore()
    {
        var services = NewServices();
        services.AddMedia<TestMediaContext>();

        var descriptor = services.Single(d => d.ServiceType == typeof(IMediaStore));
        Assert.That(descriptor.Lifetime, Is.EqualTo(ServiceLifetime.Scoped));
        Assert.That(descriptor.ImplementationType, Is.EqualTo(typeof(LocalDiskMediaStore<TestMediaContext>)));

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });
        using var scope = provider.CreateScope();
        Assert.That(scope.ServiceProvider.GetRequiredService<IMediaStore>(),
            Is.InstanceOf<LocalDiskMediaStore<TestMediaContext>>());
    }

    [Test]
    public void AddMedia_IsOneInstancePerScope()
    {
        var services = NewServices();
        services.AddMedia<TestMediaContext>();
        using var provider = services.BuildServiceProvider();

        using var first = provider.CreateScope();
        using var second = provider.CreateScope();
        var a = first.ServiceProvider.GetRequiredService<IMediaStore>();
        Assert.That(first.ServiceProvider.GetRequiredService<IMediaStore>(), Is.SameAs(a));
        Assert.That(second.ServiceProvider.GetRequiredService<IMediaStore>(), Is.Not.SameAs(a));
    }

    [Test]
    public void AddMedia_WithoutOptions_UsesMediaStoreOptionsDefaults()
    {
        var services = NewServices();
        services.AddMedia<TestMediaContext>();
        using var provider = services.BuildServiceProvider();

        var options = provider.GetRequiredService<IOptions<MediaStoreOptions>>().Value;
        var defaults = new MediaStoreOptions();
        Assert.Multiple(() =>
        {
            Assert.That(options.MediaRoot, Is.EqualTo(defaults.MediaRoot));
            Assert.That(options.InlineThresholdBytes, Is.EqualTo(defaults.InlineThresholdBytes));
            Assert.That(options.SignedUrlLifetime, Is.EqualTo(defaults.SignedUrlLifetime));
            Assert.That(options.CacheMaxAgeSeconds, Is.EqualTo(defaults.CacheMaxAgeSeconds));
            Assert.That(options.CopyBufferSize, Is.EqualTo(defaults.CopyBufferSize));
        });
    }

    [Test]
    public void AddMedia_AppliesConfigureOptions()
    {
        var root = Path.Combine(Path.GetTempPath(), "ma-media-di", Guid.NewGuid().ToString("N"));
        var services = NewServices();
        services.AddMedia<TestMediaContext>(o =>
        {
            o.MediaRoot = root;
            o.InlineThresholdBytes = 4096;
            o.CacheMaxAgeSeconds = 0;
        });
        using var provider = services.BuildServiceProvider();

        var options = provider.GetRequiredService<IOptions<MediaStoreOptions>>().Value;
        Assert.Multiple(() =>
        {
            Assert.That(options.MediaRoot, Is.EqualTo(root));
            Assert.That(options.InlineThresholdBytes, Is.EqualTo(4096));
            Assert.That(options.CacheMaxAgeSeconds, Is.EqualTo(0));
        });
    }
}
