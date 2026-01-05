using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CheckPrintMaui.Service
{
     public class FilePrinter
    {
        public async Task PrintAsync(string filePath)
        {

            await Launcher.OpenAsync(new OpenFileRequest
            {
                File = new ReadOnlyFile(filePath)
            });

        }
    }
}
