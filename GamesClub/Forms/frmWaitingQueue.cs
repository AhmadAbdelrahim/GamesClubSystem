using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GamesClub_BeL.Entities;
using GamesClub_DataAL.Repositories;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Utilities;

namespace GamesClub
{
    //MessageBox بعد كل إضافة = مزعج — استبدله بـ Label يختفي بعد 3 ثوانٍ

    public partial class frmWaitingQueue : Form
    {
        private readonly WaitingQueue_BL _waitingQueueBL;
        private readonly Reports_BL _reportsBL;

        public frmWaitingQueue()
        {
            InitializeComponent();

            IReportRepository reportsRepo = new Reports_DA();
            _reportsBL = new Reports_BL(reportsRepo);

            IWaitingQueueRepository waitingQueueRepo = new WaitingQueue_DA();          
            _waitingQueueBL = new WaitingQueue_BL(waitingQueueRepo, _reportsBL);

            _waitingQueueBL.InitWaitingQueueDatabase();
            Utilities.SetupGrid(dgvQueue);
            LoadQueue();
        }
    
        private void LoadQueue()
        {
            dgvQueue.DataSource = _waitingQueueBL.GetWaitingQueue();
            lblCount.Text = $"Waiting: {dgvQueue.Rows.Count} player(s)";

            // تنبيه لو قائمة الانتظار طويلة
            if (dgvQueue.Rows.Count >= 5)
            {
                lblCount.ForeColor = Color.OrangeRed;
                System.Media.SystemSounds.Exclamation.Play();
            }
            else
            {
                lblCount.ForeColor = Color.DarkGreen;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtbPlayerName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter player name.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtbPlayerName.Focus();
                return;
            }

            string pref = cmbTablePref.SelectedItem?.ToString() ?? "Any";
            _waitingQueueBL.AddToQueue(name, pref);
            txtbPlayerName.Clear();
            txtbPlayerName.Focus();  // جاهز للإدخال التالي
            LoadQueue();


            //MessageBox.Show($"{name} added to queue.", "Added", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // بدون MessageBox — StatusBar أو Label أسرع وأقل إزعاجاً
            lblStatus.Text = $"✅ {name} added to queue.";
            lblStatus.ForeColor = Color.DarkGreen;

            // امسح الرسالة بعد 3 ثوانٍ
            var timer = new System.Windows.Forms.Timer { Interval = 3000 };
            timer.Tick += (s, ev) =>
            {
                lblStatus.Text = string.Empty;
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();            
        }

        // إزالة من القائمة عند تخصيص ترابيزة
        private void btnServe_Click(object sender, EventArgs e)
        {
            if (dgvQueue.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a player first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvQueue.SelectedRows[0];
            int id = Convert.ToInt32(row.Cells["Id"].Value);
            string player = row.Cells["Player"].Value.ToString();

            if (_waitingQueueBL.RemoveFromQueue(id))
            {
                MessageBox.Show($"{player} — Table assigned!", "Served", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadQueue();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
             => LoadQueue();
        private void btnClose_Click(object sender, EventArgs e)
            => Close();        
    }
}