using System;
using System.Collections.Generic;
using System.Text;

namespace CheckApps.Pages
{
    public partial class ArchivePage
    {
        public ArchivePage()
        {
            InitializeComponent();
            BindingContext = new CheckApps.PageModels.ArchivePageModel();
        }
    }
}
