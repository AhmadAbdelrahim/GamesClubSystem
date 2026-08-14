using GamesClubShared.Interfaces.Services;
using GamesClubShared.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub.Services
{
    /// <summary>
    /// يعرض frmPrintPreview (UI)
    /// </summary>
    public class PrintPreviewService : IPrintPreviewService
    {
        public void Show(GenericPrinter printer)
        {
            using var frm = new frmPrintPreview(printer);

            frm.ShowDialog();
        }
    }
}
