using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// Writes the files of a .unitypackage (a gzip tar of GUID folders: "pathname", "asset", "asset.meta") into the project,
    /// synchronously. The Editor's own package import is deferred in batchmode, so a configuration that quits right after it
    /// would never see the files. Only paths under the given root are written; anything else in the archive is an error.
    /// </summary>
    public static class UnityPackageFiles
    {
        private const int Block = 512;

        /// <summary>Writes every asset of the package whose path starts with <paramref name="root"/>; returns how many files.</summary>
        public static int Extract(string packagePath, string root)
        {
            var entries = new Dictionary<string, Dictionary<string, byte[]>>();
            using (FileStream file = File.OpenRead(packagePath))
            using (var gzip = new GZipStream(file, CompressionMode.Decompress))
            {
                foreach ((string name, byte[] data) in ReadTar(gzip))
                {
                    string[] parts = name.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
                    if (parts.Length != 2 || parts[0] == "." || parts[0] == "..")
                    {
                        continue;
                    }

                    if (!entries.TryGetValue(parts[0], out Dictionary<string, byte[]> folder))
                    {
                        folder = new Dictionary<string, byte[]>();
                        entries.Add(parts[0], folder);
                    }

                    folder[parts[1]] = data;
                }
            }

            string fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            int written = 0;
            foreach (Dictionary<string, byte[]> folder in entries.Values)
            {
                if (!folder.TryGetValue("pathname", out byte[] pathBytes))
                {
                    continue;
                }

                string path = Encoding.UTF8.GetString(pathBytes).Split('\n')[0].Trim();
                string full = Path.GetFullPath(path);
                if (!full.StartsWith(fullRoot, StringComparison.Ordinal) && full + Path.DirectorySeparatorChar != fullRoot)
                {
                    throw new InvalidDataException("package path outside " + root + ": " + path);
                }

                if (folder.TryGetValue("asset", out byte[] asset))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(full));
                    File.WriteAllBytes(full, asset);
                    written++;
                }
                else
                {
                    Directory.CreateDirectory(full);
                }

                if (folder.TryGetValue("asset.meta", out byte[] meta))
                {
                    File.WriteAllBytes(full.TrimEnd(Path.DirectorySeparatorChar) + ".meta", meta);
                }
            }

            return written;
        }

        // A ustar reader: 512-byte headers, octal sizes, data padded to the block; GNU long names ("L") supported.
        private static IEnumerable<(string name, byte[] data)> ReadTar(Stream stream)
        {
            var header = new byte[Block];
            string longName = null;
            while (ReadFully(stream, header, Block))
            {
                if (IsZero(header))
                {
                    yield break;
                }

                string name = Text(header, 0, 100);
                string prefix = Text(header, 345, 155);
                string octal = Text(header, 124, 12).Trim();
                long size = octal.Length == 0 ? 0 : Convert.ToInt64(octal, 8);
                char type = (char)header[156];
                var data = new byte[size];
                if (!ReadFully(stream, data, (int)size))
                {
                    throw new InvalidDataException("truncated package");
                }

                Skip(stream, (Block - (int)(size % Block)) % Block);
                if (type == 'L')
                {
                    longName = Encoding.UTF8.GetString(data).TrimEnd('\0');
                    continue;
                }

                string full = longName ?? (prefix.Length > 0 ? prefix + "/" + name : name);
                longName = null;
                if (type == '0' || type == '\0')
                {
                    yield return (full.StartsWith("./", StringComparison.Ordinal) ? full.Substring(2) : full, data);
                }
            }
        }

        private static string Text(byte[] header, int offset, int length)
        {
            int end = offset;
            while (end < offset + length && header[end] != 0)
            {
                end++;
            }

            return Encoding.UTF8.GetString(header, offset, end - offset);
        }

        private static bool IsZero(byte[] block)
        {
            foreach (byte b in block)
            {
                if (b != 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool ReadFully(Stream stream, byte[] buffer, int count)
        {
            int read = 0;
            while (read < count)
            {
                int n = stream.Read(buffer, read, count - read);
                if (n == 0)
                {
                    return false;
                }

                read += n;
            }

            return true;
        }

        private static void Skip(Stream stream, int count)
        {
            if (count > 0 && !ReadFully(stream, new byte[count], count))
            {
                throw new InvalidDataException("truncated package");
            }
        }
    }
}
