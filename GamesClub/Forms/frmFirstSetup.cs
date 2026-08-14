using GamesClub_BeL.Entities;
using GamesClub_DataAL;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Validators;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GamesClub_DataAL.Repositories;

namespace GamesClub
{
    public partial class frmFirstSetup : Form
    {
        private readonly USERS_BL _usersBL;

        // نحتاج اسم النادي في الفورمات الأخرى
        public static string ClubName { get; private set; } = "Pool Club";

        public frmFirstSetup()
        {
            InitializeComponent();

            // إنشاء الـ BL مع حقن الـ Repository المناسب (مكان التجميع)
            IUsersRepository repo = new USERS_DA(); // هذا هو المكان الوحيد المسموح به في UI (Composition Root)
            _usersBL = new USERS_BL(repo);

            SetupForm();
        }

        private void SetupForm()
        {
            txtbUsername.Text = "admin"; // اقتراح افتراضي
            txtbClubName.Text = "Pool Club";

            // تحديد كل النص عند الفوكس
            txtbUsername.Enter += (s, e) => txtbUsername.SelectAll();
            txtbPassword.Enter += (s, e) => txtbPassword.SelectAll();
            txtbConfirm.Enter += (s, e) => txtbConfirm.SelectAll();
        }


        private void ShowError(string message, Control focusControl)
        {
            MessageBox.Show(message, "التحقق", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            focusControl.Focus();
            if (focusControl is TextBox tb) tb.SelectAll();
        }

        // منع إغلاق النافذة بـ X — إجباري عند أول تشغيل
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DialogResult != DialogResult.OK)
            {
                var confirm = MessageBox.Show(
                                            "يجب إنشاء حساب مسؤول لاستخدام التطبيق.\n" +
                                            "هل تريد الخروج من التطبيق؟",
                                            "الإعداد مطلوب",
                                            MessageBoxButtons.YesNo,
                                            MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                    Application.Exit();
                else
                    e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            // ══════════════════════════════
            // Validation
            // ══════════════════════════════
            string username = txtbUsername.Text.Trim();
            string password = txtbPassword.Text;
            string confirm = txtbConfirm.Text;
            string clubName = txtbClubName.Text.Trim();

            if (string.IsNullOrWhiteSpace(username))
            {
                ShowError("الرجاء إدخال اسم المستخدم.", txtbUsername);
                return;
            }

            if (username.Length < 3)
            {
                ShowError("يجب أن يكون اسم المستخدم 3 أحرف على الأقل.", txtbUsername);
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("الرجاء إدخال كلمة المرور.", txtbPassword);
                return;
            }

            if (password.Length < 6)
            {
                ShowError("يجب أن تتكون كلمة المرور من 6 أحرف على الأقل.", txtbPassword);
                return;
            }

            if (password != confirm)
            {
                ShowError("كلمات المرور غير متطابقة.", txtbConfirm);
                return;
            }

            if (string.IsNullOrWhiteSpace(clubName))
            {
                ShowError("الرجاء إدخال اسم النادي.", txtbClubName);
                return;
            }

            // ══════════════════════════════
            // إنشاء الـ Admin
            // ══════════════════════════════
            // تعبئة بيانات المستخدم في الـ BL
            _usersBL.Username = username;
            _usersBL.Password = password;
            _usersBL.FullName = "Administrator";
            _usersBL.Role = "Admin";
            _usersBL.IsActive = true;

            if (! _usersBL.Save())
            {
                ShowError("فشل في إنشاء الحساب. حاول ثانية.", txtbUsername);
                return;
            }

            // احفظ اسم النادي في الـ Settings
            //Properties.Settings.Default.ClubName = clubName;
            //Properties.Settings.Default.Save();
            ClubName = clubName;

            MessageBox.Show(
                            $"تم إنشاء حساب المشرف ✅\n\n" +
                            $"اسم المستخدم : {username}\n\n" +
                            $"يرجى تسجيل الدخول بحسابك الجديد.",
                            "إنشاء الحساب",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}