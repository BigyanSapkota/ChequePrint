using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CheckPrintMaui.Models;
using CheckPrintMaui.Service;

namespace CheckPrintMaui.ViewModel
{
     public class PayeeVM : INotifyPropertyChanged
    {
        private readonly PayeeService _service;

        public PayeeModel _selectedPayee;

        public ObservableCollection<PayeeModel> Payees { get; set; } = new ObservableCollection<PayeeModel>();

        public PayeeModel SelectedPayee
        {
            get => _selectedPayee;
            set
            {
                if (_selectedPayee != value)
                {
                    _selectedPayee = value;
                    OnPropertyChanged();
                }
            }
        }




        public ICommand SoftDeletePayeeCommand { get; set; }
        public ICommand UpdatePayeeCommand { get; set; }

        public PayeeVM(PayeeService service)
        {
            _service = service;

            _ = LoadPayees();
            SoftDeletePayeeCommand = new Command<PayeeModel>(async (payee) =>
            {
                await SoftDeletePayeeAsync(payee);
            });
            UpdatePayeeCommand = new Command<PayeeModel>(async (payee) =>
            {
                if (payee == null) return;

                await Shell.Current.GoToAsync(
                 ("//AddPayee"), new Dictionary<string, object>
                 {
                     { "SelectedPayee", payee }
                 });

            });

        }




        public async Task LoadPayees()
        {
            var response = await _service.GetAllPayee();

            if (response.Success)
            {
                Payees.Clear();
                foreach (var item in response.Data)
                    Payees.Add(item);
            }
        }



        public async Task AddPayee(PayeeModel model)
        {
            if (SelectedPayee.Id != Guid.Empty)
            {
                model.Id = SelectedPayee.Id;
            }

            var response = await _service.AddPayee(model);
            if (response.Success && response.Data != null)
                Payees.Add(response.Data);
        }





        private async Task SoftDeletePayeeAsync(PayeeModel payee)
        {
            if (payee == null)
                return;

            Guid payeeId = payee.Id;
            var response = await _service.SoftDeletePayee(payeeId);

            if (response.Success)
            {
                Payees.Remove(payee);
            }
        }






        public event PropertyChangedEventHandler? PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
