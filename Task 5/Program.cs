namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ElectronicsStore store = new ElectronicsStore();

            Laptop laptop = new Laptop("Dell", 80000);
            Smartphone phone = new Smartphone("Samsung", 50000);

            store.AddDevice(laptop);
            store.AddDevice(phone);

            store.ShowAllDeviceDetails();
        }
    }
}
