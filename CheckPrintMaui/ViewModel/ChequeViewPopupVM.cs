using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using CheckPrintMaui.Models;
using CheckPrintMaui.Service;

namespace CheckPrintMaui.ViewModel
{
     public class ChequeViewPopupVM : INotifyPropertyChanged
    {

        public CheckModel SelectedCheck { get; set; }
        private readonly CheckLayoutService _checkLayoutService;

        private CheckLayoutDataModel _checkLayout;
        public CheckLayoutDataModel CheckLayout
        {
            get => _checkLayout; 
            set
            {
                _checkLayout = value;
                OnPropertyChanged();
            }
        }



        public ChequeViewPopupVM(CheckModel check,CheckLayoutService checkLayoutService)
        {
            SelectedCheck = check;
            _checkLayoutService = checkLayoutService;
        }



        public async Task LoadBankLayoutAsync()
        {
            if (SelectedCheck == null || string.IsNullOrEmpty(SelectedCheck.BankName))
                return;

            var result = await _checkLayoutService.GetLayout(SelectedCheck.BankName);
            if (result.Success && result.Data != null)
            {
                CheckLayout = result.Data; 
            }
        }





        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



    }
}
