// The viewer's name, version, description, and copyright, read from the file details the csproj
// sets, and where its repo lives. Whatever shows them reads them here, so each is written once.

using System.Reflection;

namespace AdvancedViewer
{
    internal static class ToolDetails
    {
        // The repo on GitHub, as owner/name. Its addresses build on this, so moving or renaming
        // the repo changes one line.
        public const string Repo = "EntityMike/mr1av";
        public const string RepoPageUrl = "https://github.com/" + Repo;

        // The viewer's own assembly, not the entry assembly, which is the test project when the
        // tests run.
        private static readonly Assembly ViewerAssembly = typeof(ToolDetails).Assembly;

        public static readonly string Name = Required(ViewerAssembly.GetCustomAttribute<AssemblyProductAttribute>()?.Product, "Product");

        // The assembly version, with all four parts, for comparing with a release's tag.
        public static readonly Version Version = Required(ViewerAssembly.GetName().Version, "Version");

        // So a player asking for help can say which version they're on. Three parts, since the
        // fourth is always 0.
        public static readonly string NameAndVersion = Name + " " + Version.ToString(3);

        public static readonly string Description = Required(ViewerAssembly.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description, "Description");

        public static readonly string Copyright = Required(ViewerAssembly.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright, "Copyright");

        // The attributes are nullable, but the csproj always sets them, so a missing one is a
        // build mistake. Throwing says so at startup, rather than showing a blank.
        private static T Required<T>(T? value, string csprojProperty) where T : class
        {
            return value ?? throw new InvalidOperationException($"The csproj doesn't set {csprojProperty}.");
        }
    }
}
