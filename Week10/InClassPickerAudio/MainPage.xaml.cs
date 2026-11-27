using Plugin.Maui.Audio;

namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        private IAudioPlayer? _audioPlayer;

        public MainPage() {
            InitializeComponent();
            InitialiseAudioStream();
        }

        private async Task InitialiseAudioStream() {
            _audioPlayer = AudioManager.Current.CreatePlayer(await FileSystem.OpenAppPackageFileAsync("dicerolling.mp3"));
            //_audioPlayer.Loop = true;
            _audioPlayer.PlaybackEnded += AudioPlayer_PlaybackEnded;
            //audioPlayer.Speed = 2.0f;

        }

        

        private  void AudioPlayer_PlaybackEnded(object? sender, EventArgs e) {
            // Playback has ended
            Dispatcher.Dispatch(() =>
            {
                PlayBackLbl.Text = "stopped";
            });
        }

        private  void Button_PlayAudio_Clicked(object sender, EventArgs e) {

                _audioPlayer?.Play();


        }
        private void Button_PauseAudio_Clicked(object sender, EventArgs e) {

            _audioPlayer?.Pause();

        }
        private void Button_StopAudio_Clicked(object sender, EventArgs e) {

            _audioPlayer?.Stop();

        }

        private async void Button_File_Clicked(object sender, EventArgs e) {
            try {
                FileResult? fileResult = await FilePicker.Default.PickAsync();
                if (fileResult != null) {
                    string filePath = fileResult.FullPath;
                    string fileName = fileResult.FileName;
                   
                        await DisplayAlertAsync("File Selected", $"File Path: {filePath}\nFile Name: {fileName}", "OK");
                }
                else {
                    await DisplayAlertAsync("No File Selected", "You did not select a file.", "OK");
                }
            }
            catch { }
            

        }

        private async void Button_Image_Clicked(object sender, EventArgs e) {
            PickOptions options = new()
            {
                PickerTitle = "Please select an image file",
                FileTypes = FilePickerFileType.Images
            };
            FileResult? fileResult = await FilePicker.Default.PickAsync(options);
            try {
                
                if (fileResult != null) {
                    string filePath = fileResult.FullPath;
                    string fileName = fileResult.FileName;
                    
                    if (fileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) || fileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) {
                        using var fileStream = await fileResult.OpenReadAsync();
                        using MemoryStream memory = new();
                        await fileStream.CopyToAsync(memory);
                        byte[] data = memory.ToArray();
                        Image img = new Image()
                        {
                            Source = ImageSource.FromStream(() => new MemoryStream(data))
                        };
                        MainLayout.Add(img);

                        
                    }
                }
                else {
                    await DisplayAlertAsync("No File Selected", "You did not select a file.", "OK");
                }
            }
            catch { }
        }

        private async void Button_Audio_Clicked(object sender, EventArgs e) {
            var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                { DevicePlatform.WinUI, new[] { ".mp3", ".ogg", ".flac" } },
                { DevicePlatform.Android, new[] { "audio/mpeg", "audio/ogg", "audio/flac" } }
            });
            PickOptions options = new()
            {
                PickerTitle = "Please select an audio file",
                FileTypes = customFileType
            };
            FileResult? fileResult = await FilePicker.Default.PickAsync(options);
            try {
                if (fileResult != null) {
                    string filePath = fileResult.FullPath;
                    string fileName = fileResult.FileName;
                    var fileStream = await fileResult.OpenReadAsync();

                    if (fileName.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase) || fileName.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)) {
                        await DisplayAlertAsync("Audio File Selected", $"File Path: {filePath}\nFile Name: {fileName}", "OK");
                    }
                }
                else {
                    await DisplayAlertAsync("No File Selected", "You did not select a file.", "OK");
                }
            }
            catch { }
        }
    }
}
