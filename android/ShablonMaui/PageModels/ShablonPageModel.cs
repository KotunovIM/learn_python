using ShablonMaui.Config;
using ShablonMaui.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace ShablonMaui.PageModels;

public class ShablonPageModel
{
    public ObservableCollection<ShablonItem> Shablons { get; set; }                 = AppConfig.TestShablons;

    public ObservableCollection<ShablonActionItem> ShablonActionItem { get; set; }  = AppConfig.TestShablonActionItem;
 
    public ObservableCollection<ShablonArchive> ShablonsArchive { get; 
                                                                  set; 
                                                                  }       = AppConfig.TestShablonArhive;//GetShablons(); //CreateShablons();

    
    public void LoadShablons() // Подумай как вставить
    {
        ShablonsArchive.Clear();
        foreach (var item in GetShablons())
            ShablonsArchive.Add(item);

        //ShablonsArchive.Clear(); // Заменить
        //foreach (var item in GetShablons())
        //    ShablonsArchive.Add(item);

        //ShablonsArchive.Clear(); // Заменить
        //foreach (var item in GetShablons())
        //    ShablonsArchive.Add(item);
    }
    private ObservableCollection<ShablonArchive> GetShablonsFromArray() // Убрать static
    {
        return AppConfig.TestShablonArhive;
     }

    private  ObservableCollection<ShablonArchive> GetShablons()
    {
        return AppConfig.UseDatabase ? GetShablonsFromDb() : GetShablonsFromArray();
    }

    private  ObservableCollection<ShablonArchive> GetShablonsFromDb()
    {
         ObservableCollection<ShablonArchive> test = GetShablonsFromArray();
        //  test.Add(new ShablonArchive { ActionName = "Выключить свет", SelectedAt = DateTime.Now });
        return test;
        //return AppConfig.TestShablonArhive;
    }
   
    public ICommand AddCommand { get; }

    public ShablonPageModel()
    {
        
        AddCommand = new Command(async () => await Shell.Current.GoToAsync("add"));
       // LoadShablons();
    }
}
