namespace BookProxyApp.Proxy
{
    public interface IBook
    {
        string GetTitle();
        int GetPageCount();
        string GetPage(int number);
        List<int> Search(string phrase);
    }
}
