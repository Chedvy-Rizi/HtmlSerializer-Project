
using CLeanHtml;
using System.Text.RegularExpressions;

static async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    html = Regex.Replace(html, @"\s+", " ");
    html = Regex.Replace(html, @"\s*(<[^>]+>)\s*", "$1").Trim();

    return html;
}

static List<string> SplitHtmlToTags(string html)
{
    var matches = Regex.Matches(html, @"(<[^>]+>)|([^<]+)");
    return matches.Cast<Match>()
        .Select(m => m.Value.Trim())
        .Where(s => !string.IsNullOrEmpty(s))
        .ToList();
}


static HtmlElement BuildTree(List<string> tokens)
{
    HtmlElement root = new HtmlElement { Name = "html_root", Children = new List<HtmlElement>() };
    HtmlElement current = root;

    var allTags = HtmlHelper.Instance.AllTags.ToHashSet();
    var selfClosingTags = HtmlHelper.Instance.SelfClosingTags.ToHashSet();


    foreach (var token in tokens)
    {
        if (token.StartsWith("<") && token.EndsWith(">"))
        {
            string cleanTag = token.Trim('<', '>').Trim();

            if (cleanTag.StartsWith("/"))
            {
                string tagName = cleanTag.Trim('/').ToLower();

                if (current.Parent != null && current.Name.ToLower() == tagName)
                {
                    current = current.Parent;
                }
                if (tagName == "html")
                    break;

                continue;
            }

            var parts = cleanTag.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
            string firstWord = parts[0].ToLower();
            string rest = parts.Length > 1 ? parts[1] : string.Empty;

            if (allTags.Contains(firstWord))
            {
                HtmlElement element = new HtmlElement
                {
                    Name = firstWord,
                    Parent = current
                };

                var attrPattern = @"(\w+)=['""]([^'""]*)['""]";
                foreach (Match match in Regex.Matches(rest, attrPattern))
                {
                    string attrName = match.Groups[1].Value.ToLower();
                    string attrValue = match.Groups[2].Value;

                    element.Attributes.Add($"{attrName}=\"{attrValue}\"");

                    if (attrName == "id") element.Id = attrValue;
                    if (attrName == "class") element.Classes.AddRange(attrValue.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                }

                current.Children.Add(element);

                bool isSelfClosing = rest.EndsWith("/") || selfClosingTags.Contains(firstWord);

                if (!isSelfClosing)
                {
                    current = element;
                }

            }
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(token))
            {
                if (current.InnerHtml == null)
                    current.InnerHtml = token.Trim();
                else
                    current.InnerHtml += " " + token.Trim();
            }
        }
    }
    return root.Children.FirstOrDefault(c => c.Name.ToLower() == "html") ?? root;
}

//Console.WriteLine("Enter URL");
//string url = Console.ReadLine();
//string html = await Load(url);
string html = await Load("https://forum.netfree.link:20907/");
List<string> tags = SplitHtmlToTags(html);


HtmlElement root = BuildTree(tags);

Console.WriteLine("Enter CSS selector:");
string query = Console.ReadLine();
//var foundElements = root.FindElementsBySelectorFromQuery(query);
var foundElements = root.FindElementsBySelectorFromQuery(query);

if (foundElements != null && foundElements.Any())
{
    Console.WriteLine("Found elements:");
    foreach (var el in foundElements)
    {
        Console.WriteLine($"Tag: {el.Name}, Id: {el.Id}, Classes: {string.Join(",", el.Classes)} content: {el.InnerHtml}");
    }
}
else
    Console.WriteLine("No elements found.");


