using tapp;
namespace tapp.Repositories; 


public class PrintTimeEntryRepository: ITimeEntryRepository
{
   public async Task Save(TimeEntry entry)
   {
       var (from, to) = entry;
       Console.WriteLine("from: {0} to: {1}", from, to);
       await Task.CompletedTask;
   } 

}
