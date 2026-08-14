using GamesClub_BeL.Entities;
using GamesClubShared.Session;
using GamesClubShared.Utilities;

namespace GamesClub
{
    public partial class frmUsers : Form
    {
        // ★ نعتمد على الـ BL، وليس الـ DA مباشرة
        private readonly USERS_BL _usersBl;

        // ★ Constructor يستقبل كائن USERS_BL الجاهز من Composition Root
        public frmUsers(USERS_BL usersBl)
        {
            InitializeComponent();

            //التحقق من صلاحية المسؤول
            if (!UserSession.RequireAdmin())
            {
                this.Close();
                return;
            }

            // نخزن الكائن المُمرر وليس نصنع كائن جديد
            _usersBl = usersBl ?? throw new ArgumentNullException(nameof(usersBl));

            Utilities.SetupGrid(dgvUsers);
            LoadUsers();
        }
      
        // يستخدم اي من الاتنين
        private void LoadUsers()
        {
            dgvUsers.DataSource = _usersBl.GetAllUsers();
        }
        //private void LoadUsers() => dgvUsers.DataSource = _usersBl.GetAllUsers();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string username = txtbUsername.Text.Trim();
            string password = txtbPassword.Text;
            string role = cmbRole.SelectedItem?.ToString() ?? "Cashier";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("يرجى ملء جميع الحقول.", "مطلوب", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("كلمة المرور يجب أن تكون 6 أحرف على الأقل.", "كلمة مرور ضعيفة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // تعبئة خصائص الـ BL
            _usersBl.Username = username;
            _usersBl.Password = password;
            _usersBl.FullName = username;
            _usersBl.Role = role;
            _usersBl.IsActive = true;            
            _usersBl.Email = "";
            _usersBl.PhoneNumber = "";
            _usersBl.CreatedAt = DateTime.Now;
            _usersBl.UpdatedAt = DateTime.Now;


            if (_usersBl.Save())
            {
                MessageBox.Show($"تم إضافة المستخدم '{username}' بدور {role}.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtbUsername.Clear();
                txtbPassword.Clear();
                LoadUsers();
            }
            else
            {                
                MessageBox.Show("فشل الإضافة. قد يكون اسم المستخدم موجوداً مسبقاً.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }     

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}