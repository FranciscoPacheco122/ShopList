namespace ShopList.Maui.Data.Configuration
{
    public static class Constants
    {
        public const string DataBaseFileName = "ShopList.db3";
        public static string DataBasePath
            => Path.Combine(FileSystem.AppDataDirectory, DataBaseFileName);
    }
}
