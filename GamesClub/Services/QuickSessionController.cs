using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Models;
using GamesClubShared.Session;
using GamesClubShared.Utilities;

namespace GamesClub.Services
{
    public sealed class QuickSessionController(ISessionRepository sessions)
    {
        public bool IsPlaying(string code) => sessions.GetTableByStation(code) is { } table && sessions.GetOpenSession(table.TableId) != null;

        public void Toggle(IWin32Window owner, string code)
        {
            if (sessions.GetTableByStation(code) is not { } table)
            {
                MessageBox.Show(owner, "هذه المحطة غير مربوطة بطاولة.");
                return;
            }

            var open = sessions.GetOpenSession(table.TableId);
            if (open == null) Start(owner, table.TableId, table.HourlyRate);
            else EndAndPay(owner, open);
        }

        private void Start(IWin32Window owner, int tableId, decimal rate)
        {
            using var dialog = new frmRentDialog("", rate);
            if (dialog.ShowDialog(owner) != DialogResult.OK) return;

            int id = sessions.StartSession(new SessionModel
            {
                GameTableId = tableId,
                PlayerName = dialog.PlayerName,
                HourlyRate = dialog.HourlyRate,
                SessionStartTime = DateTime.Now
            });

            if (id <= 0) MessageBox.Show(owner, "تعذر بدء الجلسة.");
        }

        private void EndAndPay(IWin32Window owner, SessionModel open)
        {
            var user = UserSession.CurrentUser;
            if (user == null) return;

            DateTime end = DateTime.Now;
            int seconds = (int)(end - open.SessionStartTime).TotalSeconds;
            decimal fees = FeeCalculator.Calculate(seconds, open.HourlyRate);

            var answer = MessageBox.Show(owner,
                $"اللاعب: {open.PlayerName}\nالمدة: {TimeSpan.FromSeconds(seconds):hh\\:mm\\:ss}\n" +
                $"المبلغ: {fees:F2} جنيه\n\nهل استلمت المبلغ؟",
                "إنهاء ودفع", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer != DialogResult.Yes) return;

            if (!sessions.EndSession(open.Id, user.UserId, 0, "Cash", fees, end))
                MessageBox.Show(owner, "لم يتم الحفظ. الجلسة ما زالت مفتوحة.");
            else Audit.Write("Payment", "Session", open.Id, $"{fees:F2}");
        }
    }
}