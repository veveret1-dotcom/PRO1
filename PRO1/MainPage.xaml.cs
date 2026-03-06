using System.Threading.Tasks;

namespace pro1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private async Task OnCounterClicked(object? sender, EventArgs e)
        {
        
         await DisplayAlert("success")   
                "I Have made a method",
                "ok");
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
        private async void onGoToNewpage(object? sender, EventArgs e)
    }
}
