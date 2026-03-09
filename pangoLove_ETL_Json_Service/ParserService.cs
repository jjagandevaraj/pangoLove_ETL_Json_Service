using System.Text.RegularExpressions;

public class ArticleData
{
    public string Title { get; set; }
    public string JournalName { get; set; }
    public string Year { get; set; }
    public string Author { get; set; }
    public string Abstract { get; set; }
}

public class ParserService
{
    private readonly Regex _pattern = new Regex(
        @"^\d+\.\s*(?<Title>.+?)\s+(?<Year>\d{4})[^\n]*\n+" +
        @"(?<JournalName>.+?)\n+" +
        @"(?<Author>[A-Za-z\s\.]+)\(\d+\)\.\n+" +
        @"Author information:\n+" +
        @"(?:.|\n)*?\n\n" +
        @"(?<Abstract>(?:.|\n)*?)\n\nDOI:",
        RegexOptions.Multiline | RegexOptions.Compiled);

    public List<ArticleData> ParseMultiple(string input)
    {
        var matches = _pattern.Matches(input);
        var results = new List<ArticleData>();

        foreach (Match match in matches)
        {
            results.Add(new ArticleData
            {
                Title = match.Groups["Title"].Value.Trim(),
                JournalName = match.Groups["JournalName"].Value.Trim(),
                Year = match.Groups["Year"].Value.Trim(),
                Author = match.Groups["Author"].Value.Trim(),
                Abstract = match.Groups["Abstract"].Value.Trim()
            });
        }

        return results;
    }
    


}
