using Jiper.RavenDB.DependencyInjection.Utils;

namespace Jiper.RavenDB.DependencyInjection;

public static class CollectionNameStrategy
{
    public static string PluralizeFromType(this Type type)
    {
        return type.Name.Pluralize();
    }
}