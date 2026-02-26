namespace havensir_M7SignUpProfilePages.Views;

public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
	{
		ErrorLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) || 
			string.IsNullOrWhiteSpace(EmailEntry.Text) || 
			string.IsNullOrWhiteSpace(PasswordEntry.Text) ||
			string.IsNullOrWhiteSpace(ConfirmPasswordEntry.Text))

        {
			ErrorLabel.Text = "Please fill in all fields.";
			ErrorLabel.IsVisible = true;
			return;
        }

		if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
         ErrorLabel.Text = "Passwords do not match.";
			ErrorLabel.IsVisible = true;
			return;
        }

        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            !EmailEntry.Text.Contains("@") ||
            !EmailEntry.Text.Contains("."))
        {
            ErrorLabel.Text = "Please enter a valid email address.";
            ErrorLabel.IsVisible = true;
            return;
        }

        await Shell.Current.GoToAsync(
            $"ProfilePage?username={UsernameEntry.Text}&email={EmailEntry.Text}");
    }
}