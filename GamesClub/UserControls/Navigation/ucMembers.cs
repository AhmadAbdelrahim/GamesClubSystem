using System.Data;
using System.Runtime.Versioning;
using GamesClub_DataAL.Repositories;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Interfaces.InterfaceNavigation;
using GamesClubShared.Utilities;
using GamesClub_BeL.Entities;
namespace GamesClub
{
    [SupportedOSPlatform("windows")]        // لألغاء التحذيرات بأن هذه الفئة تعمل على Windows فقط.
    //[ToolboxItem(true)]
    //[DesignerCategory("UserControl")]
    public sealed partial class ucMembers : UserControl, INavigationAware
    {
        private readonly PLAYERS_BL _playerBL;

        public event Action<string> OnMemberSelected;

        // ══════════════════════════════════════
        // Fields
        // ══════════════════════════════════════
        private static DataTable _dtAll = new();   // كاش البيانات الكاملة      

        public INavigationHost Navigation { get; set; }  // واجهة التنقل

        // ══════════════════════════════════════
        // Constructor
        // ══════════════════════════════════════
        public ucMembers()
        {
            // ✅ هذا السطر قبل InitializeComponent تماماً
            SetDoubleBuffered();
            InitializeComponent();

            IPlayerRepository playerRepo = new PLAYERS_DA();
            _playerBL = new PLAYERS_BL(playerRepo);

            // ✅ تجميد الـ Layout أثناء الإعداد الأولي
            SuspendLayout();
            try
            {
                InitializeDataGridView();
                ApplyThemeToControls();
            }
            finally
            {
                ResumeLayout(false);
                PerformLayout();
            }

            LoadMembers();
        }

        // ✅ تفعيل DoubleBuffered بالقوة — يعمل على كل إصدارات .NET
        private void SetDoubleBuffered()
        {
            typeof(Control)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance)
                ?.SetValue(this, true);
        }

        // ✅ منع WM_ERASEBKGND = لا وميض للخلفية
        protected override CreateParams CreateParams
        {            
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        // ✅ رسم الخلفية مرة واحدة فقط
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var brush = new SolidBrush(BackColor);
            e.Graphics.FillRectangle(brush, e.ClipRectangle);
        }

        // ✅ تحسين DataGridView
        private void InitializeDataGridView()
        {
            typeof(DataGridView)
                .GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.NonPublic |
                    System.Reflection.BindingFlags.Instance)
                ?.SetValue(dgvMembers, true);

            dgvMembers.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMembers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.None; // أسرع من Fill
            dgvMembers.RowHeadersWidthSizeMode =
                DataGridViewRowHeadersWidthSizeMode.DisableResizing;
        }

        // ✅ تطبيق الثيم مرة واحدة بعد الإنشاء
        private void ApplyThemeToControls()
        {
            BackColor = ThemeColors.Background;
            dgvMembers.BackgroundColor = ThemeColors.Background;
            dgvMembers.DefaultCellStyle.BackColor = ThemeColors.Surface;
        }

        // ══════════════════════════════════════
        // Load Data
        // ══════════════════════════════════════
        private void LoadMembers()
        {
            _dtAll = _playerBL.GetAllPlayers();
            dgvMembers.DataSource = _dtAll;

            lblFooter.Text = $"إجمالي الأعضاء: {_dtAll.Rows.Count}";

            //StyleColumns();
            //UpdateStats();
            //ApplyFilter();
        }        

        private void txtbSearch_TextChanged(object sender, EventArgs e)
        {
            string q = txtbSearch.Text.Trim().ToLower();
            if (dgvMembers.DataSource is DataTable dt)
            {
                dt.DefaultView.RowFilter = string.IsNullOrEmpty(q) ? "" : $"PlayerName LIKE '%{q}%'";
            }
        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            using var dlg = new frmAddMember();
            if (dlg.ShowDialog() == DialogResult.OK)
                LoadMembers();
        }


        // ══════════════════════════════════════
        // Filter
        // ══════════════════════════════════════
        private void TxtSearch_TextChanged(object s, EventArgs e) => ApplyFilter();
        private void Filter_Changed(object s, EventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            if (_dtAll is null) return;

            var filters = new List<string>();

            // بحث بالنص
            string q = txtbSearch.Text.Trim();
            if (!string.IsNullOrEmpty(q))
                filters.Add($"(PlayerName LIKE '%{q}%' OR PhoneNumber LIKE '%{q}%')");

            // فلتر الحالة
            string status = cmbStatusFilter.SelectedItem?.ToString() ?? "";
            filters.Add(status switch
            {
                "نشط" => "IsActive = 1 AND IsRegular = 0",
                "غير نشط" => "IsActive = 0",
                "دائم" => "IsRegular = 1",
                _ => ""
            });

            // فلتر اللعبة
            string game = cmbGameFilter.SelectedItem?.ToString() ?? "";
            if (game != "جميع الألعاب")
                filters.Add($"PreferredGameType = '{game}'");

            // تطبيق الفلتر
            _dtAll.DefaultView.RowFilter = string
                .Join(" AND ", filters.Where(f => !string.IsNullOrEmpty(f)));

            lblFooter.Text = $"يُعرض  {_dtAll.DefaultView.Count}  من  {_dtAll.Rows.Count}  عضو";
        }

        // ══════════════════════════════════════
        // Stats
        // ══════════════════════════════════════
        private void UpdateStats()
        {
            int total = _dtAll.Rows.Count;
            int active = _dtAll.Select("IsActive = 1 AND IsRegular = 0").Length;
            int regular = _dtAll.Select("IsRegular = 1").Length;
            int inactive = _dtAll.Select("IsActive = 0").Length;

            lblTotalCount.Text = total.ToString();
            lblActiveCount.Text = active.ToString();
            lblRegularCount.Text = regular.ToString();
            lblInactiveCount.Text = inactive.ToString();
        }

        // ══════════════════════════════════════
        // Helpers — Style
        // ══════════════════════════════════════
        private static void StyleGrid(DataGridView dgv)
        {
            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(13, 17, 23),
                ForeColor = Color.FromArgb(230, 237, 243),
                SelectionBackColor = Color.FromArgb(12, 45, 107),
                SelectionForeColor = Color.FromArgb(88, 166, 255),
                Padding = new Padding(4, 0, 4, 0),
                Font = new Font("Segoe UI", 10),
            };
            dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(22, 27, 34),
                ForeColor = Color.FromArgb(230, 237, 243),
                SelectionBackColor = Color.FromArgb(12, 45, 107),
                SelectionForeColor = Color.FromArgb(88, 166, 255),
            };
            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(22, 27, 34),
                ForeColor = Color.FromArgb(139, 148, 158),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Padding = new Padding(4, 0, 4, 0),
            };
            dgv.EnableHeadersVisualStyles = false;
        }

        private void StyleColumns()
        {
            if (dgvMembers.Columns.Count == 0) return;

            // أعمدة مخفية
            foreach (string col in new[] { "PlayerId", "IsRegular", "DiscountPercentage",
                                           "PreferredGameTypeId", "PreferredTableId",
                                           "UpdatedAt", "Notes" })
            {
                if (dgvMembers.Columns.Contains(col))
                    dgvMembers.Columns[col].Visible = false;
            }

            // أعمدة مرئية — عناوين عربية وعروض مناسبة
            var colDefs = new Dictionary<string, (string header, int width, bool fill)>
            {
                ["PlayerName"] = ("اسم اللاعب", 180, false),
                ["PhoneNumber"] = ("الهاتف", 120, false),
                ["Email"] = ("البريد", 180, true),
                ["TotalSessions"] = ("الجلسات", 70, false),
                ["TotalSpent"] = ("الإنفاق", 90, false),
                ["PreferredGameType"] = ("اللعبة المفضلة", 120, false),
                ["IsActive"] = ("الحالة", 80, false),
                ["CreatedAt"] = ("تاريخ التسجيل", 130, false),
                ["LastSessionDate"] = ("آخر جلسة", 110, false),
                ["Status"] = ("الحالة", 80, false),
            };

            foreach (var (col, (header, width, fill)) in colDefs)
            {
                if (!dgvMembers.Columns.Contains(col)) continue;
                dgvMembers.Columns[col].HeaderText = header;
                if (fill)
                    dgvMembers.Columns[col].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                else
                {
                    dgvMembers.Columns[col].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    dgvMembers.Columns[col].Width = width;
                }
            }

            // لون عمود الإنفاق
            if (dgvMembers.Columns.Contains("TotalSpent"))
                dgvMembers.Columns["TotalSpent"].DefaultCellStyle.ForeColor =
                    Color.FromArgb(63, 185, 80);
        }

        // بطاقة إحصائية
        private static Label MakeStatCard(FlowLayoutPanel parent, string title, Color valueColor)
        {
            var card = new Panel
            {
                Width = 148,
                Height = 68,
                Margin = new Padding(0, 0, 10, 0),
                BackColor = Color.FromArgb(22, 27, 34),
                Padding = new Padding(12)
            };

            var lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(139, 148, 158),
                Dock = DockStyle.Top,
                Height = 18,
                TextAlign = ContentAlignment.MiddleRight
            };

            var val = new Label
            {
                Text = "—",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = valueColor,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };

            card.Controls.Add(val);
            card.Controls.Add(lbl);
            parent.Controls.Add(card);

            return val; // نرجع الـ Label عشان نحدّث القيمة
        }

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }






        /*
        private void SetupDataGridView()
        {
            // ✅ 1. DoubleBuffered للـ DataGridView نفسه
            SetGridDoubleBuffered(dgvMembers);

            // ✅ 2. تجميد Layout الـ Grid أثناء الإعداد
            dgvMembers.SuspendLayout();
            try
            {
                // ✅ 3. تعطيل AutoSize للـ Columns والـ Rows — الأسرع
                dgvMembers.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.None;
                dgvMembers.AutoSizeRowsMode =
                    DataGridViewAutoSizeRowsMode.None;
                dgvMembers.ColumnHeadersHeightSizeMode =
                    DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
                dgvMembers.RowHeadersWidthSizeMode =
                    DataGridViewRowHeadersWidthSizeMode.DisableResizing;

                // ✅ 4. عرض الأعمدة يدوياً — أسرع من Fill
                dgvMembers.Columns["colName"].Width = 180;
                dgvMembers.Columns["colRole"].Width = 100;
                dgvMembers.Columns["colStatus"].Width = 80;
                dgvMembers.Columns["colJoined"].Width = 130;
                dgvMembers.Columns["colActions"].Width = 100;

                // ✅ 5. إعدادات الألوان مرة واحدة
                dgvMembers.BackgroundColor = ThemeColors.Background;
                dgvMembers.DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = ThemeColors.Surface,
                    ForeColor = ThemeColors.TextPrimary,
                    SelectionBackColor = ThemeColors.NavActive,
                    SelectionForeColor = ThemeColors.TextPrimary,
                    Font = ThemeColors.FontDefault,
                    Padding = new Padding(4, 0, 4, 0)
                };
                dgvMembers.AlternatingRowsDefaultCellStyle.BackColor =
                    ColorTranslator.FromHtml("#0f1419");

                dgvMembers.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = ThemeColors.Background,
                    ForeColor = ThemeColors.PrimaryText,
                    Font = ThemeColors.FontBold,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                };

                // ✅ 6. تعطيل الرسائل غير الضرورية
                dgvMembers.RowHeadersVisible = false;
                dgvMembers.AllowUserToAddRows = false;
                dgvMembers.AllowUserToDeleteRows = false;
                dgvMembers.EnableHeadersVisualStyles = false;
            }
            finally
            {
                dgvMembers.ResumeLayout(false);
            }
        }

        // ✅ تحميل البيانات بشكل صحيح
        protected override void OnScreenLoaded()
        {
            //// تجميد الـ Grid أثناء تحميل البيانات
            //dgvMembers.DataSource = null; // مسح أي Binding قديم

            //var data = GetMembers();

            //// ✅ استخدام BeginUpdate/EndUpdate للأداء
            //if (dgvMembers.DataSource is BindingSource bs)
            //    bs.SuspendBinding();

            //dgvMembers.DataSource = new BindingList<MemberInfo>(data);

            //if (dgvMembers.DataSource is BindingSource bs2)
            //    bs2.ResumeBinding();
        }

        */



    }
}
