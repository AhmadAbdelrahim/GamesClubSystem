
namespace GamesClub
{
    public partial class frmRecoveryCode : Form
    {     
        public frmRecoveryCode(string code)
        {
            InitializeComponent();

            Label activeStep = lblStep1;
            timerBlink.Tick += (s, e) =>
            {
                lblWarning.Visible = !lblWarning.Visible;
                activeStep.Visible = lblWarning.Visible;
            };

            txtbCode.Text = string.Join("-", Enumerable.Range(0, code.Length / 4).Select(i => code.Substring(i * 4, 4)));

            btnCopy.Click += (s, e) =>
            {
                Clipboard.SetText(code);
                timerBlink.Stop();            
                lblWarning.Visible = false;
              
                lblTitle.Font = new Font(lblTitle.Font.FontFamily, lblTitle.Font.Size);

                btnCopy.Text = "تم النسخ";

                lblStep1.Text = "✓";
                lblStep1.ForeColor = Color.FromArgb(22, 163, 74);
                lblStep1.Visible = true;
                activeStep = lblStep2;

                btnCopy.Enabled = false;
                txtbCode.Enabled = false;
                chkbSaveCode.Focus();
            };

            chkbSaveCode.CheckedChanged += (s, e) =>
            {
                btnOk.Enabled = chkbSaveCode.Checked;
                if (!chkbSaveCode.Checked) return;
                lblStep2.Text = "✓";
                lblStep2.ForeColor = Color.FromArgb(22, 163, 74);
                lblStep2.Visible = true;
                chkbSaveCode.Enabled = false;
                activeStep = lblStep3;
            };
        }
    }
}
