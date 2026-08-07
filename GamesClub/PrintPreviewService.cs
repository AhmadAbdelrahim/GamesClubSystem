using GamesClubShared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesClub
{
    public class PrintPreviewService : IPrintPreviewService
    {
        public void Show(GenericPrinter printer)
        {
            using var frm = new frmPrintPreview(printer);

            frm.ShowDialog();
        }
    }
}
