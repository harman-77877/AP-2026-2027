# ADVANCED PROGRAMMING ASSIGNMENT 2026-27
- A C# console application made for **CET2007 Advanced Programming (Scenario 2)**
- It will load login records from a JSON file and checks them with security rules and shows a report that explains why each user or IP address was flagged.

# 1. Purpose of the System

- This system will give login security report and spot suspicious login activity such as password guessing or attack from one computer/user.
- There are three list of login attempt security rules and looks for three signs :

| Rule | What is looks for | Why it tells |
| **Repeated Failed Logins** | A user with **3 or more** failed logins | Someone might have been trying to guess the password|
| **Success After Failures** | A **successful** login after **3 or more** failures | The password might have been guesses correctly|
| **High Volume IP** | Any IP address with **10 or more login attempts** | A computer might have been trying to attack in the system|

Each alert have a severity level which could be **Medium or High** along with reason why, so the user know why it was raised.

# 2. Features

- It loads from login data from a JSON file ("login_data.json" by default)
- It checks each records and skip the bad ones but gives a warning for each which could be missing d ata, invalid IP address or unknown results.
- Analyse the data with the three security rules.
- Search by **username** or **IP address**(linear search)
- Sort by **username**, **date/time**, or users by **number of failed logins** (bubble sort)
- Full **security report** with total and reason of each alert..
- Everything done by the program is written in **TXT log file**
- Errors such as a missing file or malformed JSON ate handles without crashing.

# 3. How to run it

## Menu in program
1. Load Login Date(JSON)
2. Analyse login activity
3. Search login attempts
4. Sort login data
5. View security report
6. View all login attempts
0. Exit

## Date Format
Ecah rceord in "login_date.json" loooks like this:

{"Username": "alice", "DateTime": "2026-11-01 09:15:00", "IpAddress": "192.168.1.10", "Result": "FAILED"}

A records is **skipped** if :
- the usernsmr, date/time, IP saddress or result is missing
- the date/time cannot be read
- the IP address is a 4 number between 0 to 2555( for ex 198.10.1.1)
- the result will be only **SUCCESS or FAILED**

- The file contains few invalid records on purpose to make sure that the validation works.
  
## Program structure

|Class| What it does|
| Program | Starts the program and runs 'LoginManager' |
| LoginManager | Main menu connects the user to all other classes.
| FileManager | This class loads the JSON and checks each record |
| LoginAttempts | It checks login attempts. Each login attempt have (username, date/time, IP address, result) |
|SecurityAlerts | This gives alert raised by a rule |
|ISecurityRules | It is an interface that each rule follows |
|Analyzer | This is an abstract parent class with code shared by all rules |
|RepeatFailuresRule |Rule class : Checks 3 or more login attempts by user |
|SuccessAfterFailuresRule | Rule class: Checks user that success after 3 or more failures. |
|HighVolumeIpRule | Rule class : Checks login attempts made by an IP address more than 10 times. |
|SecurityAnalyzers | This creates the rules (factory) and runs them all. |
|SearchManager | Does linear search by username, date or failed logins. |
|SortManager |  bubble sort by username, date or failed logins |
| Logger | Writes events to teh TXT log fike (singleton) |

## Design Choices

### Object - Oriented Programming
- **Encapsulation:** fields such as "name" and "description" in "Analyzer" are private and "Limit" has a *private set* , so other classes can read values but cant change them
- **Inheritance:**  the three rules classes inherits from **Analyzer**, so "GetName", "GetDescription", "Limit" and "GroupByUser" are written once and reused.
- **Abstraction** "Analyzer" is an abstract class and "ISecurityRules" is an Interface. They say what a rule must do.
- **Polymorphism** Each rule ovverides "Evaluate" with its own check. "SecurityAnalyzer" calls "Evaluate" on every rule.

  ## Design patterns
  - **Factory pattern** : "SecurityAnalyezer.CreateRule" creates the right rule from its name, so all rule creation is in one place.
  - **Singleton pattern** : "Logger" the constructor is private and "Logger.Instance always gives back the same object , so the program is written in right order in log file.
 
  ## Generic and collections
  - "FileManager.LoadFromJson<T> is a generic method that can load a list of any type from JSON.
  - "List<T> stores attempts and alerts. Whereas, "Dictionary<string>" groupd attempts and failed counts by username.
 
  ## Searching and Sorting
  - **Linear Search** is used as the data is not sorted and file is small. So each login attempt could be checked one by one which is simple and quick enough.
  - **Bubble sort** is used because it is easy to follow and works well on small data. Sorting is don e on a copy of a list so the original list is still kept.
 
  ## Error Handling and Validation
  - "Try/catch" have the loading for "FileNotFoundException", "JsonException", and "IOException", so a bad file shows a message or warning rather than crashing.
  - "Run()" also has "catch" so any unexpected error is shown and logged.
  - "ArguementException" is used for an invalid rule limit or an unknown rule name.
 
  - Every record is validataed before it is used, and skipped records shows warnings.
 
    ## XML documentation
    - XML documentation comments which involves "summary" and "remarks" are added in the code for explanation. It is involved in every class and it main methods.
   
    ## Testing
    Unit tests were written with **MSTest**. They cover:
    - loading a valid file, a missing file and malformed JSON.
    - skipping invalid records
    - IP address validation
    - each of three security rules
    - the factory method
    - searching and sorting
   
    Bugs that were found while testing were fixed using debugging which had breakpoints and the Locals window.




