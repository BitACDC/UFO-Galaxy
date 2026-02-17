using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using Xamarin.Essentials;

namespace FINAL_PROJECT_MODULE_3
{
    public class HighscoreManager
    {
        private const string HighscoreFileName = "highscores.xml";

        private static string GetFilePath()
        {
          
            return Path.Combine(FileSystem.AppDataDirectory, HighscoreFileName);
        }

        public static void SaveHighscore(int score, string playerName)
        {
            string filePath = GetFilePath();
            XmlDocument doc = new XmlDocument();

            if (File.Exists(filePath))
            {
                doc.Load(filePath);
            }
            else
            {
              
                XmlElement root = doc.CreateElement("Highscores");
                doc.AppendChild(root);
            }

            var rootElement = doc.DocumentElement;

          
            XmlElement scoreElement = doc.CreateElement("Score");

            XmlElement nameElement = doc.CreateElement("Name");
            nameElement.InnerText = playerName;
            scoreElement.AppendChild(nameElement);

            XmlElement scoreValueElement = doc.CreateElement("ScoreValue");
            scoreValueElement.InnerText = score.ToString();
            scoreElement.AppendChild(scoreValueElement);

            rootElement.AppendChild(scoreElement);

            
            var scores = new List<XmlElement>();
            foreach (XmlElement scoreElem in rootElement.GetElementsByTagName("Score"))
            {
                scores.Add(scoreElem);
            }

            scores.Sort((a, b) => int.Parse(b["ScoreValue"].InnerText).CompareTo(int.Parse(a["ScoreValue"].InnerText)));

            
            rootElement.RemoveAll();

           
            foreach (var scoreElem in scores.Take(10))
            {
                rootElement.AppendChild(scoreElem);
            }

            doc.Save(filePath);
        }

        public static List<KeyValuePair<string, int>> LoadHighscores()
        {
            var highscores = new List<KeyValuePair<string, int>>();
            string filePath = GetFilePath();

            if (File.Exists(filePath))
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(filePath);

                var scores = doc.DocumentElement.GetElementsByTagName("Score");
                foreach (XmlElement scoreElement in scores)
                {
                    string name = scoreElement["Name"].InnerText;
                    int scoreValue = int.Parse(scoreElement["ScoreValue"].InnerText);
                    highscores.Add(new KeyValuePair<string, int>(name, scoreValue));
                }
            }

            return highscores;
        }
    }
}
