namespace CLeanHtml
{
    internal class HtmlElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<string> Attributes { get; set; } = new();
        public List<string> Classes { get; set; } = new();
        public string InnerHtml { get; set; }
        public HtmlElement Parent { get; set; }
        public List<HtmlElement> Children { get; set; } = new();


        public IEnumerable<HtmlElement> Descendants()
        {
            Queue<HtmlElement> queue = new Queue<HtmlElement>();
            queue.Enqueue(this);

            while (queue.Count > 0)
            {
                HtmlElement current = queue.Dequeue();
                yield return current;

                foreach (var child in current.Children)
                {
                    queue.Enqueue(child);
                }
            }
        }

        public IEnumerable<HtmlElement> Ancestors()
        {
            HtmlElement current = this.Parent;
            while (current != null)
            {
                yield return current;
                current = current.Parent;
            }
        }

    }
    internal static class HtmlElementExtensions
    {
        public static IEnumerable<HtmlElement> FindElementsBySelectorFromQuery(this HtmlElement element, string query)
        {
            Selector rootSelector = Selector.Parse(query);
            HashSet<HtmlElement> results = new HashSet<HtmlElement>();

            FindRecursive(element.Descendants().ToList(), rootSelector, results);

            return results;
        }

        private static void FindRecursive(List<HtmlElement> elements, Selector selector, HashSet<HtmlElement> results)
        {
            if (selector == null) return;

            var matches = elements.Where(e => MatchesSelector(e, selector)).ToList();

            if (selector.Child == null)
            {
                foreach (var match in matches)
                {
                    results.Add(match);
                }
                return;
            }
           
           
                foreach (var match in matches)
                {
                    FindRecursive(match.Descendants().ToList(), selector.Child, results);
                }
            
        }

        private static bool MatchesSelector(HtmlElement element, Selector selector)
        {
            bool tagMatch = string.IsNullOrEmpty(selector.TagName) || element.Name == selector.TagName;
            bool idMatch = string.IsNullOrEmpty(selector.Id) || element.Id == selector.Id;
            bool classesMatch = selector.Classes == null || selector.Classes.All(c => element.Classes.Contains(c));

            bool isMatch = tagMatch && idMatch && classesMatch;

            return isMatch;
        }
    }

}