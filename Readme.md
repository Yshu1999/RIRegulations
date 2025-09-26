Regulations Search App

What is this app?

This is a web app for searching regulations. You can search by rule type, organization ID, or keyword. It shows a search form when you open it. After searching, it displays a table with results, a filter for status, sortable dates, and expandable details.

Who can use it?

Anyone! You don’t need to know coding—just follow these steps to run it on your computer.

What you need
Computer: Windows, Mac, or Linux.
.NET 8: A free tool from Microsoft. Download and install it from dotnet.microsoft.com/download/dotnet/8.0 (like installing any app).
Web Browser: Chrome, Edge, or Firefox.

How to run the app
Get the app folder:
Download or unzip the project folder (named something like RegulationsMvc).

Open the command window:
Go to the folder in File Explorer (Windows) or Finder (Mac).

Windows: Hold Shift, right-click in the folder, choose “Open PowerShell window here” or “Open command window here”.

Mac/Linux: Open Terminal, type cd followed by the folder path (e.g., cd ~/RegulationsMvc), and press Enter.



Build the app:

In the command window, type:

dotnet build
Press Enter. Wait 10-30 seconds. You should see “Build succeeded”. If you see errors, the app files might be missing—ask for help.



Start the app:
Type: dotnet run
Press Enter. Wait 10-30 seconds. You’ll see “Now listening on: https://localhost:7138”.

The browser should open automatically to a search form at https://localhost:7138/regulations/index If it doesn’t, go to the next section.

Copy this URL: https://localhost:7138/regulations/index

Paste it into your browser (Chrome, Edge, or Firefox) and press Enter.
You should see the search form (no results).



Using the app

Search Form: Choose a rule type (e.g., “Active”), enter an organization ID (e.g., 108), add a keyword if you want, and click “Search”.

Results: A table shows up with headings, status, dates, and a “Details” button to see more info.

Filter/Sort: Use the “Status” dropdown to filter results or click the arrow next to “Effective Date” to sort.

Reset: Click “Clear Search” or refresh the page (F5) to go back to the search form.


If something goes wrong
“Build failed” error: Make sure .NET 8 is installed. Type dotnet --version to check (should show 8.0 or higher). Reinstall if needed.

“Port in use” error: Close other apps or try a different port (ask for help to change Properties/launchSettings.json).

Browser doesn’t open: Use the manual URL above or try:

dotnet run --launch-profile RegulationsMvc



No results after search: Try organization ID “108” and rule type “Active”. If it still doesn’t work, share the error message.

Other errors: Copy the error from the command window and ask for help.
