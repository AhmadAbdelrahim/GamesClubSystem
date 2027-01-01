using System;
using System.Drawing;
using System.Windows.Forms;
using GamesClub_BeL.Entities;
using GamesClub.UserControls.Cards;
using GamesClubShared.Utilities;

namespace GamesClub
{
    public partial class frmAddMember : Form
    {
        private readonly PLAYERS_BL _playerBL;
        private readonly GAMETYPES_BL _gameTypesBL;
        private ucAddMember _addMemberControl;

        // ══════════════════════════════════════
        // Constructor - Best Practice
        // ══════════════════════════════════════
        public frmAddMember(PLAYERS_BL playerBL, GAMETYPES_BL gameTypesBL)
        {
            // 1. تعيين الاعتماديات أولاً
            _playerBL = playerBL ?? throw new ArgumentNullException(nameof(playerBL));
            _gameTypesBL = gameTypesBL ?? throw new ArgumentNullException(nameof(gameTypesBL));

            // 2. تهيئة النافذة (لن تجد أي ucAddMember هنا لأننا حذفناه من المصمم)
            InitializeComponent();

            // 3. تجميد التخطيط أثناء بناء اليوزر كنترول (لتحسين الأداء ومنع الوميض)
            this.SuspendLayout();
            try
            {
                AddMemberControl();
                SetupFormProperties();
            }
            finally
            {
                this.ResumeLayout(false);
                this.PerformLayout();
            }
        }

        private void SetupFormProperties()
        {
            this.Text = _playerBL.Mode == GamesClubShared.Enums.enMode.Update? "تعديل بيانات العضو" : "بيانات العضو الجديد";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(392, 825);
            this.BackColor = ThemeColors.Background; // تأكد من وجود ThemeColors
        }

        private void AddMemberControl()
        {
            // ✅ إنشاء اليوزر كنترول مع حقن الاعتماديات بشكل صحيح
            _addMemberControl = new ucAddMember(_playerBL, _gameTypesBL);

            // إعدادات التصميم
            _addMemberControl.Dock = DockStyle.Fill;
            _addMemberControl.Padding = new Padding(10);
            _addMemberControl.RightToLeft = RightToLeft.Yes;
            _addMemberControl.BackColor = ThemeColors.Background;

            // إضافة الكنترول إلى النافذة
            this.Controls.Add(_addMemberControl);
        }
    }
}