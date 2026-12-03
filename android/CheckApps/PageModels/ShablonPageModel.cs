using System.Collections.ObjectModel;
using CheckApps.Models;
namespace CheckApps.PageModel 
{

    public class ShablonPageModel:BaseViewModel
    {
        public ObservableCollection<ShablonColumn> PageModel { get; } = new()
        {
            new ShablonColumn { IsSelected = false }
        };
    }

}