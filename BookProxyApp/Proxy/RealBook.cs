namespace BookProxyApp.Proxy
{
    public class RealBook : IBook
    {
        private const int PageSize = 700;

        private string title;
        private List<string> pages = new List<string>();

        public RealBook(string title, string text)
        {
            this.title = title;

            Thread.Sleep(600);

            SplitIntoPages(text);
        }

        private void SplitIntoPages(string text)
        {
            int pos = 0;
            while (pos < text.Length)
            {
                int len = Math.Min(PageSize, text.Length - pos);
                if (pos + len < text.Length)
                {
                    int cut = text.LastIndexOf(' ', pos + len, len);
                    if (cut > pos)
                        len = cut - pos;
                }
                pages.Add(text.Substring(pos, len).Trim());
                pos += len;
            }
            if (pages.Count == 0)
                pages.Add("(порожня книга)");
        }

        public string GetTitle()
        {
            return title;
        }

        public int GetPageCount()
        {
            return pages.Count;
        }

        public string GetPage(int number)
        {
            return pages[number - 1];
        }

        public List<int> Search(string phrase)
        {
            List<int> result = new List<int>();
            for (int i = 0; i < pages.Count; i++)
            {
                if (pages[i].IndexOf(phrase, StringComparison.OrdinalIgnoreCase) >= 0)
                    result.Add(i + 1);
            }
            return result;
        }
    }
}
