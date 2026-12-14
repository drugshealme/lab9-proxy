namespace BookProxyApp.Proxy
{
    public class BookProxy : IBook
    {
        private RealBook realBook;
        private string title;
        private string fileName;
        private string text;

        private Dictionary<int, string> pageCache = new Dictionary<int, string>();
        private Dictionary<string, List<int>> searchCache = new Dictionary<string, List<int>>();

        public List<string> Log = new List<string>();

        public BookProxy(string title, string fileName, string text)
        {
            this.title = title;
            this.fileName = fileName;
            this.text = text;
            AddLog("Створено BookProxy для «" + title + "» (книга ще НЕ завантажена)");
        }

        private RealBook GetRealBook()
        {
            if (realBook == null)
            {
                AddLog("Перше звернення - завантажуємо книгу...");
                string content = fileName != null ? File.ReadAllText(fileName) : text;
                realBook = new RealBook(title, content);
                AddLog("RealBook створено, сторінок: " + realBook.GetPageCount());
            }
            return realBook;
        }

        public string GetTitle()
        {
            return title;
        }

        public int GetPageCount()
        {
            return GetRealBook().GetPageCount();
        }

        public string GetPage(int number)
        {
            int count = GetPageCount();
            if (number < 1 || number > count)
            {
                AddLog("Відхилено: сторінки " + number + " не існує (є 1-" + count + ")");
                return null;
            }

            if (pageCache.ContainsKey(number))
            {
                AddLog("Сторінка " + number + " - взята з кешу");
                return pageCache[number];
            }

            string page = GetRealBook().GetPage(number);
            pageCache[number] = page;
            AddLog("Сторінка " + number + " - прочитана з книги і збережена в кеш");
            return page;
        }

        public List<int> Search(string phrase)
        {
            phrase = (phrase ?? "").Trim();
            if (phrase.Length < 2)
            {
                AddLog("Відхилено: для пошуку потрібно хоча б 2 символи");
                return new List<int>();
            }

            string key = phrase.ToLower();
            if (searchCache.ContainsKey(key))
            {
                AddLog("Пошук «" + phrase + "» - результат з кешу");
                return searchCache[key];
            }

            List<int> result = GetRealBook().Search(phrase);
            searchCache[key] = result;
            AddLog("Пошук «" + phrase + "» по книзі - знайдено сторінок: " + result.Count);
            return result;
        }

        private void AddLog(string message)
        {
            Log.Add(DateTime.Now.ToString("HH:mm:ss") + "  " + message);
        }
    }
}
