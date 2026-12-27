using System.Windows;
using GameCont.Services;

namespace GameCont.Plugin.Igdb;

public partial class IgdbSettingsWindow : Window
{
    readonly IgdbCredentials? _stored = IgdbCredentialStore.Load();

    /// <summary>保存時に「タグを取得し直す」が選ばれたか</summary>
    public bool RefetchRequested { get; private set; }

    public IgdbSettingsWindow()
    {
        InitializeComponent();
        WindowTheme.UseDarkTitleBar(this);

        if (_stored != null)
        {
            ClientIdBox.Text = _stored.ClientId;
            SecretHint.Visibility = Visibility.Visible;
        }
        DeleteButton.IsEnabled = _stored != null;
    }

    /// <summary>入力欄の値（シークレットが空なら保存済みの値）から認証情報を作る</summary>
    IgdbCredentials? CurrentCredentials()
    {
        var id = ClientIdBox.Text.Trim();
        var secret = SecretBox.Password.Trim();
        if (secret.Length == 0 && _stored != null && _stored.ClientId == id) secret = _stored.ClientSecret;
        return id.Length > 0 && secret.Length > 0 ? new IgdbCredentials(id, secret) : null;
    }

    async void Test_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentCredentials() is not { } credentials)
        {
            ShowResult("クライアント ID とシークレットを入力してください。", success: false);
            return;
        }

        TestButton.IsEnabled = false;
        ShowResult("接続しています...", success: null);
        try
        {
            await new IgdbClient(credentials).TestAsync();
            ShowResult("✓ IGDB に接続できました。", success: true);
        }
        catch (Exception ex)
        {
            ShowResult("✕ " + ex.Message, success: false);
        }
        finally
        {
            TestButton.IsEnabled = true;
        }
    }

    void Delete_Click(object sender, RoutedEventArgs e)
    {
        var answer = MessageBox.Show(this, "保存されている IGDB のクライアント ID とシークレットを削除しますか？\n（取得済みのタグは残ります）",
            "GameCont", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;
        IgdbCredentialStore.Delete();
        DialogResult = true;
    }

    void Save_Click(object sender, RoutedEventArgs e)
    {
        var credentials = CurrentCredentials();
        if (credentials == null && (ClientIdBox.Text.Trim().Length > 0 || SecretBox.Password.Length > 0))
        {
            ShowResult("クライアント ID とシークレットの両方を入力してください。", success: false);
            return;
        }

        if (credentials != null) IgdbCredentialStore.Save(credentials);
        RefetchRequested = RefetchCheck.IsChecked == true;
        DialogResult = true;
    }

    void ShowResult(string message, bool? success)
    {
        ResultText.Text = message;
        ResultText.Foreground = success switch
        {
            true => System.Windows.Media.Brushes.LightGreen,
            false => System.Windows.Media.Brushes.Salmon,
            null => (System.Windows.Media.Brush)FindResource("MutedBrush"),
        };
        ResultText.Visibility = Visibility.Visible;
    }
}
