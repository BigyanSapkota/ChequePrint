namespace CheckPrintMaui.Pages;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }
        // Font sizes for each field
        public double PayeeFontSize { get; set; } = 16;
        public double DateFontSize { get; set; } = 16;
        public double AmountFontSize { get; set; } = 16;
        public double WordsFontSize { get; set; } = 16;
        public double MemoFontSize { get; set; } = 16;


        // Payee
        private void OnIncreasePayeeFont(object sender, EventArgs e) { PayeeFontSize += 2; OnPropertyChanged(nameof(PayeeFontSize)); }
        private void OnDecreasePayeeFont(object sender, EventArgs e) { if (PayeeFontSize > 6) PayeeFontSize -= 2; OnPropertyChanged(nameof(PayeeFontSize)); }

        // Date
        private void OnIncreaseDateFont(object sender, EventArgs e) { DateFontSize += 2; OnPropertyChanged(nameof(DateFontSize)); }
        private void OnDecreaseDateFont(object sender, EventArgs e) { if (DateFontSize > 6) DateFontSize -= 2; OnPropertyChanged(nameof(DateFontSize)); }

        // Amount
        private void OnIncreaseAmountFont(object sender, EventArgs e) { AmountFontSize += 2; OnPropertyChanged(nameof(AmountFontSize)); }
        private void OnDecreaseAmountFont(object sender, EventArgs e) { if (AmountFontSize > 6) AmountFontSize -= 2; OnPropertyChanged(nameof(AmountFontSize)); }

        // Words
        private void OnIncreaseWordsFont(object sender, EventArgs e) { WordsFontSize += 2; OnPropertyChanged(nameof(WordsFontSize)); }
        private void OnDecreaseWordsFont(object sender, EventArgs e) { if (WordsFontSize > 6) WordsFontSize -= 2; OnPropertyChanged(nameof(WordsFontSize)); }

        // Memo
        private void OnIncreaseMemoFont(object sender, EventArgs e) { MemoFontSize += 2; OnPropertyChanged(nameof(MemoFontSize)); }
        private void OnDecreaseMemoFont(object sender, EventArgs e) { if (MemoFontSize > 6) MemoFontSize -= 2; OnPropertyChanged(nameof(MemoFontSize)); }
    }


