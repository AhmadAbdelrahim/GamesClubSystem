using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Configuration;

namespace GamesClubShared
{
    public partial class frmRentDialog : Form
    {
        // ══════════════════════════════════════
        // #region Properties (للقراءة فقط من الخارج)
        // ══════════════════════════════════════
        public string PlayerName { get; private set; } = string.Empty;
        public decimal HourlyRate { get; private set; }

        // ══════════════════════════════════════
        // #region Constructor
        // ══════════════════════════════════════
        public frmRentDialog(string currentPlayer, decimal currentRate)
        {
            InitializeComponent();

            // جيب آخر سعر محفوظ من Settings
            decimal savedRate = ReadLastRate();

            txtbPlayerName.Text = currentPlayer;
            numHourlyRate.Value = savedRate > 0 ? savedRate : currentRate;

            // حدد كل النص عند الفتح — يوفر وقت المستخدم
            txtbPlayerName.SelectAll();
        }

        // ══════════════════════════════════════
        // #region Events
        // ══════════════════════════════════════        
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // Validation واضح مع تركيز على الحقل الفارغ
            if (string.IsNullOrWhiteSpace(txtbPlayerName.Text))
            {
                MessageBox.Show("من فضلك ادخل اسم اللاعب", "حقل مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtbPlayerName.Focus();
                return;
            }

            // احفظ السعر للمرة القادمة
            SaveLastRate(numHourlyRate.Value);

            //Properties.Settings.Default.LastHourlyRate = numHourlyRate.Value;
            //Properties.Settings.Default.Save();

            PlayerName = txtbPlayerName.Text.Trim();
            HourlyRate = numHourlyRate.Value;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // منع الإغلاق بـ X بدون قصد أثناء جلسة نشطة
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK && DialogResult != DialogResult.Cancel)
            {
                DialogResult = DialogResult.Cancel;
            }
            base.OnFormClosing(e);
        }

        // ════════════════════════════════════════
        // دالة قراءة آمنة بدون Properties.Settings
        // ════════════════════════════════════════
        private static decimal ReadLastRate()
        {
            try
            {
                string? val = ConfigurationManager.AppSettings["LastHourlyRate"];

                return decimal.TryParse(val, out decimal rate) ? rate : 100M; // ← افتراضي لو مش موجود
            }
            catch
            {
                return 100M; // ← افتراضي عند أي خطأ
            }
        }

        // ════════════════════════════════════════
        // دالة حفظ آمنة بدون Properties.Settings
        // ════════════════════════════════════════
        private static void SaveLastRate(decimal rate)
        {
            try
            {
                var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

                config.AppSettings.Settings.Remove("LastHourlyRate");
                config.AppSettings.Settings.Add("LastHourlyRate", rate.ToString());
                config.Save();

                ConfigurationManager.RefreshSection("appSettings");
            }
            catch
            {
                // فشل الحفظ — لا بأس، القيمة الافتراضية تكفي
            }
        }
    }
}