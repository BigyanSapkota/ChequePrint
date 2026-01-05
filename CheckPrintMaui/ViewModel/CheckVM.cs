using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using CheckPrintMaui.Models;
using CheckPrintMaui.Pages;
using CheckPrintMaui.Service;
using static SQLite.SQLite3;

namespace CheckPrintMaui.ViewModel
{
    public class CheckVM : INotifyPropertyChanged
    {



        private readonly CheckService _checkService;

        private ObservableCollection<CheckModel> _checkData;
        public ObservableCollection<CheckModel> CheckData
        {
            get => _checkData;
            set
            {
                _checkData = value;
                OnPropertyChanged();
            }
        }


        private CheckModel _selectedCheck;
        public CheckModel SelectedCheck
        {
            get => _selectedCheck;
            set
            {
                _selectedCheck = value;
                OnPropertyChanged();
            }
        }






        public ICommand SoftDeleteCheckCommand { get; }
        public ICommand UpdateCheckCommand { get; }
        public CheckVM(CheckService checkService)
        {
            _checkService = checkService;
            CheckData = new ObservableCollection<CheckModel>();
            SoftDeleteCheckCommand = new Command<CheckModel>(async (check) =>
            {
                await SoftDeleteCheckAsync(check);
            });

            UpdateCheckCommand = new Command<CheckModel>(async (check) =>
            {
                if (check == null) return;

                await Shell.Current.GoToAsync(
                 ("//AddCheck"), new Dictionary<string, object>
                 {
                     { "SelectedCheck", check }
                 });

            });

            SelectedFileName = "No file chosen";
            CanUpload = false;
            PickFileCommand = new Command(async () => await PickFile());
            UploadFileCommand = new Command(async () => await UploadFile(), () => CanUpload);
        }




        private async Task SoftDeleteCheckAsync(CheckModel check)
        {
            if (check == null)
                return;

             Guid checkId = check.Id.Value;
            var response = await _checkService.SoftDeleteCheck(checkId);

            if (response.Success)
            {
                CheckData.Remove(check);
            }
        }


        public void LoadCheckForUpdate(CheckModel data)
        {
            if (data == null) return;

              SelectedCheck = new CheckModel
            {
                Id = data.Id,                
                PayeeName = data.PayeeName,
                BankName = data.BankName,
                Amount = data.Amount,
                Date = data.Date,
                Memo = data.Memo
            };
;

            //PayeeVM.SelectedPayee = PayeeVM.Payees.FirstOrDefault(p => p.Id == data.PayeeId);
            //SelectedBank = CheckLayoutVM.Banks.FirstOrDefault(b => b.Id == data.BankId);

            OnPropertyChanged(nameof(Check));
        }








        public async Task SaveCheck(CheckModel model)
        {
            if(SelectedCheck != null && SelectedCheck.Id  != Guid.Empty)
            {
                model.Id = SelectedCheck.Id;
            }
            try
            {
                var data = await _checkService.SaveCheck(model);
                if (data.Success && data.Data != null)
                    CheckData.Add(data.Data);
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error while Saving Check :" + ex.Message);
            }
        }


       



        public async Task LoadChecks()
        {
            var response = await _checkService.GetAllChecks();
            if (response.Success)
            {
                CheckData.Clear();
                foreach (var item in response.Data)
                    CheckData.Add(item);
            }
        }






        public ICommand PickFileCommand { get; }
        public ICommand UploadFileCommand { get; }

        private FileResult _selectedFile;
        private string _selectedFileName;
        private bool _canUpload;
        public FileResult SelectedFile
        {
            get => _selectedFile;
            set
            {
                _selectedFile = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedFileName));
                //OnPropertyChanged(nameof(CanUpload));
                CanUpload = _selectedFile != null;
                ((Command)UploadFileCommand).ChangeCanExecute();
            }
        }


        public string SelectedFileName
        {
            get => _selectedFileName;
            set
            {
                _selectedFileName = value;
                OnPropertyChanged();
            }
        }

        public bool CanUpload
        {
            get => _canUpload;
            set
            {
                if (_canUpload != value)
                {
                    _canUpload = value;
                    OnPropertyChanged();

                    ((Command)UploadFileCommand)?.ChangeCanExecute();
                }
            }
        }



        public async Task PickFile()
        {
            var fileResult = new FilePickerFileType(
                new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                {DevicePlatform.WinUI,new[]{".csv",".xls",".xlsx"} }
                });
            var options = new PickOptions
            {
                FileTypes = fileResult,
                PickerTitle = "Please select a CSV or Excel file"
            };
            var selectedFile = await FilePicker.Default.PickAsync(options);
            if (selectedFile != null)
            {
                SelectedFile = selectedFile;
                SelectedFileName = selectedFile.FileName;
                CanUpload = true;
            }
        }


        private async Task UploadFile()
        {
            if (SelectedFile == null)
                return;

            var success = await _checkService.ImportChecksFromFile(SelectedFile);
            if (success)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Success",
                    "File uploaded successfully",
                    "OK");

                
                SelectedFile = null;
                SelectedFileName = "No file chosen";
                CanUpload = false;
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Error",
                    "File upload failed",
                    "OK");
            }

        }







        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string name = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }


    }
}
