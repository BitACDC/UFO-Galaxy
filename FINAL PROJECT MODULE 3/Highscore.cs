using Android.App;
using Android.Content;
using Android.OS;
using Android.Widget;
using System.Collections.Generic;

namespace FINAL_PROJECT_MODULE_3
{
    [Activity(Label = "Highscore", MainLauncher = false, Theme = "@style/Theme.AppCompat.Light")]
    public class HighscoreActivity : Activity
    {
        private ListView highscoreListView;
        private List<KeyValuePair<string, int>> highscores;
        private Button exitButton;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.Highscore);

            highscoreListView = FindViewById<ListView>(Resource.Id.highscoreListView);
            //exitButton = FindViewById<Button>(Resource.Id.exitButton);
            //exitButton.Click += ExitButton_Click;

            LoadHighscores();
            DisplayHighscores();
        }

        private void LoadHighscores()
        {
            highscores = HighscoreManager.LoadHighscores();
        }


        private void DisplayHighscores()
        {
            highscores.Sort((a, b) => b.Value.CompareTo(a.Value)); 

            var highscoreAdapter = new ArrayAdapter<string>(this, Android.Resource.Layout.SimpleListItem1, highscores.ConvertAll(h => $"{h.Key}: {h.Value}"));
            highscoreListView.Adapter = highscoreAdapter;
        }

        //private void ExitButton_Click(object sender, System.EventArgs e)
        //{
        //    Intent intent = new Intent(this, typeof(TitleScreenActivity));
        //    StartActivity(intent);
        //    Finish();
        //}
    }
}
