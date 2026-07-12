namespace Otomasyon.Fonksiyonlar
{
    public static class DbContextFactory
    {
        public static StokDatabaseDataContext Create()
        {
            return new StokDatabaseDataContext(ConnectionHelper.GetConnectionString());
        }
    }
}
