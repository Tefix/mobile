using Microsoft.Maui.Controls;
using Microsoft.Maui.ApplicationModel.Communication;
using System.Collections.Generic;

namespace MobileVerticalHorizontalApp;

public partial class Kontaktandmed : ContentPage
{
    Entry phoneEntry;
    Entry emailEntry;
    Entry messageEntry;
    Switch showPhotoSwitch;
    Label photoTitle;
    Image friendImage;

    public Kontaktandmed()
    {
        InitializeComponent();

        Title = "Kontaktandmed";
        BackgroundColor = Color.FromArgb("#F4F7FF");

        phoneEntry = new Entry
        {
            Placeholder = "Sisesta tel. number",
            Keyboard = Keyboard.Telephone,
            BackgroundColor = Colors.White,
            TextColor = Color.FromArgb("#172B4D")
        };

        emailEntry = new Entry
        {
            Placeholder = "Sisesta email",
            Keyboard = Keyboard.Email,
            BackgroundColor = Colors.White,
            TextColor = Color.FromArgb("#172B4D")
        };

        messageEntry = new Entry
        {
            Placeholder = "Sisesta sõnum",
            BackgroundColor = Colors.White,
            TextColor = Color.FromArgb("#172B4D")
        };

        showPhotoSwitch = new Switch
        {
            ThumbColor = Colors.White,
            OnColor = Color.FromArgb("#5B8CFF")
        };
        showPhotoSwitch.Toggled += Sc_OnChanged;

        photoTitle = new Label
        {
            Text = "Sõbra foto",
            FontAttributes = FontAttributes.Bold,
            TextColor = Color.FromArgb("#172B4D"),
            IsVisible = false
        };

        friendImage = new Image
        {
            Source = "C:\\Users\\ihave\\Downloads\\fernando.jpg",
            HeightRequest = 180,
            Aspect = Aspect.AspectFit,
            IsVisible = false
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Padding = new Thickness(16),
                Spacing = 14,
                Children =
                {
                    new Frame
                    {
                        CornerRadius = 18,
                        HasShadow = true,
                        BackgroundColor = Colors.White,
                        BorderColor = Color.FromArgb("#DCE5FF"),
                        Padding = new Thickness(16),
                        Content = new VerticalStackLayout
                        {
                            Spacing = 10,
                            Children =
                            {
                                new Label
                                {
                                    Text = "Kontaktandmed",
                                    FontSize = 24,
                                    FontAttributes = FontAttributes.Bold,
                                    TextColor = Color.FromArgb("#172B4D")
                                },
                                new Label { Text = "Telefon", TextColor = Color.FromArgb("#5A6B92"), FontAttributes = FontAttributes.Bold },
                                phoneEntry,
                                new Label { Text = "Email", TextColor = Color.FromArgb("#5A6B92"), FontAttributes = FontAttributes.Bold },
                                emailEntry,
                                new Label { Text = "Sõnum", TextColor = Color.FromArgb("#5A6B92"), FontAttributes = FontAttributes.Bold },
                                messageEntry
                            }
                        }
                    },
                    new Frame
                    {
                        CornerRadius = 18,
                        HasShadow = true,
                        BackgroundColor = Colors.White,
                        BorderColor = Color.FromArgb("#DCE5FF"),
                        Padding = new Thickness(16),
                        Content = new VerticalStackLayout
                        {
                            Spacing = 12,
                            Children =
                            {
                                new HorizontalStackLayout
                                {
                                    Spacing = 10,
                                    Children =
                                    {
                                        new Label
                                        {
                                            Text = "Näita sõbra fotot",
                                            VerticalOptions = LayoutOptions.Center,
                                            TextColor = Color.FromArgb("#172B4D")
                                        },
                                        showPhotoSwitch
                                    }
                                },
                                photoTitle,
                                friendImage,
                                new HorizontalStackLayout
                                {
                                    Spacing = 8,
                                    Children =
                                    {
                                        CreateActionButton("HELISTA", Helista, Color.FromArgb("#5B8CFF")),
                                        CreateActionButton("SMS", SaadaSMS, Color.FromArgb("#6A67F5")),
                                        CreateActionButton("EMAIL", SaadaEmail, Color.FromArgb("#7A5AF8"))
                                    }
                                },
                                CreateActionButton("Õnnitlused", SaadaOnnitlus, Color.FromArgb("#FF7A59"))
                            }
                        }
                    }
                }
            }
        };
    }

    private void Sc_OnChanged(object sender, ToggledEventArgs e)
    {
        photoTitle.IsVisible = e.Value;
        friendImage.IsVisible = e.Value;
    }

    private void Helista()
    {
        if (!string.IsNullOrWhiteSpace(phoneEntry.Text))
        {
            PhoneDialer.Open(phoneEntry.Text);
        }
    }

    private async void SaadaSMS()
    {
        if (Sms.Default.IsComposeSupported)
        {
            var sms = new SmsMessage(messageEntry.Text, phoneEntry.Text);
            await Sms.Default.ComposeAsync(sms);
        }
    }

    private async void SaadaEmail()
    {
        if (Email.Default.IsComposeSupported)
        {
            var email = new EmailMessage
            {
                Subject = "Tervitus",
                Body = messageEntry.Text,
                To = new List<string> { emailEntry.Text }
            };
            await Email.Default.ComposeAsync(email);
        }
    }

    private async void SaadaOnnitlus()
    {
        List<string> list = new List<string>
        {
            "Head jõule!",
            "Õnnelikku uut aastat!",
            "Palju õnne!",
            "Tervist ja edu!",
            "Ilusaid pühi!"
        };

        Random rnd = new Random();
        string msg = list[rnd.Next(list.Count)];

        bool sms = await DisplayAlertAsync("Valik", "Saata SMS?", "Jah", "Ei");

        if (sms && Sms.Default.IsComposeSupported) // jah
        {
            await Sms.Default.ComposeAsync(new SmsMessage(msg, phoneEntry.Text)); //msg list
        }
        else if (Email.Default.IsComposeSupported)
        {
            await Email.Default.ComposeAsync(new EmailMessage
            {
                Subject = "Õnnitlus",
                Body = msg,
                To = new List<string> { emailEntry.Text }
            });
        }
    }

    private Button CreateActionButton(string text, Action action, Color color)
    {
        return new Button
        {
            Text = text,
            Command = new Command(action),
            BackgroundColor = color,
            TextColor = Colors.White,
            CornerRadius = 12,
            HeightRequest = 44
        };
    }
}