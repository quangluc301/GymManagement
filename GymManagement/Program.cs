using GymManagement.Forms;

namespace GymManagement

{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new DangNhap());
        }
    }
}