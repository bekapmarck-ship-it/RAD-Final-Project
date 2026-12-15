namespace HotelBooking.Data
{
    public class SettingsAdminRepository
    {
        private readonly SettingsRepository _settingsRepository = new SettingsRepository();

        public void Save(string hotelName, decimal taxRate)
        {
            _settingsRepository.Save(hotelName, taxRate);
        }
    }
}
