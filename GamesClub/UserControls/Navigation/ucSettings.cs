using GamesClub.Services;
using GamesClubShared.Interfaces.InterfaceNavigation;

namespace GamesClub
{
    public partial class ucSettings : UserControl, INavigationAware
    {
        public INavigationHost Navigation { get; set; }

        public ucSettings()
        {
            // ✅ هذا السطر قبل InitializeComponent تماماً
            SetDoubleBuffered();
            InitializeComponent();
            UiHelpers.ComingSoon(btnSave, btnCancel, btnBackupNow, btnDeleteAll);

            //LoadSettings();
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

        public event Action<string> OnSettingsSaved;


        //private void LoadSettings()
        //{
        //    txtbClubName.Text = Properties.Settings.Default.ClubName;
        //    numHourlyRate.Value = (decimal)Properties.Settings.Default.DefaultHourlyRate;
        //    numWarningMin.Value = Properties.Settings.Default.WarningMinutes;
        //    txtbServerPort.Text = Properties.Settings.Default.ServerPort.ToString();
        //    chkbAutoBackup.Checked = Properties.Settings.Default.AutoBackup;
        //}

        //private void btnSave_Click(object sender, EventArgs e)
        //{
        //    Properties.Settings.Default.ClubName = txtbClubName.Text.Trim();
        //    Properties.Settings.Default.DefaultHourlyRate = (double)numHourlyRate.Value;
        //    Properties.Settings.Default.WarningMinutes = (int)numWarningMin.Value;
        //    Properties.Settings.Default.ServerPort = int.Parse(txtbServerPort.Text);
        //    Properties.Settings.Default.AutoBackup = chkbAutoBackup.Checked;
        //    Properties.Settings.Default.Save();

        //    MessageBox.Show("✅ تم حفظ الإعدادات", "حفظ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //}

        //private void btnBackupNow_Click(object sender, EventArgs e)
        //{
        //    // clsBackupManager.Backup();
        //    MessageBox.Show("✅ تم النسخ الاحتياطي", "Backup", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //}
    }
}
