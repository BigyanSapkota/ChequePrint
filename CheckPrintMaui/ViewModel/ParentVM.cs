using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CheckPrintMaui.Service;

namespace CheckPrintMaui.ViewModel
{
     public class ParentVM
    {
        public CheckLayoutVM CheckLayoutVM { get;  }
        public CheckVM CheckVM { get; }
        public PayeeVM PayeeVM { get; }
        public LoginVM LoginVM { get; }

        public ParentVM()
        {
            var apiService = new ApiService();

            var checkService = new CheckService(apiService);
            CheckVM = new CheckVM(checkService);

            var layoutService = new CheckLayoutService(apiService);
            CheckLayoutVM = new CheckLayoutVM(layoutService);

            var payeeService = new PayeeService(apiService);
            PayeeVM = new PayeeVM(payeeService);

            var authenticateService = new AuthenticateService(apiService);
            LoginVM = new LoginVM(authenticateService);

        }
          
        
    }
}
