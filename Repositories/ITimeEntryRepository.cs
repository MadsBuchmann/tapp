namespace tapp.Repositories; 

public interface ITimeEntryRepository
{
    /// Saves a specific 
    Task Save(TimeEntry entry); 
}

