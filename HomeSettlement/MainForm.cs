using System.Data;
using System.Globalization;
using System.Net.Http.Json;


namespace HomeSettlement
{
    public partial class MainForm : Form
    {
        private readonly HttpClient _httpClient;
        private readonly int _userId;
        private string _selectedMonth;
        private string _selectedYear;
        public MainForm(int userId)
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7010/");
            _userId = userId;

            backgroundColorPnl.Visible = false;
            groupUsersFl.Visible = false;
            newColumnFl.Visible = false;

            addMonthReportBtn.Enabled = true;
            copyColumnsCheckBox.Enabled = true;
        }

        public class GetUserPropsResponse
        {
            public string Username { get; set; }
            public string Gen { get; set; }
            public string BackgroundColor { get; set; }
        }
        public class UserMonthReportColumn
        {
            public int Column_ID { get; set; }
            public string NAME { get; set; }
            public int GroupColumn { get; set; }
            public int CanEdit { get; set; }
            public int DisplayOrder { get; set; }
        }
        public class GetUserMonthReportColumnsResponse
        {
            public List<UserMonthReportColumn> UserMonthReportColumns { get; set; }
        }
        public class GetUserMonthReportsResponse
        {
            public Dictionary<string, string> Reports { get; set; }
        }
        public class GetUsersUsernameResponse
        {
            public List<string> Usernames { get; set; }
        }
        private async void MainForm_Load(object sender, EventArgs e)
        {
            _selectedMonth = DateTime.Now.Month.ToString();
            _selectedYear = DateTime.Now.Year.ToString();

            await GetUserProps();
            await GetUserMonthReports();

            await GetUserMonthReportColumns();

            await GetUserMonthReportBudget();
        }
        private async Task GetUserProps()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"api/User/getUserProps?userId={_userId}");

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var result = await response.Content.ReadFromJsonAsync<GetUserPropsResponse>();

                    if (result.Gen.Equals("Male"))
                    {
                        this.userPictureBox.BackgroundImage = Properties.Resources.man;
                    }
                    else if (result.Gen.Equals("Female"))
                    {
                        this.userPictureBox.BackgroundImage = Properties.Resources.woman;
                    }
                    this.usernameLbl.Text = result.Username;
                    this.BackColor = Color.FromName(result.BackgroundColor);

                    SetColorsPanel();
                }
                else
                {
                    //
                }
            }
            catch (Exception ex)
            {
                //log?
            }
        }
        private async Task GetUsersUsername()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync($"api/User/getUserUsernames?userId={_userId}");

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var result = await response.Content.ReadFromJsonAsync<GetUsersUsernameResponse>();

                    groupUsersFl.Controls.Clear();

                    var usersPanel = new Panel
                    {
                        AutoSize = true,
                        AutoSizeMode = AutoSizeMode.GrowAndShrink
                    };

                    int y = 0;

                    var groupNameTextBox = new TextBox
                    {
                        Width = 100,
                        Margin = new Padding(5),
                        PlaceholderText = "Nazwa grupy"
                    };

                    groupUsersFl.Controls.Add(groupNameTextBox);

                    foreach (var username in result.Usernames)
                    {
                        var cb = new CheckBox
                        {
                            Text = username,
                            AutoSize = true,
                            Location = new Point(5, y),
                            Margin = new Padding(5)
                        };

                        usersPanel.Controls.Add(cb);
                        y += cb.Height + 5;
                    }

                    var btn = new Button
                    {
                        Text = "Utwórz grupę",
                        Width = 100,
                        Height = 24,
                        BackColor = backgroundColorPnl.BackColor,
                        FlatStyle = FlatStyle.Popup,
                        Location = new Point(5, y + 5)
                    };

                    btn.Click += CreateGroup_Click;

                    usersPanel.Controls.Add(btn);

                    groupUsersFl.Height = Math.Min(usersPanel.PreferredSize.Height + btn.Height + 20, 400);

                    groupUsersFl.Width = btn.Width + 20;

                    groupUsersFl.Controls.Add(usersPanel);
                }
                else
                {
                    //
                }
            }
            catch (Exception ex)
            {
                //log?
            }
        }

        private async void CreateGroup_Click(object sender, EventArgs e)
        {
            var groupNameTextBox = groupUsersFl.Controls.OfType<TextBox>().FirstOrDefault();
            string _name = groupNameTextBox?.Text.Trim() ?? "";

            var usersPanel = groupUsersFl.Controls.OfType<Panel>().FirstOrDefault();

            List<string> selectedUsernames = new List<string>();

            if (usersPanel != null)
            {
                foreach (var cb in usersPanel.Controls.OfType<CheckBox>())
                {
                    if (cb.Checked)
                        selectedUsernames.Add(cb.Text);
                }
            }

            string usernamesStr = string.Join(",", selectedUsernames);

            if (selectedUsernames.Count == 0 || _name == "")
            {
                MessageBox.Show("Musisz zaznaczyć przynajmniej jedną osobę i wpisać nazwę.");
                return;
            }

            try
            {

                var payload = new
                {
                    Name = _name,
                    AdminUserId = _userId,
                    Usernames = usernamesStr
                };

                var response = await _httpClient.PostAsJsonAsync("api/user/createGroup", payload);

                await GetUserMonthReportColumns();

                this.groupUsersFl.Visible = false;
            }
            catch (Exception ex)
            {
                //todo error
            }
        }
        private async Task GetUserMonthReports()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<GetUserMonthReportsResponse>($"api/monthreport/getUserMonthReports?userId={_userId}");

                monthReportsTreeView.Nodes.Clear();

                TreeNode mainNode = new TreeNode("Raporty miesięczne");
                monthReportsTreeView.Nodes.Add(mainNode);

                var lastYearMonth = response.Reports
                    .Where(r => !string.IsNullOrEmpty(r.Value))
                    .SelectMany(r => r.Value.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                             .Select(m => new { Year = int.Parse(r.Key), Month = int.Parse(m) }))
                    .OrderByDescending(x => x.Year)
                    .ThenByDescending(x => x.Month)
                    .FirstOrDefault();

                _selectedMonth = lastYearMonth.Month.ToString();
                _selectedYear = lastYearMonth.Year.ToString();

                TreeNode lastMonthNode = null;

                foreach (var kvp in response.Reports.OrderByDescending(r => r.Key))
                {
                    string year = kvp.Key;
                    string monthsStr = kvp.Value;

                    TreeNode yearNode = new TreeNode(year)
                    {
                        NodeFont = new Font("Segoe UI Light", 8f, FontStyle.Regular)
                    };
                    mainNode.Nodes.Add(yearNode);

                    var months = (monthsStr ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(m => m.Trim());

                    foreach (var m in months)
                    {
                        int monthInt = int.Parse(m);
                        var mName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(monthInt);
                        mName = mName.Substring(0, 1).ToUpper() + mName.Substring(1).ToLower();

                        TreeNode monthNode = new TreeNode(mName)
                        {
                            ImageIndex = 1,
                            SelectedImageIndex = 2,
                            NodeFont = new Font("Segoe UI Light", 8f, FontStyle.Regular)
                        };
                        yearNode.Nodes.Add(monthNode);

                        if (lastYearMonth != null &&
                            year == lastYearMonth.Year.ToString() &&
                            monthInt == lastYearMonth.Month)
                        {
                            lastMonthNode = monthNode;
                        }
                    }
                }

                mainNode.NodeFont = new Font("Segoe UI Light", 8f, FontStyle.Regular);

                monthReportsTreeView.SelectedNode = lastMonthNode;
                lastMonthNode?.EnsureVisible();

                bool hasReports = response.Reports.Any(r => !string.IsNullOrEmpty(r.Value));
                addColumnBtn.Visible = hasReports;

                if (lastYearMonth != null)
                {
                    bool isCurrentMonth = lastYearMonth.Year == DateTime.Now.Year && lastYearMonth.Month == DateTime.Now.Month;
                    addMonthReportBtn.Enabled = !isCurrentMonth;
                    copyColumnsCheckBox.Enabled = !isCurrentMonth;
                }
                else
                {
                    addMonthReportBtn.Enabled = true;
                    copyColumnsCheckBox.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd pobierania raportów: {ex.Message}");
            }
        }
        private async Task GetUserMonthReportColumns()
        {
            var mName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Int32.Parse(_selectedMonth));
            mName = mName.Substring(0, 1).ToUpper() + mName.Substring(1).ToLower();
            selectedNodeLbl.Text = $"{mName} {_selectedYear}";
            try
            {
                var response = await _httpClient.GetFromJsonAsync<GetUserMonthReportColumnsResponse>($"api/monthreport/getUserMonthReportColumns?userId={_userId}&year={_selectedYear}&month={_selectedMonth}");


                columnsPnl.Controls.Clear();

                foreach (var col in response.UserMonthReportColumns)
                {
                    var lbl = new Label
                    {
                        Text = $"{col.NAME}\r\n{new string('_', 26)}",
                        AutoSize = false,
                        Width = 250,
                        Height = 555,
                        Margin = new Padding(5),
                        Font = new Font("Segoe UI Variable", 10f, FontStyle.Regular),
                        TextAlign = ContentAlignment.TopCenter,
                        BackColor = Color.FromArgb(245, 245, 245),
                        ForeColor = col.GroupColumn == 1 ? Color.FromArgb(0, 70, 160) : Color.Black,
                        Padding = new Padding(10, 10, 10, 0),
                        FlatStyle = FlatStyle.Popup,
                        BorderStyle = BorderStyle.Fixed3D
                    };

                    columnsPnl.Controls.Add(lbl);
                }

                columnsPnl.Refresh();

            }
            catch (Exception ex)
            {
                //log?
            }
        }
        private async Task GetUserMonthReportBudget()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<float>($"api/monthreport/getUserMonthReportBudget?userId={_userId}&year={_selectedYear}&month={_selectedMonth}");

                budgetTextBox.Text = response.ToString("0.00");

            }
            catch (Exception ex)
            {
                //log?
            }
        }
        private void backgroundColorBtn_Click(object sender, EventArgs e)
        {
            this.backgroundColorPnl.Visible = !this.backgroundColorPnl.Visible;
        }

        private async void SetColorsPanel()
        {
            List<Color> colors = new List<Color> {
            Color.AliceBlue,
            Color.AntiqueWhite,
            Color.Aqua,
            Color.Aquamarine,
            Color.Azure,
            Color.Beige,
            Color.Bisque,
            Color.Black,
            Color.BlanchedAlmond,
            Color.Blue,
            Color.BlueViolet,
            Color.Brown,
            Color.BurlyWood,
            Color.CadetBlue,
            Color.Chartreuse,
            Color.Chocolate,
            Color.Coral,
            Color.CornflowerBlue,
            Color.Cornsilk,
            Color.Crimson,
            Color.Cyan,
            Color.DarkBlue,
            Color.DarkCyan,
            Color.DarkGoldenrod,
            Color.DarkGray,
            Color.DarkGreen,
            Color.DarkKhaki,
            Color.DarkMagenta,
            Color.DarkOliveGreen,
            Color.DarkOrange,
            Color.DarkOrchid,
            Color.DarkRed,
            Color.DarkSalmon,
            Color.DarkSeaGreen,
            Color.DarkSlateBlue,
            Color.DarkSlateGray,
            Color.DarkTurquoise,
            Color.DarkViolet,
            Color.DeepPink,
            Color.DeepSkyBlue,
            Color.DimGray,
            Color.DodgerBlue,
            Color.Firebrick,
            Color.FloralWhite,
            Color.ForestGreen,
            Color.Fuchsia,
            Color.Gainsboro,
            Color.GhostWhite,
            Color.Gold,
            Color.Goldenrod,
            Color.Gray,
            Color.Green,
            Color.GreenYellow,
            Color.Honeydew,
            Color.HotPink,
            Color.IndianRed,
            Color.Indigo,
            Color.Ivory,
            Color.Khaki,
            Color.Lavender,
            Color.LavenderBlush,
            Color.LawnGreen,
            Color.LemonChiffon,
            Color.LightBlue,
            Color.LightCoral,
            Color.LightCyan,
            Color.LightGoldenrodYellow,
            Color.LightGray,
            Color.LightGreen,
            Color.LightPink,
            Color.LightSalmon,
            Color.LightSeaGreen,
            Color.LightSkyBlue,
            Color.LightSlateGray,
            Color.LightSteelBlue,
            Color.LightYellow,
            Color.Lime,
            Color.LimeGreen,
            Color.Linen,
            Color.Magenta,
            Color.Maroon,
            Color.MediumAquamarine,
            Color.MediumBlue,
            Color.MediumOrchid,
            Color.MediumPurple,
            Color.MediumSeaGreen,
            Color.MediumSlateBlue,
            Color.MediumSpringGreen,
            Color.MediumTurquoise,
            Color.MediumVioletRed,
            Color.MidnightBlue,
            Color.MintCream,
            Color.MistyRose,
            Color.Moccasin,
            Color.NavajoWhite,
            Color.Navy,
            Color.OldLace,
            Color.Olive,
            Color.OliveDrab,
            Color.Orange,
            Color.OrangeRed
        };

            foreach (var c in colors)
            {
                Color color = c;

                Panel colorSample = new Panel
                {
                    BackColor = color,
                    Width = 15,
                    Height = 15,
                    Margin = new Padding(2),
                    Cursor = Cursors.Hand,
                    BorderStyle = BorderStyle.FixedSingle
                };

                colorSample.Click += async (s, e) =>
                {
                    this.BackColor = color;
                    await UpdateBackgroundColor(color);
                    this.backgroundColorPnl.Visible = false;
                };

                backgroundColorPnl.Controls.Add(colorSample);
            }
        }

        private async Task UpdateBackgroundColor(Color color)
        {
            try
            {
                var data = new { UserId = _userId, BackGroundColor = color.Name };
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync($"api/User/updateUserWorkboardBackground", data);
            }
            catch (Exception ex)
            {
                //message box
            }
        }

        private void changeUserBtn_Click(object sender, EventArgs e)
        {
            backgroundColorPnl.Visible = false;

            Application.Restart();
            Environment.Exit(0);
        }

        private async void monthReportsTreeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var selectedNode = e.Node;

            if (selectedNode.Parent != null && selectedNode.Parent.Text != "Raporty miesięczne")
            {
                _selectedYear = selectedNode.Parent.Text;
                string monthName = selectedNode.Text;

                _selectedMonth = DateTime.ParseExact(monthName, "MMMM", CultureInfo.CurrentCulture).Month.ToString();

                await GetUserMonthReportColumns();
                await GetUserMonthReportBudget();
            }
        }

        private async void saveBudgetBtn_Click(object sender, EventArgs e)
        {
            try
            {
                decimal budget = decimal.Parse(budgetTextBox.Text);

                var payload = new
                {
                    userId = _userId,
                    year = _selectedYear,
                    month = _selectedMonth,
                    newBudget = budget
                };

                var response = await _httpClient.PostAsJsonAsync("api/monthreport/UpdateUserMonthReportBudget", payload);

                decimal updatedBudget = await response.Content.ReadFromJsonAsync<decimal>();
                if (updatedBudget != -1)
                {
                    budgetTextBox.Text = updatedBudget.ToString();
                }
            }
            catch (Exception ex)
            {
                //todo error
            }
        }

        private async void addGroupBtn_Click(object sender, EventArgs e)
        {
            if (groupUsersFl.Visible is false) await GetUsersUsername();
            groupUsersFl.Visible = !groupUsersFl.Visible;
        }

        private void addColumnBtn_Click(object sender, EventArgs e)
        {
            newColumnFl.Visible = !newColumnFl.Visible;
        }

        private async void newColumnBtn_Click(object sender, EventArgs e)
        {
            string _name = newColumnTextBox.Text;

            if (_name.Length == 0)
            {
                MessageBox.Show("Musisz wpisać nazwę.");
                return;
            }

            try
            {

                var payload = new
                {
                    UserId = _userId,
                    Name = _name,
                    Year = _selectedYear,
                    Month = _selectedMonth
                };

                var response = await _httpClient.PostAsJsonAsync("api/monthreport/createColumn", payload);

                await GetUserMonthReportColumns();

                this.newColumnFl.Visible = false;
            }
            catch (Exception ex)
            {
                //todo error
            }

        }

        private async void addMonthReportBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var _checkbox = copyColumnsCheckBox.Checked ? 1:0;
                var payload = new
                {
                    UserId = _userId,
                    CopyPrivateColumns = _checkbox
                };

                var response = await _httpClient.PostAsJsonAsync("api/monthreport/createReport", payload);

                if (response.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    await GetUserMonthReports();
                }
               
            }
            catch (Exception ex)
            {
                //todo error
            }
        }
    }
}
