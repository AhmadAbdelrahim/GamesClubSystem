using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GamesClub_PL
{
    public partial class ucSettings : UserControl
    {
        public ucSettings()
        {
            InitializeComponent();
            //LoadSettings();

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
