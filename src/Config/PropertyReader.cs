using System.Reflection;

namespace MyAutomationFramework.Config
{
    public static class PropertyReader
    {
        public static Dictionary<string, string> LoadEmbedded(string fileName)
        {
            var dict = new Dictionary<string, string>();
            var assembly = Assembly.GetExecutingAssembly();

            // full resource name looks like: MyAutomationFramework.Resources.AppConfig.properties
            var resourceName = assembly.GetManifestResourceNames()
                .First(x => x.EndsWith(fileName, StringComparison.OrdinalIgnoreCase));

            using var stream = assembly.GetManifestResourceStream(resourceName);
            using var reader = new StreamReader(stream);

            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Contains("="))
                {
                    var parts = line.Split('=');
                    dict[parts[0].Trim()] = parts[1].Trim();
                }
            }

            return dict;
        }
    }
}
