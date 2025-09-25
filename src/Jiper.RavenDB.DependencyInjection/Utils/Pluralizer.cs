namespace Jiper.RavenDB.DependencyInjection.Utils;

public static class Pluralizer
{
    public static string Pluralize(this string word)
    {
        if (word.EndsWith("y"))
        {
            return word.Remove(word.Length - 1) + "ies";
        }

        return word + "s";
    }
}