using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using Microsoft.Extensions.Configuration.EnvironmentVariables;

namespace GamesClubShared.Configuration
{
    /// <summary>
    /// مدير الإعدادات المركزي
    /// ✅ يقرأ من appsettings.json والملفات المتخصصة
    /// </summary>
    public sealed class ConfigurationManager
    {
        private static readonly Lazy<ConfigurationManager> _instance = new(() => new ConfigurationManager());

        public static ConfigurationManager Instance => _instance.Value;

        private readonly IConfiguration _configuration;
        private readonly string _environmentName;

        // ثوابت للقيم الافتراضية
        private const string DefaultEnvironment = "Production";
        private const string DefaultDatabasePath = "GamesClub.db";
        private const int DefaultConnectionTimeout = 10;
        private const int DefaultPoolSize = 10;
        private const int DefaultServerPort = 5555;
        private const int DefaultHeartbeatInterval = 5000;
        private const int DefaultMaxClients = 50;
        private const string DefaultLogLevel = "Information";
        private const string DefaultLogPath = "logs/";
        private const string DefaultPasswordSalt = "DefaultSalt2026";
        private const int DefaultSessionTimeout = 1800;

        private ConfigurationManager()
        {
            try
            {
                // تحديد البيئة الحالية بطريقة آمنة
                _environmentName = GetEnvironmentName();

                // بناء المسار لملفات الإعدادات
                var builder = new ConfigurationBuilder()
                    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                    .AddJsonFile($"appsettings.{_environmentName}.json", optional: true, reloadOnChange: true)
                    .AddJsonFile("appsettings.Local.json", optional: true) // أسرار هذا الجهاز تُقرأ من ملف محلي لا يُرفع أبدًا
                    .AddEnvironmentVariables();

                _configuration = builder.Build();

                LogConfiguration();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في تحميل الإعدادات: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// الحصول على اسم البيئة الحالية بأمان
        /// </summary>
        private string GetEnvironmentName()
        {
            return Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", EnvironmentVariableTarget.Process)
                ?? Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT", EnvironmentVariableTarget.Process)
                ?? DefaultEnvironment;
        }

        // ══════════════════════════════════════
        // Database Settings
        // ══════════════════════════════════════

        public string DatabasePath => _configuration["Database:Path"] ?? DefaultDatabasePath;

        public int DatabaseConnectionTimeout => GetConfigInt("Database:ConnectionTimeout", DefaultConnectionTimeout);

        public int DatabasePoolSize => GetConfigInt("Database:PoolSize", DefaultPoolSize);

        public string GetConnectionString()
        {
            var provider = _configuration["Database:Provider"] ?? "SQLite";

            var path = _configuration["Database:Path"] ?? "GamesClub.db";

            // ✅ منطق ذكي للتعامل مع المسارات
            // إذا كان المسار المحدد في JSON مساراً مطلقاً (يبدأ بـ C:\ أو /)، نستخدمه كما هو.
            // وإلا ندمجه مع مجلد التطبيق الأساسي.

            if (!Path.IsPathRooted(path))
            {
                path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
            }

            //ar path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabasePath);
            //var path1 = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);



            // ✅ إضافة: فحص وجود المجلد وإنشائه تلقائياً (مرة واحدة)
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // طباعة المسار الفعلي للتأكد (الذي أضفته أنت سابقاً، لكن مسموح به هنا)
            Console.WriteLine($"📁 مسار قاعدة البيانات النهائي هو: {path}");

            return provider.ToLower() switch
            {
                "sqlserver" => $"Server=localhost;" +
                               $"Database={Path.GetFileNameWithoutExtension(path)};" +
                               $"Integrated Security=True;" +
                               $"TrustServerCertificate=True;" +
                               $"Connection Timeout={DatabaseConnectionTimeout};",
                "sqlite" => $"Data Source={path};" +
                            $"Version=3;" +
                            $"Connection Timeout={DatabaseConnectionTimeout};" +
                            $"Pooling=true;" +
                            $"Max Pool Size={DatabasePoolSize};",
                _ => throw new NotSupportedException($"المزود {provider} غير مدعوم")
            };
        }

        // ══════════════════════════════════════
        // Network Settings
        // ══════════════════════════════════════

        public int ServerPort => GetConfigInt("Network:ServerPort", DefaultServerPort);

        public int HeartbeatInterval => GetConfigInt("Network:HeartbeatInterval", DefaultHeartbeatInterval);

        public int MaxClients => GetConfigInt("Network:MaxClients", DefaultMaxClients);

        public int NetworkConnectionTimeout => GetConfigInt("Network:ConnectionTimeout", DefaultConnectionTimeout);

        // ══════════════════════════════════════
        // Logging Settings
        // ══════════════════════════════════════

        public string LogLevel =>
            _configuration["Logging:Level"] ?? DefaultLogLevel;

        public bool EnableFileLogging =>
            GetConfigBool("Logging:EnableFileLogging", false);

        public string LogPath =>
            _configuration["Logging:LogPath"] ?? DefaultLogPath;

        // ══════════════════════════════════════
        // Security Settings
        // ══════════════════════════════════════

        public string PasswordSalt =>
            _configuration["Security:PasswordSalt"] ?? DefaultPasswordSalt;

        public int SessionTimeout =>
            GetConfigInt("Security:SessionTimeout", DefaultSessionTimeout);

        // ══════════════════════════════════════
        // Environment Detection
        // ══════════════════════════════════════

        public string EnvironmentName => _environmentName;

        public bool IsDevelopment => _environmentName == "Development";
        public bool IsProduction => _environmentName == "Production";
        public bool IsStaging => _environmentName == "Staging";

        // ══════════════════════════════════════
        // Helper Methods
        // ══════════════════════════════════════

        /// <summary>
        /// الحصول على قيمة تكوين كـ String بأمان
        /// </summary>
        public string Get(string key, string defaultValue = null)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key), "المفتاح لا يمكن أن يكون فارغاً");

            return _configuration[key] ?? defaultValue;
        }

        /// <summary>
        /// الحصول على قيمة تكوين مع تحويل النوع بأمان
        /// </summary>
        public T Get<T>(string key, T defaultValue = default)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentNullException(nameof(key), "المفتاح لا يمكن أن يكون فارغاً");

            var value = _configuration[key];

            if (string.IsNullOrEmpty(value))
                return defaultValue;

            try
            {
                return (T)Convert.ChangeType(value, typeof(T));
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine($"⚠️ تحذير: لا يمكن تحويل '{key}' من '{value}' إلى {typeof(T).Name}: {ex.Message}");
                return defaultValue;
            }
            catch (FormatException ex)
            {
                Console.WriteLine($"⚠️ تحذير: تنسيق غير صحيح للمفتاح '{key}': {ex.Message}");
                return defaultValue;
            }
        }

        /// <summary>
        /// الحصول على قيمة تكوين عددية بأمان
        /// </summary>
        private int GetConfigInt(string key, int defaultValue)
        {
            var value = _configuration[key];

            if (string.IsNullOrEmpty(value))
                return defaultValue;

            if (int.TryParse(value, out var result))
                return result;

            Console.WriteLine($"⚠️ تحذير: القيمة '{value}' للمفتاح '{key}' ليست رقماً صحيحاً. استخدام القيمة الافتراضية: {defaultValue}");
            return defaultValue;
        }

        /// <summary>
        /// الحصول على قيمة تكوين منطقية بأمان
        /// </summary>
        private bool GetConfigBool(string key, bool defaultValue)
        {
            var value = _configuration[key];

            if (string.IsNullOrEmpty(value))
                return defaultValue;

            if (bool.TryParse(value, out var result))
                return result;

            Console.WriteLine($"⚠️ تحذير: القيمة '{value}' للمفتاح '{key}' ليست قيمة منطقية. استخدام القيمة الافتراضية: {defaultValue}");
            return defaultValue;
        }

        /// <summary>
        /// تسجيل إعدادات التحميل
        /// </summary>
        private void LogConfiguration()
        {
            Console.WriteLine("═══════════════════════════════════════════");
            Console.WriteLine($"✅ تم تحميل الإعدادات بنجاح");
            Console.WriteLine($"🌍 البيئة: {_environmentName}");
            Console.WriteLine($"📦 قاعدة البيانات: {DatabasePath}");
            Console.WriteLine($"🌐 منفذ الخادم: {ServerPort}");
            Console.WriteLine($"📝 مستوى السجل: {LogLevel}");
            Console.WriteLine("═══════════════════════════════════════════");
        }
    }
}