using System.Text.RegularExpressions;


namespace CLeanHtml
{
    internal class Selector
    {
        public string Id { get; set; }
        public string TagName { get; set; }
        public List<string> Classes { get; set; } = new();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }


        public override string ToString()
        {
            string classes = string.Join(".", Classes);
            return $"{TagName ?? ""}{(Id != null ? "#" + Id : "")}{(classes.Length > 0 ? "." + classes : "")}";
        }

        public static Selector Parse(string query)
        {
            var parts = query.Split(' ');

            Selector root = null;       
            Selector current = null;


            foreach(var part in parts)
            {
                Selector selector = new Selector();

                var tagMatch = Regex.Match(part, @"^[a-zA-Z][a-zA-Z0-9]*");
                if (tagMatch.Success && HtmlHelper.Instance.AllTags.Contains(tagMatch.Value))
                    selector.TagName = tagMatch.Value;

                var idMatch = Regex.Match(part, @"#([\w\-]+)");
                if (idMatch.Success)
                    selector.Id = idMatch.Groups[1].Value;

                var classMatches = Regex.Matches(part, @"\.([\w\-]+)");
                foreach (Match match in classMatches)
                    selector.Classes.Add(match.Groups[1].Value);

                if (root == null)
                {
                    root = selector;  
                }
                else
                {
                    current.Child = selector; 
                    selector.Parent = current;
                }

                current = selector; 
            }
            return root;
        }

    }
}
