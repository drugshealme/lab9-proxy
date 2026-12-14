using BookProxyApp.Proxy;

namespace BookProxyApp
{
    public class MainForm : Form
    {
        Button btnDemo = new Button();
        Button btnOpen = new Button();
        Label lblTitle = new Label();
        RichTextBox rtbPage = new RichTextBox();
        Button btnPrev = new Button();
        Button btnNext = new Button();
        Label lblPageInfo = new Label();
        NumericUpDown numPage = new NumericUpDown();
        Button btnGo = new Button();
        TextBox txtSearch = new TextBox();
        Button btnSearch = new Button();
        ListBox lbResults = new ListBox();
        ListBox lbLog = new ListBox();

        IBook book;
        BookProxy proxy;
        int currentPage = 1;
        string lastSearch = "";
        List<int> lastResults = new List<int>();

        public MainForm()
        {
            Text = "Електронна книга (Proxy)";
            ClientSize = new Size(1000, 640);
            Font = new Font("Segoe UI", 10);
            StartPosition = FormStartPosition.CenterScreen;

            btnDemo.Text = "Демо-книга";
            btnDemo.SetBounds(20, 15, 130, 34);
            btnDemo.Click += (s, e) => OpenBook(new BookProxy(SampleBook.Title, null, SampleBook.Text));

            btnOpen.Text = "Відкрити .txt...";
            btnOpen.SetBounds(160, 15, 150, 34);
            btnOpen.Click += BtnOpen_Click;

            lblTitle.SetBounds(325, 22, 650, 28);
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.Text = "Книгу не відкрито";

            rtbPage.SetBounds(20, 60, 600, 480);
            rtbPage.ReadOnly = true;
            rtbPage.BackColor = Color.FromArgb(253, 250, 240);
            rtbPage.Font = new Font("Georgia", 12);

            btnPrev.Text = "◀";
            btnPrev.SetBounds(20, 552, 50, 34);
            btnPrev.Click += (s, e) => ShowPage(currentPage - 1);

            lblPageInfo.SetBounds(78, 559, 150, 28);
            lblPageInfo.TextAlign = ContentAlignment.TopCenter;

            btnNext.Text = "▶";
            btnNext.SetBounds(235, 552, 50, 34);
            btnNext.Click += (s, e) => ShowPage(currentPage + 1);

            numPage.SetBounds(400, 556, 80, 28);
            numPage.Minimum = -100;
            numPage.Maximum = 10000;
            numPage.Value = 1;

            btnGo.Text = "Перейти";
            btnGo.SetBounds(490, 552, 130, 34);
            btnGo.Click += (s, e) => ShowPage((int)numPage.Value);

            Label l1 = new Label();
            l1.Text = "Пошук слова або фрази:";
            l1.AutoSize = true;
            l1.Location = new Point(640, 60);

            txtSearch.SetBounds(640, 85, 240, 28);
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnSearch_Click(null, null); };

            btnSearch.Text = "Знайти";
            btnSearch.SetBounds(890, 83, 90, 32);
            btnSearch.Click += BtnSearch_Click;

            lbResults.SetBounds(640, 122, 340, 150);
            lbResults.SelectedIndexChanged += LbResults_SelectedIndexChanged;

            Label l2 = new Label();
            l2.Text = "Журнал роботи Proxy:";
            l2.AutoSize = true;
            l2.Location = new Point(640, 285);

            lbLog.SetBounds(640, 310, 340, 310);
            lbLog.HorizontalScrollbar = true;
            lbLog.Font = new Font("Segoe UI", 9);

            Controls.AddRange(new Control[] { btnDemo, btnOpen, lblTitle, rtbPage, btnPrev, lblPageInfo, btnNext,
                numPage, btnGo, l1, txtSearch, btnSearch, lbResults, l2, lbLog });

            SetBookControls(false);
        }

        void SetBookControls(bool enabled)
        {
            btnPrev.Enabled = enabled;
            btnNext.Enabled = enabled;
            btnGo.Enabled = enabled;
            btnSearch.Enabled = enabled;
        }

        void BtnOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Текстові файли|*.txt";
            if (dlg.ShowDialog() == DialogResult.OK)
                OpenBook(new BookProxy(Path.GetFileNameWithoutExtension(dlg.FileName), dlg.FileName, null));
        }

        void OpenBook(BookProxy p)
        {
            proxy = p;
            book = p;
            lbResults.Items.Clear();
            lastSearch = "";
            lastResults.Clear();

            lblTitle.Text = book.GetTitle();
            UpdateLog();

            Cursor = Cursors.WaitCursor;
            ShowPage(1);
            Cursor = Cursors.Default;
            SetBookControls(true);
        }

        void ShowPage(int number)
        {
            if (book == null)
                return;

            string page = book.GetPage(number);
            if (page != null)
            {
                currentPage = number;
                rtbPage.Text = page;
                Highlight(lastSearch);
                lblPageInfo.Text = "Сторінка " + currentPage + " з " + book.GetPageCount();
                numPage.Value = currentPage;
            }
            UpdateLog();
        }

        void BtnSearch_Click(object sender, EventArgs e)
        {
            if (book == null)
                return;

            lbResults.Items.Clear();
            lastResults = book.Search(txtSearch.Text);

            if (lastResults.Count > 0)
            {
                lastSearch = txtSearch.Text.Trim();
                foreach (int p in lastResults)
                    lbResults.Items.Add("Сторінка " + p);
            }
            else
            {
                lastSearch = "";
                lbResults.Items.Add("Нічого не знайдено");
            }

            Highlight(lastSearch);
            UpdateLog();
        }

        void LbResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = lbResults.SelectedIndex;
            if (i >= 0 && i < lastResults.Count)
                ShowPage(lastResults[i]);
        }

        void Highlight(string phrase)
        {
            rtbPage.SelectAll();
            rtbPage.SelectionBackColor = rtbPage.BackColor;

            if (phrase != "")
            {
                int start = 0;
                while (true)
                {
                    int index = rtbPage.Text.IndexOf(phrase, start, StringComparison.OrdinalIgnoreCase);
                    if (index < 0)
                        break;
                    rtbPage.Select(index, phrase.Length);
                    rtbPage.SelectionBackColor = Color.Yellow;
                    start = index + phrase.Length;
                }
            }
            rtbPage.Select(0, 0);
        }

        void UpdateLog()
        {
            lbLog.Items.Clear();
            foreach (string line in proxy.Log)
                lbLog.Items.Add(line);
            if (lbLog.Items.Count > 0)
                lbLog.TopIndex = lbLog.Items.Count - 1;
        }
    }
}
