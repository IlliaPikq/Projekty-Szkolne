using System.Collections.ObjectModel;
using System.Windows.Input;
using System.ComponentModel;

namespace skojarzenia
{
    public partial class MainPage : ContentPage
    {
        private int score = 0;
        public int Score
        {
            get => score;
            set
            {
                score = value;
                OnPropertyChanged(nameof(Score));
            }
        }

        private readonly Dictionary<string, string> wordImagePairs = new()
        {
            { "cat", "cat.png" },
            { "dog", "dog.png" },
            { "car", "car.png" },
            { "tree", "tree.png" },
            { "sun", "sun.png" },
            { "book", "book.png" },
            { "phone", "phone.png" },
            { "computer", "computer.png" },
            { "bicycle", "bicycle.png" },
            { "house", "house.png" }
        };

        public ObservableCollection<WordItem> Words { get; set; }
        public ObservableCollection<ImageItem> Images { get; set; }

        private WordItem selectedWord;
        private ImageItem selectedImage;

        public ICommand WordSelectedCommand { get; private set; }
        public ICommand ImageSelectedCommand { get; private set; }
        public ICommand RerollCommand { get; private set; }

        private readonly Random random = new();

        public MainPage()
        {
            InitializeComponent();
            Words = new ObservableCollection<WordItem>();
            Images = new ObservableCollection<ImageItem>();

            WordSelectedCommand = new Command<WordItem>(OnWordSelected);
            ImageSelectedCommand = new Command<ImageItem>(OnImageSelected);
            RerollCommand = new Command(RerollItems);

            InitializeGame();
            BindingContext = this;
        }

        private void InitializeGame()
        {
            RerollItems();
        }

        private void RerollItems()
        {
            Words.Clear();
            Images.Clear();

            var allWords = wordImagePairs.Keys.ToList();
            var allImages = wordImagePairs.Values.ToList();

            // Shuffle both lists independently
            for (int i = allWords.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (allWords[i], allWords[j]) = (allWords[j], allWords[i]);
            }

            for (int i = allImages.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (allImages[i], allImages[j]) = (allImages[j], allImages[i]);
            }

            // Take first 5 items from each shuffled list
            for (int i = 0; i < 5; i++)
            {
                Words.Add(new WordItem { Text = allWords[i], IsSelected = false });
                Images.Add(new ImageItem { ImagePath = allImages[i], IsSelected = false });
            }

            // Reset any previous selection
            selectedWord = null;
            selectedImage = null;
        }

        private void OnWordSelected(WordItem word)
        {
            // Deselect previously selected word if different
            if (selectedWord != null && selectedWord != word)
            {
                selectedWord.IsSelected = false;
            }

            word.IsSelected = !word.IsSelected;
            selectedWord = word.IsSelected ? word : null;
            
            CheckMatch();
        }

        private void OnImageSelected(ImageItem image)
        {
            // Deselect previously selected image if different
            if (selectedImage != null && selectedImage != image)
            {
                selectedImage.IsSelected = false;
            }

            image.IsSelected = !image.IsSelected;
            selectedImage = image.IsSelected ? image : null;
            
            CheckMatch();
        }

        private void CheckMatch()
        {
            if (selectedWord == null || selectedImage == null)
                return;

            if (wordImagePairs[selectedWord.Text] == selectedImage.ImagePath)
            {
                // Match found
                Score++;
                
                // Remove matched items
                Words.Remove(selectedWord);
                Images.Remove(selectedImage);

                // Add new random items from remaining items
                var availableWords = wordImagePairs.Keys.Except(Words.Select(w => w.Text)).ToList();
                var availableImages = wordImagePairs.Values.Except(Images.Select(i => i.ImagePath)).ToList();

                if (availableWords.Any() && availableImages.Any())
                {
                    Words.Add(new WordItem { 
                        Text = availableWords[random.Next(availableWords.Count)], 
                        IsSelected = false 
                    });
                    Images.Add(new ImageItem { 
                        ImagePath = availableImages[random.Next(availableImages.Count)], 
                        IsSelected = false 
                    });
                }
            }

            // Reset selection
            if (selectedWord != null) selectedWord.IsSelected = false;
            if (selectedImage != null) selectedImage.IsSelected = false;
            selectedWord = null;
            selectedImage = null;
        }
    }

    public class WordItem : INotifyPropertyChanged
    {
        public string Text { get; set; }
        
        private bool isSelected;
        public bool IsSelected
        {
            get => isSelected;
            set
            {
                if (isSelected != value)
                {
                    isSelected = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    public class ImageItem : INotifyPropertyChanged
    {
        public string ImagePath { get; set; }
        
        private bool isSelected;
        public bool IsSelected
        {
            get => isSelected;
            set
            {
                if (isSelected != value)
                {
                    isSelected = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
