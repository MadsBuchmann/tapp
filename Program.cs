// See https://aka.ms/new-console-template for more information
using System.CommandLine;
using System.Globalization;
using tapp.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace tapp; 

class Program 
{
    static int Main(string[] args)
    {

	// Setup Dependency Injection
	ServiceCollection services = new();
	services.AddSingleton<ITimeEntryRepository, PrintTimeEntryRepository>();
	var serviceProvider = services.BuildServiceProvider();


	/* 
	 * Configure command hiearchy
	 * */
	RootCommand rootCommand = new("Time Aggregation Program (tapp) is a tool for registering time entries directly from the safety of your command line and aggregating them into reports. No clunky cli's. No subscriptions. Just you and your terminal in great harmony.");

	// Add Command
	Command addCommand = new("add", "Add a time registration entry");
	Argument<string> fromArgument = new("from"){
	    Description = "When the time entry should start from as hh:mm:sss."
	};
	Argument<string> toArgument = new("to"){
	    Description = "When the time entry should end as hh:mm:ss."
	};
	addCommand.Arguments.Add(fromArgument);
	addCommand.Arguments.Add(toArgument);
	rootCommand.Subcommands.Add(addCommand);


	/* 
	 * Setup actions for different commands
	 */
	addCommand.SetAction(async parseResult => {
		// Parse results to a timeEntry
		string from = parseResult.GetValue(fromArgument);
		string to = parseResult.GetValue(toArgument); 
		TimeEntry timeEntry = new TimeEntry(from, to); 

		// Save to repository
		var repository = serviceProvider.GetRequiredService<ITimeEntryRepository>();
		await repository.Save(timeEntry); 
	});

	// Setup services

	return rootCommand.Parse(args).Invoke();
    }

}

public class TimeEntry {
    public DateTime from; 
    public DateTime to;
    static public string ExpectedTimestampFormat = "HH:mm";

    public TimeEntry(string from, string to)
    {
	this.from = DateTime.ParseExact(from, ExpectedTimestampFormat, CultureInfo.InvariantCulture);
	this.to = DateTime.ParseExact(to, ExpectedTimestampFormat, CultureInfo.InvariantCulture);
    }

       public void Deconstruct(out DateTime from, out DateTime to)
       {
	   from = this.from; 
	   to = this.to;
       }

}


