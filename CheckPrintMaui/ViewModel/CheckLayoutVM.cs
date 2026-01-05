using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using CheckPrintMaui.Models;
using CheckPrintMaui.Service;

namespace CheckPrintMaui.ViewModel
{
    // INotifyPropertyChanged  --->    When data changes, the UI updates automatically.
    public class CheckLayoutVM : INotifyPropertyChanged
    {

        private int _payeeFontSize = 12;
        public int PayeeFontSize
        {
            get => _payeeFontSize;
            set { _payeeFontSize = value; OnPropertyChanged(); }
        }

        private int _dateFontSize = 12;
        public int DateFontSize
        {
            get => _dateFontSize;
            set { _dateFontSize = value; OnPropertyChanged(); }
        }

        private int _amountFontSize = 12;
        public int AmountFontSize
        {
            get => _amountFontSize;
            set { _amountFontSize = value; OnPropertyChanged(); }
        }

        private int _wordsFontSize = 12;
        public int WordsFontSize
        {
            get => _wordsFontSize;
            set { _wordsFontSize = value; OnPropertyChanged(); }
        }

        private int _memoFontSize = 16;
        public int MemoFontSize
        {
            get => _memoFontSize;
            set { _memoFontSize = value; OnPropertyChanged(); }
        }




        private Rect _nameBounds = new(0.15, 0.20, -1, -1);
        public Rect NameBounds
        {
            get => _nameBounds;
            set { _nameBounds = value; OnPropertyChanged(); }
        }

        private Rect _dateBounds = new(0.70, 0.15, -1, -1);
        public Rect DateBounds
        {
            get => _dateBounds;
            set { _dateBounds = value; OnPropertyChanged(); }
        }

        private Rect _amountBounds = new(0.70, 0.33, -1, -1);
        public Rect AmountBounds
        {
            get => _amountBounds;
            set { _amountBounds = value; OnPropertyChanged(); }
        }

        private Rect _wordsBounds = new(0.40, 0.48, -1, -1);
        public Rect WordsBounds
        {
            get => _wordsBounds;
            set { _wordsBounds = value; OnPropertyChanged(); }
        }

        private Rect _memoBounds = new(0.25, 0.65, -1, -1);
        public Rect MemoBounds
        {
            get => _memoBounds;
            set { _memoBounds = value; OnPropertyChanged(); }
        }










        private readonly CheckLayoutService _checkLayoutService;
        public ObservableCollection<CheckLayoutDataModel> Layout = new ObservableCollection<CheckLayoutDataModel>();
        //public CheckLayoutDataModel? SelectedLayout { get; set; }


        public async Task SaveLayout(CheckLayoutDataModel data)
        {
            try
            {
                var response = await _checkLayoutService.SaveLayout(data);
                if (response.Success && response.Data != null)
                    Layout.Add(response.Data);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error saving layout: " + ex.Message);
            }
        }



        public void ApplyLayout(CheckLayoutDataModel layout)
        {
            if (layout == null) return;

            NameBounds = new Rect(layout.NameX, layout.NameY, -1, -1);
            PayeeFontSize = layout.NameFontSize;

            DateBounds = new Rect(layout.DateX, layout.DateY, -1, -1);
            DateFontSize = layout.DateFontSize;

            AmountBounds = new Rect(layout.AmountX, layout.AmountY, -1, -1);
            AmountFontSize = layout.AmountFontSize;

            WordsBounds = new Rect(layout.AmountInWordX, layout.AmountInWordY, -1, -1);
            WordsFontSize = layout.AmountInWordFontSize;

            MemoBounds = new Rect(layout.MemoX, layout.MemoY, -1, -1);
            MemoFontSize = layout.MemoFontSize;
        }












        // ----------------------------------------------------------------------------------------------------------------------------------------------

        public async Task AddBank(BankModel data)
        {
            try
            {
                var response = await _checkLayoutService.AddBank(data);
                if (response.Success && response.Data != null)
                    Banks.Add(response.Data);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding bank: " + ex.Message);
            }
        }



        public ObservableCollection<BankModel> Banks { get; set; } = new();
 

        private BankModel _selectedBank;

        public CheckLayoutVM(CheckLayoutService checkLayoutService)
        {
            _checkLayoutService = checkLayoutService;
        }

        public BankModel SelectedBank
        {
            get => _selectedBank;
            set
            {
                if (_selectedBank != value)
                {
                    _selectedBank = value;
                    OnPropertyChanged();

                    // Load layout for selected bank
                    _ = LoadLayoutForSelectedBank(_selectedBank);
                    UpdateChequeBackground(_selectedBank);
                }
            }
        }




        // Select Background Image
        private string _chequeBackgroundImage;
        public string ChequeBackgroundImage
        {
            get => _chequeBackgroundImage;
            set
            {
                _chequeBackgroundImage = value;
                OnPropertyChanged();
            }
        }

        private void UpdateChequeBackground(BankModel SelectedBank)
        {
            if (SelectedBank == null)
            {
                ChequeBackgroundImage = null;
                return;
            }
            ChequeBackgroundImage = SelectedBank.BankName switch
            {
                "NRB" => "Cheque/nrb.jpg",
                "NIMB" => "Cheque/nimb.webp", 
                "NIC Asia" => "Cheque/test.jpg",
                "Test" => "Cheque/test.jpg",
                _ => null
            };
        }




        public async Task LoadBanksAsync()
        {
            Banks.Clear();

            var response = await _checkLayoutService.GetAllBanks();
            if (response?.Data == null) return;

            foreach (var bank in response.Data)
            {
                Banks.Add(bank);
            }
          
            //OnPropertyChanged(nameof(Banks)); 
        }




        public async Task LoadLayoutForSelectedBank(BankModel bank)
        {
            if (bank == null) return;

            var layout = await _checkLayoutService.GetLayout(bank.BankName);
            ApplyLayout(layout.Data);
        }







        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }




    }
}
