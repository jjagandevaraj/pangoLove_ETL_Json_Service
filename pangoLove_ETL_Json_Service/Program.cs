using System.Text.RegularExpressions;

class Program
{
    public static int CountArticles(string input) // Made static
    {
        var pattern = new Regex(@"^\d+\.\s", RegexOptions.Multiline);
        return pattern.Matches(input).Count;
    }
    static async Task Main()
    {
        var blobService = new BlobService();
        var parser = new ParserService();
        var serializer = new SerializerService();



        Console.WriteLine("Downloading file from Azure Blob Storage...");
        var text = await blobService.DownloadTextFileAsync();

        Console.WriteLine("Parsing file...");
        var parsedData = parser.ParseMultiple(text);

        Console.WriteLine("Serializing to JSON...");
        var json = serializer.ToJson(parsedData);

        Console.WriteLine("Output:");
        Console.WriteLine(json);

        int count = CountArticles(text);
        Console.WriteLine($"Articles found: {count}");

    }
}
