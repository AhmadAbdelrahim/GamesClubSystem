// ════════════════════════════════════════
// كلاس وسيط للـ Designer فقط
// ════════════════════════════════════════
namespace GamesClubShared
{
    /// <summary>
    /// كلاس وسيط — يتيح للـ Designer رسم الأبناء
    /// ctrlBaseGame = abstract + [Component] ← لا يُرسم
    /// clsBaseDesign = concrete ← يُرسم
    /// ctrl8Pool يرث من هنا ← Designer يعمل ✅
    /// </summary>
    public class clsBaseDesign : ctrlBaseGame
    {
        // ✅ تنفيذ كل abstract بشكل فارغ
        // الـ Designer يحتاج instance — هذا الكلاس يوفره
        public override string GameType => "Base";
        protected override void StopTimer() { }
        protected override void StartTimer() { }
        protected override void UpdateStationColor() { }
        protected override void ResetStation() { }
    }
}