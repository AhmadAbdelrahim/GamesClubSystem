using System;
using System.Collections.Generic;
using System.Text;
// رسالة موحدة بين المدير والأطراف
using System.Text.Json;

namespace GamesClubShared.Network
{
    public class NetworkMessage
    {
        // ══════════════════════════════════════
        // clsNetworkMessage.cs — رسالة موحدة
        // ══════════════════════════════════════
        public string Command { get; set; }  // START, STOP, LOCK, STATUS
        public string StationId { get; set; }  // "Table1", "PS1"
        public string GameType { get; set; }  // "Pool", "PlayStation"
        public string PlayerName { get; set; }
        public decimal HourlyRate { get; set; }
        public int Seconds { get; set; }
        public bool IsRunning { get; set; }
        public string Data { get; set; }  // بيانات إضافية JSON
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string? MessageId { get; set; }
        public string? Token { get; set; }

        // تحويل للـ JSON للإرسال عبر الشبكة
        public string ToJson() => JsonSerializer.Serialize(this);

        // تحويل من النص
        public static NetworkMessage? FromJson(string json)
        {
            try { return JsonSerializer.Deserialize<NetworkMessage>(json); }
            catch { return null; }
        }
        //public static NetworkMessage FromJson(string json) => JsonSerializer.Deserialize<NetworkMessage>(json);   
    }
}