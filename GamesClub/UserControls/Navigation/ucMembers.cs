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
  
    public sealed partial class ucMembers : UserControl, INavigationAware
    {
        private readonly PLAYERS_BL _playerBL;
        private readonly IPlayerRepository _playerRepository;
        private readonly GAMETYPES_BL _gameTypesBL;

        public event Action<string> OnMemberSelected;

        // ══════════════════════════════════════
        // Fields
        // ══════════════════════════════════════
        private DataTable _dtAll = new();   // كاش البيانات الكاملة      

        public INavigationHost Navigation { get; set; }  // واجهة التنقل

        // ══════════════════════════════════════
        // Constructor
        // ══════════════════════════════════════
        public ucMembers()
        {
            // ✅ هذا السطر قبل InitializeComponent تماماً
            SetDoubleBuffered();
            InitializeComponent();

            _playerRepository = new PLAYERS_DA();
            _playerBL = new PLAYERS_BL(_playerRepository);

            IGameTypeRepository gameTypeRepository = new GAMETYPES_DA();
            _gameTypesBL = new GAMETYPES_BL(gameTypeRepository);

            InitializeFilters();

            txtbSearch.TextChanged += Filter_Changed;
            cmbStatusFilter.SelectedIndexChanged += Filter_Changed;
            cmbGameFilter.SelectedIndexChanged += Filter_Changed;

            dgvMembers.CellPainting += _paintActionsHeader;
            dgvMembers.CellClick += _memberActionClick;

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

            dgvMembers.AutoGenerateColumns = false;
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembers.RowHeadersVisible = false;
        }

        // ✅ تطبيق الثيم مرة واحدة بعد الإنشاء
        private void ApplyThemeToControls()
        {
            BackColor = ThemeColors.Background;
            dgvMembers.BackgroundColor = ThemeColors.Background;
            dgvMembers.DefaultCellStyle.BackColor = ThemeColors.Surface;
        }

        private void InitializeFilters()
        {
            if (cmbStatusFilter.Items.Count > 0)
                cmbStatusFilter.SelectedIndex = 0;

            var gameTypes = _gameTypesBL.GetActiveGameTypes();

            var firstRow = gameTypes.NewRow();
            firstRow["Id"] = DBNull.Value;
            firstRow["Name"] = "جميع الألعاب";
            gameTypes.Rows.InsertAt(firstRow, 0);

            cmbGameFilter.Sorted = false;
            cmbGameFilter.DisplayMember = "Name";
            cmbGameFilter.ValueMember = "Id";
            cmbGameFilter.DataSource = gameTypes;
            cmbGameFilter.SelectedIndex = 0;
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
            UpdateStats();
            ApplyFilter();
        }      

        // ══════════════════════════════════════
        // Filter
        // ══════════════════════════════════════              
        private void Filter_Changed(object sender, EventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            if (_dtAll is null) return;

            var filters = new List<string>();

            string q = EscapeRowFilterValue(txtbSearch.Text.Trim());
            if (!string.IsNullOrEmpty(q))
                filters.Add($"(PlayerName LIKE '%{q}%' OR PhoneNumber LIKE '%{q}%')");

            string status = cmbStatusFilter.SelectedItem?.ToString() ?? "";
            string statusFilter = status switch
            {
                "نشط" => "IsActive = 1 AND IsRegular = 0",
                "غير نشط" => "IsActive = 0",
                "دائم" => "IsRegular = 1",
                _ => ""
            };

            if (!string.IsNullOrEmpty(statusFilter))
                filters.Add(statusFilter);

            if (cmbGameFilter.SelectedValue is int gameTypeId)
                filters.Add($"PreferredGameTypeId = {gameTypeId}");

            _dtAll.DefaultView.RowFilter = string.Join(" AND ", filters);

            lblFooter.Text = $"يُعرض {_dtAll.DefaultView.Count} من {_dtAll.Rows.Count} عضو";
        }

        private static string EscapeRowFilterValue(string value)
        {
            return value
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");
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

        private void StyleColumns()
        {
            if (dgvMembers.Columns.Count == 0) return;

            // أعمدة مخفية
            foreach (string col in new[] { "PlayerId", "IsRegular", "DiscountPercentage",
                               "PreferredGameTypeId", "PreferredTableId",
                               "UpdatedAt", "Notes", "IsActive" })
            {
                if (dgvMembers.Columns.Contains(col))
                    dgvMembers.Columns[col].Visible = false;
            }

            // أعمدة مرئية — عناوين عربية وعروض مناسبة
            var colDefs = new Dictionary<string, (string header, int width, bool fill)>
            {
                ["PlayerName"] = ("اسم اللاعب", 100, false),
                ["PhoneNumber"] = ("الهاتف", 80, false),
                ["Email"] = ("البريد", 100, true),
                ["TotalSessions"] = ("الجلسات", 50, false),
                ["TotalSpent"] = ("الإنفاق", 50, false),
                ["PreferredGameType"] = ("اللعبة المفضلة", 90, false),
                ["ProfileImage"] = ("الصورة", 60, false),
                ["CreatedAt"] = ("تاريخ التسجيل", 130, false),
                ["LastSessionDate"] = ("آخر جلسة", 110, false),
                ["Status"] = ("الحالة", 50, false),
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

        private void uiPanel1_Click(object sender, EventArgs e)
        {

        }

        private void btnAddMember_Click(object sender, EventArgs e)
        {
            var playerBL = new PLAYERS_BL(_playerRepository);

            using var dlg = new frmAddMember(playerBL, _gameTypesBL);

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                LoadMembers(); // تحديث الشبكة بعد الإضافة الناجحة
            }        
        }

        private void _paintActionsHeader(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex != -1) return;
            if (e.ColumnIndex < 0) return;

            string name = dgvMembers.Columns[e.ColumnIndex].Name;
            if (name != "colEdit" && name != "colDelete") return;

            e.Handled = true;
            if (name == "colEdit") return;

            Rectangle editRect = dgvMembers.GetCellDisplayRectangle(
                dgvMembers.Columns["colEdit"].Index, -1, true);
            Rectangle rect = Rectangle.Union(editRect, e.CellBounds);

            using var back = new SolidBrush(e.CellStyle.BackColor);
            e.Graphics.FillRectangle(back, rect);
            TextRenderer.DrawText(e.Graphics, "الإجـــراءات", e.CellStyle.Font, rect,
                e.CellStyle.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        private void _memberActionClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string name = dgvMembers.Columns[e.ColumnIndex].Name;
            if (name != "colEdit" && name != "colDelete") return;

            int playerId = Convert.ToInt32(
                dgvMembers.Rows[e.RowIndex].Cells["colIndex"].Value);
            string playerName = dgvMembers.Rows[e.RowIndex]
                .Cells["colMember"].Value?.ToString() ?? "";

            if (name == "colDelete")
            {
                var answer = MessageBox.Show(
                    $"حذف العضو {playerName} نهائيًا؟", "تأكيد الحذف",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes) return;

                if (_playerBL.DeletePlayer(playerId))
                    LoadMembers();
                else
                    MessageBox.Show("فشل حذف العضو.", "خطأ",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var player = _playerBL.Find(playerId);
            if (player == null) return;

            using var dlg = new frmAddMember(player, _gameTypesBL);
            if (dlg.ShowDialog() == DialogResult.OK)
                LoadMembers();
        }
    }
}
