using Android.App;
using Android.Content;
using Android.OS;
using Android.Widget;
using static FINAL_PROJECT_MODULE_3.MainGame;

namespace FINAL_PROJECT_MODULE_3
{
    [Activity(Label = "UFO Galaxy", MainLauncher = true, Theme = "@style/Theme.AppCompat.Light")]
    public class TitleScreenActivity : Activity
    {
        Button start;
        Button highscore;
        Button exit;
        Button howToPlay;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.TitleScreen);

            start = FindViewById<Button>(Resource.Id.startButton);
            highscore = FindViewById<Button>(Resource.Id.highscoreButton);
            howToPlay = FindViewById<Button>(Resource.Id.howToPlayButton);
            exit = FindViewById<Button>(Resource.Id.exitButton);

            start.Click += (sender, e) =>
            {
                var intent = new Intent(this, typeof(MainGame));
                StartActivity(intent);
            };

            highscore.Click += (sender, e) =>
            {
                var intent = new Intent(this, typeof(HighscoreActivity));
                StartActivity(intent);
            };

            howToPlay.Click += (sender, e) =>
            {
                var intent = new Intent(this, typeof(HowToPlayActivity));
                StartActivity(intent);
            };

            exit.Click += (sender, e) =>
            {
                FinishAffinity(); 
            };
        }
    }
}


