# Conda AI: <Themenname oder Fancy-Projekttitel>

* Team Members:
	1. Mika Hennig
	2. Felix Merkel
	3. Levy Nkeneng
	4. Lynce Talla
* Team: Team Anaconda
* Semester: 3

Conda AI is a project that aims to provide a user-friendly To-Do list application with AI
capabilities to improve the overview of tasks and their completion. The application is built using .Net Maui and
utilizes the MVVM pattern for a clean separation of code.

<img src="img/conda.jpeg" alt="Project Logo" width="408">

## Installation Instructions

1. Ensure you have the .NET MAUI workload installed in Visual Studio. If not, you can install it via the Visual Studio Installer.
2. Go to the [GitLab repository](https://gitlab.rz.htw-berlin.de/programmierprojekt/sose2025/team-anaconda) and clone it.  
	`git clone https://gitlab.rz.htw-berlin.de/programmierprojekt/sose2025/team-anaconda`  
	`cd team-anaconda`

1. Get yourself an OpenAI API key from [OpenAI](https://platform.openai.com/api-keys) and SyncFusion Key from [SyncFusion](https://www.syncfusion.com/). Then OpenAI Key is necessary to use the ChatPage!
1. Copy the .env.example file to .env and fill the written environments variables with your corresponding keys.  
	`cp .env.example .env`

3. Open the project in Visual Studio 2022 or later (all dependencies should be automatically restored)
4. Build the project and enjoy the application!

## Software Usage

Conda AI does not require any additional software to run. The database will be created automatically on the first run and 
the user will be able to enter his name upon first start.  
Should there be any issues with the database, when updating the application for example, the user should delete the database file (CondaAIDatabase.db) and the application will recreate it on the next start.
Also, if the user needs to change its name, he should delete the file CondaAIUser.json and restart the application. He will then be prompted to the onboarding page where he will be asked to enter his name again.

The location of both files is the AppData directory which corresponds to "C:\Users\\${User}\AppData\Local\Tests\Tests\Data"

Inside the application, user will be arriving at the main page,
where they can see the six closest tasks to their deadline. The user can add a new task, edit an existing one by clicking the button
next to it or switch the page to:
- Chat: where the user can interact with the AI to create new tasks or edit existing ones. There is a discussions system so that, the user can have messages group for scoped content. Plus, it reduces the input amount sent to the OpenAI API.
- Calendar: where the user can see all tasks in a calendar view

- To-Do: where the user can see all tasks in a sortable list view
- Settings: where the user can adjust some settings


## Software Architecture

### Basic Explanation
The Conda AI application is built using the MVVM (Model-View-ViewModel) pattern, which allows for a clean separation of concerns
and makes the codebase more maintainable. The application consists of the following components:

<img src="img/basicArchitecture.png" alt="Software Architecture" width="600">  

**View:** The interface of the application, which is built using .NET XAML and binds to the ViewModel.  


**ViewModel:** the logic of the application, which handles user input, updates the View, wraps models and provides data from the api
and the database service.

**Models:** the data structures used in the application, which represent the tasks and their properties. 

**Services:** the classes that handle the interaction with the database and the AI API.

### Example of MVVM Pattern

To better understand the MVVM pattern, let's take a look at an example of how the application handles tasks:  
Situation: _the user adds a new task via the To-Do page_

<img src="img/addTask.png" alt="MVVM Example" width="600">>

1. **TaskListPage -> TaskListViewModel:** The User presses the "Add Task" button, which triggers a command in the ViewModel
1. **TaskListViewModel -> TaskModelPage:** Because of how the AppShell in Maui works, the ViewModel calls the TaskListPage and hands over an empty
TaskModel 
1. **TaskModelPage -> TaskViewModel:** The Page hands over the TaskModel ID to the TaskViewModel and calls the LoadTaskCommand
1. **TaskViewModel -> DatabaseService:** The TaskViewModel calls the DatabaseService to load the task with the given ID or create a new one if the ID is zero

## Met Requirements

Lets see which requirements we have met:

| Requirement | Description | Is met? | Why / Why not? |
|-------------|-------------|---------|----------------|
| OS Compatibility | The application should run on Windows, Android, IOS and Mac | Yes | The application is built using .NET MAUI, which supports all four platforms |
| Language | We wanted to use C# and XAML | Yes | The application is built using C# and XAML |
| Chatting-time | The AI response time should be less than 7 second | Yes | The OpenAI Key decreased the response time drastically|
| Chatting-Cost | The cost of AI usage is the user's responsability | Yes | The Chat depends on the user's own API Key |
| Internet Connection | The application should work without an internet connection except the chat function which needs a connection with OpenAI API | Yes | The application can run without an internet connection, but the AI features will not work  |
| Database | The application should use a database to store tasks | Yes | The application uses SQLite to store tasks |
| Push Notifications | The application should support push notifications | No | Testing with a mobile device turned out to be complicated and time was running out|
