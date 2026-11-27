using System.IO.Compression;
using System.Xml.Linq;
using Build.Core;

namespace Build.Release;

internal sealed class ReleasePackages
{
    public PackageInfo[] Validate(string directory, string version)
    {
        var packages = PackageLayout.GetArtifacts(directory, version);
        var count = Directory.EnumerateFiles(directory, "*.nupkg").Count();
        if (count != packages.Length)
        {
            throw new InvalidOperationException($"Expected exactly {packages.Length} release packages, found {count}.");
        }

        foreach (var package in packages)
        {
            using var archive = ZipFile.OpenRead(package.Path);
            var entries = archive.Entries.Where(entry => entry.FullName.EndsWith(".nuspec", StringComparison.OrdinalIgnoreCase)).ToArray();
            if (entries.Length != 1)
            {
                throw new InvalidOperationException($"Expected one nuspec in {package.Path}.");
            }

            using var stream = entries[0].Open();
            var document = XDocument.Load(stream);
            var root = document.Root!;
            var ns = root.Name.Namespace;
            var metadata = root.Name.LocalName == "package" ? root.Element(ns + "metadata") : null;
            if ((string?)metadata?.Element(ns + "id") != package.Id || (string?)metadata?.Element(ns + "version") != version)
            {
                throw new InvalidOperationException($"Unexpected package identity in {package.Path}.");
            }
        }

        return packages;
    }
}
