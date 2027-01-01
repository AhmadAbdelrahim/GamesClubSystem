using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GamesClub_BeL.Entities;
using System.Drawing.Imaging;
using GamesClubShared.Validators;
using System.Collections.Generic;

namespace GamesClub.UserControls.Cards
{
    public partial class ucAddMember : UserControl
    {
        private readonly PLAYERS_BL _playerBL;
        private readonly GAMETYPES_BL _gameTypesBL;


        private byte[]? _profileImageBytes; // لتخزين الصورة المحولة إلى بايتات

        public ucAddMember(PLAYERS_BL playerBL, GAMETYPES_BL gameTypesBL)
        {
            InitializeComponent();

            uiLabel6.BringToFront();
            uiLabel7.BringToFront();
            uiLabel6.Click += picProfile_Click;
            uiLabel7.Click += picProfile_Click;

            dtpJoinDate.MaxDate = DateTime.Today;
            dtpJoinDate.Value = DateTime.Today;

            _playerBL = playerBL ?? throw new ArgumentNullException(nameof(playerBL));
            _gameTypesBL = gameTypesBL ?? throw new ArgumentNullException(nameof(gameTypesBL));

            // تهيئة الحقول الافتراضية وفق التصميم
            _initializeDefaults();
            _loadDataSources();
            _loadPlayerValues();
        }

        private void _initializeDefaults()
        {
            dtpJoinDate.MaxDate = DateTime.Today;
            dtpJoinDate.Value = DateTime.Today;
            schActive.Active = true;         // العضو نشط افتراضياً
        }

        private void _loadPlayerValues()
        {
            if (_playerBL.Mode != GamesClubShared.Enums.enMode.Update) return;

            uiLabel5.Text = "تعديل بيانات العضو";

            txtbPlayerName.Text = _playerBL.PlayerName;
            txtbPhone.Text = _playerBL.PhoneNumber ?? "";
            txtbEmail.Text = _playerBL.Email ?? "";
            dtpJoinDate.Value = _playerBL.CreatedAt;
            cmbMembershipType.SelectedItem = _playerBL.IsRegular ? "دائم" : "عادي";
            if (_playerBL.PreferredGameTypeId.HasValue)
                cmbGameType.SelectedValue = _playerBL.PreferredGameTypeId.Value;
            schActive.Active = _playerBL.IsActive;
            txtbNotes.Text = _playerBL.Notes ?? "";
            _profileImageBytes = _playerBL.ProfileImage;
        }

        private void picProfile_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "اختر صورة العضو"
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using var originalImage = Image.FromFile(ofd.FileName);
                using var squareImage = CropToSquare(originalImage);
                using var resizedImage = ResizeImage(squareImage, 512, 512);
                using var memoryStream = new MemoryStream();

                resizedImage.Save(memoryStream, ImageFormat.Png);
                _profileImageBytes = memoryStream.ToArray();

                var oldImage = picProfile.Image;
                picProfile.Image = new Bitmap(resizedImage);
                oldImage?.Dispose();
                uiLabel6.Visible = false;
                uiLabel7.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"فشل تحميل الصورة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static Bitmap CropToSquare(Image image)
        {
            int side = Math.Min(image.Width, image.Height);
            int x = (image.Width - side) / 2;
            int y = (image.Height - side) / 2;

            var squareImage = new Bitmap(side, side);

            using var graphics = Graphics.FromImage(squareImage);
            graphics.DrawImage(
                image,
                new Rectangle(0, 0, side, side),
                new Rectangle(x, y, side, side),
                GraphicsUnit.Pixel);

            return squareImage;
        }

        private static Bitmap ResizeImage(Image image, int maxWidth, int maxHeight)
        {
            double scale = Math.Min((double)maxWidth / image.Width, (double)maxHeight / image.Height);

            if (scale >= 1)
                return new Bitmap(image);

            int newWidth = Math.Max(1, (int)Math.Round(image.Width * scale));
            int newHeight = Math.Max(1, (int)Math.Round(image.Height * scale));

            var resizedImage = new Bitmap(newWidth, newHeight);

            using var graphics = Graphics.FromImage(resizedImage);
            graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            graphics.DrawImage(image, 0, 0, newWidth, newHeight);

            return resizedImage;
        }

        private void _loadDataSources()
        {
            // 1. تحميل أنواع العضوية      
            cmbMembershipType.DataSource = new[] { "عادي", "دائم" };
            cmbMembershipType.SelectedItem = "عادي";

            cmbGameType.Sorted = false;

            // 2. تحميل أنواع الألعاب من قاعدة البيانات
            var gameTypes = _gameTypesBL.GetActiveGameTypes();

            var firstRow = gameTypes.NewRow();
            firstRow["Id"] = DBNull.Value;
            firstRow["Name"] = "اختر لعبة";
            gameTypes.Rows.InsertAt(firstRow, 0);

            cmbGameType.DisplayMember = "Name";
            cmbGameType.ValueMember = "Id";
            cmbGameType.DataSource = gameTypes;
            cmbGameType.SelectedIndex = 0;
        }

        // -- أحداث واجهة المستخدم --

        private bool _validateInputs()
        {
            var errors = new List<string>();

            if (!CommonValidations.IsValidName(txtbPlayerName.Text, 2, 100))
            {
                string message = "اسم اللاعب مطلوب ويجب أن يكون من حرفين إلى 100 حرف.";
                errorProvider1.SetError(txtbPlayerName, message);
                errors.Add(message);
            }

            if (!CommonValidations.IsValidEmail(txtbEmail.Text))
            {
                string message = "صيغة البريد الإلكتروني غير صحيحة.";
                errorProvider1.SetError(txtbEmail, message);
                errors.Add(message);
            }

            if (!CommonValidations.IsValidPhone(txtbPhone.Text))
            {
                string message = "رقم الهاتف يجب أن يكون من 10 إلى 15 رقمًا.";
                errorProvider1.SetError(txtbPhone, message);
                errors.Add(message);
            }

            if (!CommonValidations.IsNotFutureDate(dtpJoinDate.Value.Date))
            {
                string message = "تاريخ الانضمام لا يمكن أن يكون في المستقبل.";
                errorProvider1.SetError(dtpJoinDate, message);
                errors.Add(message);
            }

            if (errors.Count > 0)
            {
                MessageBox.Show(
                    string.Join(Environment.NewLine, errors),
                    "راجع البيانات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear(); // مسح الأخطاء السابقة

            if (!_validateInputs()) return;

            try
            {
                // تعيين كافة الخصائص إلى كائن الـ Business Logic
                _playerBL.PlayerName = txtbPlayerName.Text.Trim();
                _playerBL.PhoneNumber = string.IsNullOrWhiteSpace(txtbPhone.Text) ? null : txtbPhone.Text.Trim();
                _playerBL.Email = string.IsNullOrWhiteSpace(txtbEmail.Text) ? null : txtbEmail.Text.Trim();
                _playerBL.CreatedAt = dtpJoinDate.Value; // تاريخ الانضمام
                _playerBL.IsRegular = cmbMembershipType.SelectedItem?.ToString() == "دائم";
                _playerBL.PreferredGameTypeId = cmbGameType.SelectedValue is int gameTypeId ? gameTypeId : null;
                if (_playerBL.Mode == GamesClubShared.Enums.enMode.AddNew)
                    _playerBL.TotalSpent = 0;
                _playerBL.IsActive = schActive.Active;
                _playerBL.Notes = string.IsNullOrWhiteSpace(txtbNotes.Text) ? null : txtbNotes.Text.Trim();
                _playerBL.ProfileImage = _profileImageBytes;

                // حفظ البيانات
                if (_playerBL.Save())
                {
                    MessageBox.Show("تم إضافة العضو بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    var parentForm = this.FindForm() as Form;
                    if (parentForm != null)
                    {
                        parentForm.DialogResult = DialogResult.OK;
                        parentForm.Close();
                    }
                }
                else
                {
                    MessageBox.Show("فشل حفظ البيانات. يرجى التأكد من صحة المدخلات.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ غير متوقع: {ex.Message}", "خطأ النظام", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // إلغاء الإدخال وإغلاق النافذة الحالية بأمان
            var parentForm = this.FindForm() as Form;
            if (parentForm != null)
            {
                parentForm.DialogResult = DialogResult.Cancel;
                parentForm.Close();
            }
        }

       
    }
}