using System.IO;
using System.Xml.Serialization;

namespace GameWPF.Game
{
    public class AppSettings
    {
        public int Volume { get; set; }
        public int BotDifficulty { get; set; }
        public int ScreenMode { get; set; } // 0 - Оконный, 1 - Полноэкранный

        private static readonly string FilePath = "settings.xml";

        public static AppSettings Current { get; private set; }

        public AppSettings()
        {
            Volume = 50;
            BotDifficulty = 0;
            ScreenMode = 0;
        }

        public static void Load()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
                    using (FileStream fs = new FileStream(FilePath, FileMode.Open))
                    {
                        Current = (AppSettings)serializer.Deserialize(fs);
                    }
                }
                catch
                {
                    Current = new AppSettings(); // Если файл битый - сбрасываем
                }
            }
            else
            {
                Current = new AppSettings();
            }
        }

        public static void Save()
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(AppSettings));
                using (FileStream fs = new FileStream(FilePath, FileMode.Create))
                {
                    serializer.Serialize(fs, Current);
                }
            }
            catch { }
        }
    }
}