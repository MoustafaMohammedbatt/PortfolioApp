using Portfolio.WebUI.ViewModels;

namespace Portfolio.WebUI.Models
{
    public class AdminDashboard
    {
        public List<ContactMessageViewModel> ContactMessages { get; set; } = new ();

        public ContactMessageViewModel? MessageForm { get; set; }

        public int TotalMessages { get; set; }

    }
}
