using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Media;
using System.Text;
using System.Windows.Forms;
using System.ComponentModel;

namespace GamesClubShared
{
    // ════════════════════════════════════════════════════════
    // GamesClub.Shared → ctrlBaseGame.cs
    //
    // هذا الكلاس هو القلب المشترك لكل الألعاب
    //
    // كيف يعمل؟
    //   ctrlBaseGame ← abstract — Designer فارغ تماماً
    //       ↑
    //   ctrl8Pool       ← Designer خاص به — حرية كاملة
    //   ctrlPlayStation ← Designer خاص به — حرية كاملة
    //   ctrlAnyGame...  ← Designer خاص به — حرية كاملة
    //
    // ما يوجد هنا: المنطق المشترك فقط
    //   ✅ الحدث OnSessionComplete
    //   ✅ Fields: _seconds, _isRunning, _hourlyRate...
    //   ✅ Properties الأساسية
    //   ✅ دوال مشتركة: OnTimerTick, CalculateFees...
    //
    // ما لا يوجد هنا: أي UI
    //   ❌ لا lblTime    — كل كنترول له Label خاص
    //   ❌ لا btnStart   — كل كنترول له Button خاص
    //   ❌ لا pictureBox — كل كنترول له صورة خاصة
    // ════════════════════════════════════════════════════════


    /// <summary>
    /// الكلاس الأساسي لكل كنترولز الألعاب
    /// abstract = لا يمكن استخدامه مباشرة
    ///           يجب الوراثة منه
    /// </summary>
    [DesignerCategory("Component")]
    public abstract class ctrlBaseGame : UserControl
    {       
        // ══════════════════════════════════════
        // #region الحدث — مشترك لكل الألعاب
        // ══════════════════════════════════════
        /// <summary>
        /// يُطلَق عند انتهاء الجلسة
        /// المسؤول: يحفظ في الداتابيز
        /// الشبكة:  يرسل للـ Server
        /// </summary>             
        // اطلاق الحدث - إشعار الكاشير
        public event EventHandler<SessionCompletedEventArgs> OnSessionComplete;

        /// <summary>
        /// يُطلق الحدث — يُستدعى من كل ابن
        /// protected = الأبناء فقط يستطيعون استدعاءه
        /// virtual   = الأبناء يستطيعون تعديله لو أرادوا
        /// </summary>
        // الدالة الأولى تبني الكيس، الثانية تُطلق الحدث.
        // ?.Invoke تعني "إن كان هناك مشترك، أرسل — وإلا لا تفعل شيئاً".
     
        // يُرسل الفاتورة للمشتركين
        protected virtual void RaiseOnSessionComplete(SessionCompletedEventArgs e) => OnSessionComplete?.Invoke(this, e);

        // ══════════════════════════════════════
        // #region Fields — مشتركة بين كل الألعاب
        // ══════════════════════════════════════
        /// <summary>عداد الثواني — يزيد بواحد كل ثانية</summary>
        protected int _seconds = 0;
        /// <summary>هل الجلسة تعمل الآن؟</summary>
        protected bool _isRunning = false;
        /// <summary>تاريخ ووقت بدء الجلسة الفعلي</summary>
        protected DateTime _sessionDate;
        protected string _tableTitle = "Table";
        protected decimal _hourlyRate = 100M;
        protected string _tablePlayer = "Player";
        protected int _warningMinutes = 60;

        // ══════════════════════════════════════
        // #region Properties — قابلة للـ Override
        // ══════════════════════════════════════
        /// <summary>
        /// نوع اللعبة — كل ابن يحدده بنفسه
        /// مثال: ctrl8Pool يرجع "Pool"
        ///        ctrlPlayStation يرجع "PlayStation"
        /// </summary>
        [Browsable(false)] // لا تظهر في Properties Window
        public abstract string GameType { get; }
        /// <summary>
        /// اسم الجهاز مثل "Table1"
        /// virtual = الابن يعيد كتابتها لربطها بـ Label خاص
        /// </summary>
        [Category("Game Config"), DefaultValue("Table")]
        public virtual string TableTitle
        {
            get => _tableTitle;
            set => _tableTitle = value;
            // الابن يضيف: lblTitle.Text = value;
        }

        /// <summary>
        /// السعر في الساعة
        /// </summary>
        [Category("Game Config"), DefaultValue(100.0)]
        public virtual decimal HourlyRate
        {
            get => _hourlyRate;
            set => _hourlyRate = value;
        }

        /// <summary>
        /// اسم اللاعب
        /// virtual = الابن يربطه بـ Label خاص
        /// </summary>
        [Category("Game Config"), DefaultValue("Player")]
        public virtual string TablePlayer
        {
            get => _tablePlayer;
            set => _tablePlayer = value;
            // الابن يضيف: lblPlayer.Text = value;
        }

        /// <summary>
        /// وقت التحذير بالدقائق
        /// </summary>
        [Category("Game Config"), DefaultValue(60)]
        public int WarningAfterMinutes
        {
            get => _warningMinutes;
            set => _warningMinutes = value;
        }

        // ══════════════════════════════════════
        // خصائص للقراءة فقط — تحتاجها الشبكة
        // ══════════════════════════════════════
        /// <summary>
        /// هل الجلسة تعمل الآن؟
        /// frmStationClient يقرأها لإرسال الحالة للمسؤول
        /// </summary>
        [Browsable(false)]
        public bool IsRunning => _isRunning;

        /// <summary>
        /// عدد الثواني الحالي
        /// frmStationClient يقرأها لإرسال الوقت للمسؤول
        /// </summary>
        [Browsable(false)]
        public int CurrentSeconds => _seconds;

        // ✅ أضف ForceStop — يُستدعى من أمر المسؤول     
        // منطق مستقل بدون استدعاء Click
        public virtual void ForceStop()
        {
            if (_seconds == 0) return;

            StopTimer();
            _isRunning = false;

            decimal fees = CalculateFees();
            string time = SecondsToText(_seconds);

            ShowSessionSummary(time, fees);

            RaiseOnSessionComplete(new SessionCompletedEventArgs(
                time, _seconds, _hourlyRate, fees,
                _tablePlayer, _tableTitle,
                GameType, _sessionDate));

            // ✅ الطباعة عبر virtual
            OnPrintRequested(time, fees);

            ResetStation();
        }

        // ══════════════════════════════════════
        // #region دوال مشتركة — منطق بحت
        // ══════════════════════════════════════
        /// <summary>
        /// تحويل الثواني لنص "hh:mm:ss"
        /// مثال: 3661 ثانية → "01:01:01"
        /// </summary>
        protected string SecondsToText(int seconds) => TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss");

        /// <summary>
        /// حساب الرسوم بدقة رقمين عشريين
        /// مثال: 1800 ثانية × 100 EGP/hr = 50.00 EGP
        /// </summary>
        protected decimal CalculateFees() => Math.Round(((decimal)_seconds / 3600M) * _hourlyRate, 2);

        // ══════════════════════════════════════
        // #region Timer
        // ══════════════════════════════════════
        /// <summary>
        /// يُستدعى من timer_Tick في كل ابن
        /// يعمل كل ثانية: يزيد العداد + يتحقق من التحذير
        ///
        /// مثال الاستخدام في ctrl8Pool:
        ///   private void timer1_Tick(object sender, EventArgs e)
        ///   {
        ///       OnTimerTick();          // ← من هنا
        ///       lblTime.Text = SecondsToText(_seconds);
        ///   }
        /// </summary>     
        protected void OnTimerTick()
        {
            _seconds++;
            if (_seconds == _warningMinutes * 60) HandleTimeWarning();            
        }

        /// <summary>
        /// منطق التحذير — يوقف الـ Timer أثناء الرسالة
        /// </summary>
        private void HandleTimeWarning()
        {
            // أوقف الـ Timer أثناء الرسالة حتى لا تكمل الثواني
            StopTimer();
            SystemSounds.Exclamation.Play();        // صوت تنبيه

            MessageBox.Show(
                $"⚠️ {_tableTitle} — {_tablePlayer}\n" +
                $"Session reached {_warningMinutes} minutes!",
                "Time Warning",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            // أعد التشغيل بعد إغلاق الرسالة
            if (_isRunning) StartTimer();
        }        

        // ══════════════════════════════════════
        // #region UI Helpers
        // ══════════════════════════════════════
        /// <summary>
        /// ملخص الجلسة — نفس الرسالة لكل الألعاب
        /// لكن الأيقونة تتغير حسب نوع اللعبة
        /// </summary>         
        protected void ShowSessionSummary(string timeText, decimal fees)
        {
            string icon = GetGameIcon();

            string message = $"""
                         ╔═════════════════════════╗
                                     (Session Summary)  
                                         {icon} {GameType}
                         ╠═════════════════════════╣
                           Player    : {_tablePlayer}
                           Station   : {_tableTitle}
                           Duration  : {timeText}
                           Rate/Hour : {_hourlyRate:F2} EGP
                         ╠═════════════════════════╣
                           💰 Total Fees : {fees:F2} EGP
                         ╚═════════════════════════╝

                           Thanks for playing! See you again
                         """;

            MessageBox.Show(message,
                            $"{_tableTitle} - Session Complete",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        // أيقونة اللعبة
        protected string GetGameIcon() => GameType switch
        {
            "Pool" => "🎱",
            "PlayStation" => "🎮",
            "TableTennis" => "🏓",
            _ => "🎮"
        };

        // ════════════════════════════════════════
        // استدعِ OnPrintRequested بدلاً من الطباعة المباشرة
        // ════════════════════════════════════════      

        // ✅ أضف هذه الدالة — افتراضية وفارغة
        // الأب لا يطبع — كل ابن يقرر بنفسه
        protected virtual void OnPrintRequested(string timeText, decimal fees)
        {
            // فارغة عمداً
            // GamesClubClient لن يطبع — سيبقى فارغة
            // GamesClub سيُعيد كتابتها بالطباعة
        }

        // ══════════════════════════════════════
        // #region دوال abstract/virtual
        // كل ابن يجب أن ينفذها بطريقته الخاصة
        // ══════════════════════════════════════

        /// <summary>
        /// أوقف الـ Timer مؤقتاً
        /// ctrl8Pool:       timer1.Stop()
        /// ctrlPlayStation: timerPS.Stop()
        /// </summary>
        //protected abstract void PauseTimer();
        protected abstract void StopTimer();
        //protected virtual void StopTimer() { }

        /// <summary>
        /// أعد تشغيل الـ Timer
        /// ctrl8Pool:       timer1.Start()
        /// ctrlPlayStation: timerPS.Start()
        /// </summary>
        //protected abstract void ResumeTimer();
        protected abstract void StartTimer();

        //protected virtual void StartTimer() { }

        /// <summary>
        /// أوقف الجلسة إجبارياً من المسؤول عبر الشبكة
        /// كل ابن ينفذ منطق الإيقاف الكامل
        /// </summary>
        //public abstract void ForceStop();

        /// <summary>
        /// حدّث ألوان الكنترول حسب الحالة
        /// ctrl8Pool:       أخضر لما شغّال
        /// ctrlPlayStation: أزرق لما شغّال
        /// </summary>
        protected abstract void UpdateStationColor();
        //protected virtual void UpdateStationColor() { }

        /// <summary>
        /// أعد الكنترول لحالته الأولى بعد انتهاء الجلسة
        /// </summary>
        protected abstract void ResetStation();
        //protected virtual void ResetStation() { }

        protected virtual void UpdateTimeDisplay() { }  // تُنفذ في الكلاسات المشتقة        
    }
}
