using BioApp.Main.FrontEnd.Modules.Autentication.Login.ViewModels;
using Syncfusion.Maui.DataForm;

namespace BioApp.Main.FrontEnd.Modules.Autentication.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
    }

    /// <summary>
    /// Handles the generation of custom data form items during the data form rendering process.
    /// </summary>
    /// <remarks>This method customizes the appearance of specific data form items based on their field names.
    /// For example, it adds leading icons to the "Email" and "Password" fields.</remarks>
    /// <param name="sender">The source of the event, typically the data form control.</param>
    /// <param name="e">The <see cref="GenerateDataFormItemEventArgs"/> instance containing event data,  including the data form item
    /// being generated and its associated properties.</param>
    private void OnGenerateDataFormItem(object sender, GenerateDataFormItemEventArgs e)
    {
        if (e.DataFormItem == null) return;

        switch (e.DataFormItem.FieldName)
        {
            case "Email":
                e.DataFormItem.LeadingView = CreateIconLeadingView(FluentUI.mail_48_regular);
                e.DataFormItem.LeadingViewPosition = TextInputLayoutViewPosition.Inside; 
                break;

            case "Password":
                e.DataFormItem.LeadingView = CreateIconLeadingView(FluentUI.lock_closed_48_regular);
                e.DataFormItem.LeadingViewPosition = TextInputLayoutViewPosition.Inside;
                break;
        }
    }

    /// <summary>
    /// Creates a leading view with an icon for the DataForm item.
    /// </summary>
    /// <param name="icon"></param>
    /// <returns></returns>
    private static Label CreateIconLeadingView(string icon)
    {
        return new Label
        {
            Text = icon,
            FontFamily = "FluentUI",
            FontSize = 18,
            TextColor = Colors.Gray,
            VerticalTextAlignment = TextAlignment.Center,
            HorizontalTextAlignment = TextAlignment.Center,
            Margin = new Thickness(10, 0, 5, 0),
            WidthRequest = 24
        };
    }

    private void ValidateLoginData(object sender, EventArgs e)
    {
        logInForm.Commit();
        if (BindingContext is LoginPageViewModel vm) vm.LoginCommand.Execute(null);     
    }
}