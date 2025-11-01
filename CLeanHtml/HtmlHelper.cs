using System.Text.Json;


namespace CLeanHtml
{
    internal class HtmlHelper
    {
        private readonly static HtmlHelper _instance = new HtmlHelper();
        public static HtmlHelper Instance => _instance;

        public string[] AllTags { get; private set; }
        public string[] SelfClosingTags { get; private set; }


        private HtmlHelper()
        {

            string allHtmlTags = File.ReadAllText("JSON Files/HtmlTags.json");
            string allHtmlVoidTags = File.ReadAllText("JSON Files/HtmlVoidTags.json");

            AllTags = JsonSerializer.Deserialize<string[]>(allHtmlTags);
            SelfClosingTags = JsonSerializer.Deserialize<string[]>(allHtmlVoidTags);
        }
    }
}
